import { environment } from '../environments/environment';

// A backend címe a környezeti beállításból jön:
// ng serve → environment.development.ts (localhost), ng build → environment.ts (éles cím)
export const API_URL = environment.apiUrl;
