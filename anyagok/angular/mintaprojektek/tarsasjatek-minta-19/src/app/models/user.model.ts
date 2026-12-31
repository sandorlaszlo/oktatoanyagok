// A bejelentkezett felhasználó (a Laravel UserResource alakja)
export interface User {
  id: number;
  name: string;
  email: string;
  isAdmin: boolean;
}

// A POST /api/login válasza
export interface LoginResponse {
  user: User;
  token: string;
}
