import '@testing-library/jest-dom/vitest'

// Node 25+ kendi deneysel localStorage'ını tanımlar; --localstorage-file verilmezse
// bu değer undefined olur ve jsdom'unkini gölgeler. Testlerde bellek içi depo kullan.
if (!globalThis.localStorage) {
  const data = new Map<string, string>()
  const memoryStorage: Storage = {
    get length() { return data.size },
    clear: () => data.clear(),
    getItem: (key) => data.get(key) ?? null,
    key: (index) => [...data.keys()][index] ?? null,
    removeItem: (key) => { data.delete(key) },
    setItem: (key, value) => { data.set(key, String(value)) },
  }
  Object.defineProperty(globalThis, 'localStorage', { value: memoryStorage, configurable: true })
}
