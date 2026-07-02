export interface User {
  id: string;
  username: string;
  email: string;
  phone: string;
  status: UserStatus;
  role: UserRole;
}

export interface CreateUserRequest {
  username: string;
  password: string;
  phone: string;
  email: string;
  status: UserStatus;
  role: UserRole;
}

export interface UpdateUserRequest {
  username: string;
  phone: string;
  email: string;
  status: UserStatus;
  role: UserRole;
}

export enum UserStatus {
  Unknown = 0,
  Active = 1,
  Inactive = 2,
  Suspended = 3
}

export enum UserRole {
  None = 0,
  Customer = 1,
  Manager = 2,
  Admin = 3
}
