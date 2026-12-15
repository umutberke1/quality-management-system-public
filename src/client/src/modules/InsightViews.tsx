import { useEffect, useState } from 'react'
import { Download, ShieldCheck } from 'lucide-react'
import type { AuthUser } from '../auth/authApi'
import { downloadCsv, insightsApi, resourceApi, type Option, type ReportTable, type ResourceRecord } from '../data/resourceApi'

const currentYear = new Date().getFullYear()
const years = Array.from({ length: 8 }, (_, index) => currentYear + 1 - index)
const LEVELS = ['Çok düşük', 'Düşük', 'Orta', 'Yüksek', 'Çok yüksek']

function useUnitOptions() {
  const [units, setUnits] = useState<Option[]>([])
  useEffect(() => { resourceApi.options('units').then(setUnits).catch(() => setUnits([])) }, [])
  return units
}

const formatCell = (value: string | number | null) =>
  value === null ? '—' : typeof value === 'number' ? value.toLocaleString('tr-TR', { maximumFractionDigits: 2 }) : value

/** Performans Yönetimi ve izleme raporları (/api/v1/reports/{name}). */
export function ReportView({ report, onToast }: { report: string; onToast: (message: string) => void }) {
  const units = useUnitOptions()
  const [year, setYear] = useState(currentYear)
  const [unitId, setUnitId] = useState('')
  const [table, setTable] = useState<ReportTable | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let live = true
    setTable(null)
    insightsApi.report(report, year, unitId || undefined)
      .then((result) => { if (live) { setTable(result); setError(null) } })
      .catch((reason: Error) => live && setError(reason.message))
    return () => { live = false }
  }, [report, year, unitId])

  const exportCsv = () => {
    if (!table?.rows.length) { onToast('Dışa aktarılacak satır yok.'); return }
    downloadCsv(`${report}-${year}.csv`, table.columns, table.rows.map((row) => row.map(formatCell)))
    onToast('Rapor Excel uyumlu CSV olarak indirildi.')
  }

  return <section className="panel records-panel">
    <div className="panel-heading records-heading">
      <div><h2>{table?.title ?? 'Rapor'}</h2><p>{table ? `${table.rows.length} satır` : error ? 'Rapor alınamadı' : 'Hazırlanıyor…'}</p></div>
      <div className="table-tools">
        <select value={year} onChange={(event) => setYear(Number(event.target.value))} aria-label="Rapor yılı">{years.map((item) => <option key={item}>{item}</option>)}</select>
        <select value={unitId} onChange={(event) => setUnitId(event.target.value)} aria-label="Rapor birimi"><option value="">Tüm birimler</option>{units.map((unit) => <option key={unit.id} value={unit.id}>{unit.label}</option>)}</select>
        <button className="icon-button" aria-label="Raporu Excel uyumlu CSV olarak indir" title="Excel'e aktar" onClick={exportCsv}><Download /></button>
      </div>
    </div>
    {error ? <p className="form-error" role="alert">{error}</p>
      : !table ? <div className="loading-list" aria-label="Rapor yükleniyor">{[1, 2, 3].map((item) => <span key={item} />)}</div>
      : table.rows.length === 0 ? <div className="empty-state"><ShieldCheck /><h3>Bu dönem için veri yok</h3><p>Rapor, ilgili ekranlara girilen kayıtlardan hesaplanır.</p></div>
      : <div className="table-responsive"><table><thead><tr>{table.columns.map((column) => <th key={column} scope="col">{column}</th>)}</tr></thead>
        <tbody>{table.rows.map((row, index) => <tr key={index}>{row.map((cell, cellIndex) => <td key={cellIndex} className={typeof cell === 'number' ? 'numeric' : ''}>{formatCell(cell)}</td>)}</tr>)}</tbody></table></div>}
  </section>
}

/** Risk Matrisi: risk kütüğündeki kayıtların etki × olasılık dağılımı. */
export function RiskMatrix() {
  const [risks, setRisks] = useState<ResourceRecord[]>([])
  const [impact, setImpact] = useState(3)
  const [probability, setProbability] = useState(3)
  useEffect(() => { resourceApi.list('risks', { pageSize: 500 }).then((page) => setRisks(page.items)).catch(() => setRisks([])) }, [])

  const score = impact * probability
  const level = score >= 15 ? 'Çok yüksek' : score >= 10 ? 'Yüksek' : score >= 5 ? 'Orta' : 'Düşük'
  const inCell = (row: number, column: number) => risks.filter((risk) => Number(risk.impact) === row && Number(risk.probability) === column)
  const selected = inCell(impact, probability)

  return <section className="panel risk-matrix-panel">
    <div className="panel-heading"><div><h2>Risk Matrisi</h2><p>Hücredeki sayı, risk kütüğünde o etki ve olasılıkla kayıtlı risk sayısıdır.</p></div><span className={`risk-result risk-${level.toLocaleLowerCase('tr-TR').replace(' ', '-')}`}>{score} · {level}</span></div>
    <div className="risk-workspace">
      <div className="risk-matrix" aria-label="5 çarpı 5 risk matrisi">{[5, 4, 3, 2, 1].flatMap((row) => [1, 2, 3, 4, 5].map((column) => {
        const value = row * column
        const count = inCell(row, column).length
        return <button key={`${row}-${column}`} className={`${value >= 15 ? 'critical' : value >= 10 ? 'high' : value >= 5 ? 'medium' : 'low'} ${impact === row && probability === column ? 'selected' : ''}`}
          onClick={() => { setImpact(row); setProbability(column) }} aria-label={`Etki ${row}, olasılık ${column}, puan ${value}, ${count} risk`}>{value}{count > 0 && <small>{count} risk</small>}</button>
      }))}</div>
      <div className="risk-controls">
        <p><strong>Etki {impact} ({LEVELS[impact - 1]}) × Olasılık {probability} ({LEVELS[probability - 1]}) = {score}</strong></p>
        {selected.length === 0 ? <p>Bu hücrede kayıtlı risk yok.</p>
          : <ul className="risk-list">{selected.map((risk) => <li key={risk.id}>{String(risk.description ?? '')}</li>)}</ul>}
      </div>
    </div>
  </section>
}

/** Sistem Yönetimi > Uygulama İzinlerim. */
export function MyPermissions({ user }: { user: AuthUser }) {
  const [names, setNames] = useState<Record<string, string>>({})
  useEffect(() => {
    resourceApi.list('permissions', { pageSize: 200 })
      .then((page) => setNames(Object.fromEntries(page.items.map((item) => [String(item.code), String(item.name)]))))
      .catch(() => setNames({}))
  }, [])
  return <section className="panel records-panel">
    <div className="panel-heading"><div><h2>Uygulama izinlerim</h2><p>Rolleriniz: {user.roles.join(', ') || '—'}</p></div></div>
    {user.permissions.length === 0 ? <div className="empty-state"><ShieldCheck /><h3>Tanımlı izniniz yok</h3><p>Sistem yöneticisinden rol atamasını isteyin.</p></div>
      : <div className="table-responsive"><table><thead><tr><th scope="col">İzin</th><th scope="col">Kod</th></tr></thead><tbody>{user.permissions.map((code) => <tr key={code}><td>{names[code] ?? code}</td><td><span className="record-code">{code}</span></td></tr>)}</tbody></table></div>}
  </section>
}
