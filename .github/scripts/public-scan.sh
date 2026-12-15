#!/usr/bin/env bash
# Herkese açık kopyada hassas bilgi arar; bir şey bulursa 1 ile çıkar.
# Kullanım: scan.sh [klasör]
# Yasak sabit metinler FORBIDDEN_PATTERNS ortam değişkeninden okunur (satır başına bir tane, # ile başlayan satır yorumdur).
# REQUIRE_PATTERNS=0 ise desenler olmadan yalnız genel kalıplar taranır (sırların gelmediği fork PR'ları için).
# Herkese açık depoda .github/scripts/public-scan.sh olarak durur; asıl kaynak özel depodaki ops/public/scan.sh dosyasıdır.
set -euo pipefail

cd "${1:-.}"
self=.github/scripts/public-scan.sh
found=0

flag() {
  local title=$1 hits=$2
  [ -z "$hits" ] && return 0
  echo "HASSAS: $title"
  printf '%s\n' "$hits" | sed -n '1,20s/^/  /p'
  found=1
}

patterns=$(printf '%s\n' "${FORBIDDEN_PATTERNS:-}" | tr -d '\r' | sed '/^[[:space:]]*$/d; /^#/d')
if [ -z "$patterns" ]; then
  if [ "${REQUIRE_PATTERNS:-1}" = 1 ]; then
    echo "FORBIDDEN_PATTERNS boş; tarama yapılamadı." >&2
    exit 2
  fi
  echo "Uyarı: FORBIDDEN_PATTERNS yok, yalnız genel kalıplar taranıyor." >&2
fi

text_grep() {
  grep -rnI --exclude-dir=.git "$@" . | grep -v "^\./$self:" || true
}

private_ip='\b(10(\.[0-9]{1,3}){3}|192\.168(\.[0-9]{1,3}){2}|172\.(1[6-9]|2[0-9]|3[01])(\.[0-9]{1,3}){2})\b'

if [ -n "$patterns" ]; then
  flag "yasak metin" "$(text_grep -F -f <(printf '%s\n' "$patterns"))"
fi
flag "iç ağ IP adresi" "$(text_grep -E "$private_ip")"
flag "gerçek değer içeren şifre" "$(text_grep -E 'Password=' | grep -vE 'Password=(<|\$|change-me|local-only)' || true)"
flag "SSH bağlantı bilgisi" "$(text_grep -E 'ssh +(-p +[0-9]+ +)?[a-z0-9._-]+@[0-9a-z.-]+' )"
flag "özel anahtar" "$(text_grep -E -- '-----BEGIN [A-Z ]*PRIVATE KEY-----')"
flag ".env dosyası" "$(find . -path ./.git -prune -o -type f -name '.env*' ! -name '*.example' -print)"

# Office belgeleri sıkıştırılmış XML'dir; içlerine ayrıca bakılır. PDF içerikleri taranmaz.
while IFS= read -r -d '' doc; do
  body=$(unzip -p "$doc" '*.xml' 2>/dev/null | sed 's/<[^>]*>/ /g' || true)
  hits=""
  if [ -n "$patterns" ]; then
    hits=$(printf '%s\n' "$body" | grep -oF -f <(printf '%s\n' "$patterns") | sort -u || true)
  fi
  hits+=$(printf '%s\n' "$body" | grep -oE "$private_ip" | sort -u || true)
  flag "Office belgesi: $doc" "$hits"
done < <(find . -path ./.git -prune -o -type f \( -name '*.docx' -o -name '*.xlsx' -o -name '*.pptx' \) -print0)

if [ "$found" = 1 ]; then
  echo "Tarama başarısız: yukarıdaki eşleşmeler herkese açık depoya girmemeli." >&2
  exit 1
fi
echo "Tarama temiz."
