// Fejlesztői beállítások: az ng serve (development konfiguráció) ezzel cseréli le
// az environment.ts-t (fileReplacements az angular.json-ban).
export const environment = {
  production: false,
  apiUrl: 'http://localhost:8000/api',
};
