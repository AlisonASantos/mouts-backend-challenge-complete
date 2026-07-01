export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  token: string;
  email: string;
  name: string;
  role: string;
}
