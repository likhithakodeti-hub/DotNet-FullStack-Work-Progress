import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email: string = '';
  password: string = '';
  errorMessage: string = '';

  constructor(
    private auth: Auth,
    private router: Router
  ) {}

  login(): void {

    const user = this.auth.login(this.email, this.password);

    if (user) {

      if (user.role === 'ADMIN') {
        this.router.navigate(['/admin/dashboard']);
      }
      else if (user.role === 'EMPLOYEE') {
        this.router.navigate(['/employee/dashboard']);
      }

    }
    else {
      this.errorMessage = 'Invalid email or password';
    }
  }
}