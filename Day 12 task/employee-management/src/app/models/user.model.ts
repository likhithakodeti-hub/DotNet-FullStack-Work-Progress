export type UserRole = 'ADMIN' | 'EMPLOYEE';

export interface User {
  name: string;
  email: string;
  password: string;
  role: UserRole;
}

export interface LoggedInUser {
  name: string;
  email: string;
  role: UserRole;
}