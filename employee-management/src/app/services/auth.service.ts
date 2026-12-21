
import { Injectable, signal } from '@angular/core';
import { User, Role } from '../models/user';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private users = [
    {
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN' as Role
    },
    {
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE' as Role
    }
  ];

  currentUser = signal<User | null>(
    this.getStoredUser()
  );

  private getStoredUser(): User | null {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) as User : null;
  }

  login(email: string, password: string): boolean {

    const user = this.users.find(
      u => u.email === email && u.password === password
    );

    if (user) {
      const loggedInUser: User = {
        email: user.email,
        role: user.role
      };

      localStorage.setItem('user', JSON.stringify(loggedInUser));

      this.currentUser.set(loggedInUser);

      return true;
    }

    return false;
  }

 logout(): void {
  localStorage.removeItem('user');
  this.currentUser.set(null);
}

  isLoggedIn(): boolean {
    return this.currentUser() !== null;
  }

  hasRole(role: Role): boolean {
    return this.currentUser()?.role === role;
  }
}