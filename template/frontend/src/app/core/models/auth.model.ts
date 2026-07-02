export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  token: string;
  id: string;
  email: string;
  name: string;
  role: string;
}
