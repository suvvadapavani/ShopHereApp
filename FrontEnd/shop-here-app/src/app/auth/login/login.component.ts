import { Component } from '@angular/core';
import { AuthService } from '../AuthService/auth.service';
import { Router } from '@angular/router';
import { AuthResponseDto } from '../AUTHInterfaces/AuthResponseDto ';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  email = '';
  password = '';
  loginError = '';
  showPassword = false;

  constructor(private authService: AuthService, private router: Router) { }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  onLogin() {
    this.authService.login(this.email, this.password).subscribe({
      next: (response: AuthResponseDto) => {
        console.log('Login response:', response);
        console.log('Roles:', response.roles);

        // Save JWT
        localStorage.setItem('token', response.token);

        // Redirect based on role
        if (response.roles.includes('Admin')) {
          this.router.navigate(['/admin']);
        } else if (response.roles.includes('Customer')) {
          this.router.navigate(['/customer']);
        } else {
          this.router.navigate(['/']);
        }
      },
      error: (err) => {
        if (err.status === 401) {
          this.loginError = 'Invalid password.';
        } else if (err.status === 404) {
          this.loginError = 'User not found. Please register first.';
        } else if (err.status === 400) {
          this.loginError = 'Please enter valid credentials.';
        } else {
          this.loginError = 'Something went wrong. Please try again.';
        }
      }

    });
  }
}
