
import { Injectable, signal } from '@angular/core';
import { User, LoggedInUser } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private users: User[] = [
    {
      name: 'Admin',
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN'
    },
    {
      name: 'Employee',
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE'
    }
  ];

  // Tracks login status automatically
  loginStatus = signal<boolean>(
    localStorage.getItem('loggedInUser') !== null
  );

  // Login method
  login(email: string, password: string): LoggedInUser | null {

    const user = this.users.find(
      u => u.email === email && u.password === password
    );

    if (user) {

      const loggedInUser: LoggedInUser = {
        name: user.name,
        email: user.email,
        role: user.role
      };

      localStorage.setItem(
        'loggedInUser',
        JSON.stringify(loggedInUser)
      );

      this.loginStatus.set(true);

      return loggedInUser;
    }

    return null;
  }

  // Get logged-in user details
  getCurrentUser(): LoggedInUser | null {

    const user = localStorage.getItem('loggedInUser');

    return user ? JSON.parse(user) as LoggedInUser : null;
  }

  // Check login status
  isLoggedIn(): boolean {
    return this.loginStatus();
  }

  // Get user role
  getUserRole(): string | null {

    const user = this.getCurrentUser();

    return user ? user.role : null;
  }

  // Logout method
  logout(): void {

    localStorage.removeItem('loggedInUser');

    this.loginStatus.set(false);
  }
}
