export interface User {
  id?: number;
  name: string;
  email: string;
  password?: string;
  confirmPassword?: string; // Added for registration
  role: 'Admin' | 'User';
  createdAt?: Date;
  updatedAt?: Date;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
}
