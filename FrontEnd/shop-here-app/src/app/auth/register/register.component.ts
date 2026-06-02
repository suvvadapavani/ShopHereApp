import { Component } from '@angular/core';
import { AuthService } from '../AuthService/auth.service';
import { Router } from '@angular/router';
import { AuthResponseDto } from '../AUTHInterfaces/AuthResponseDto ';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  fullName = '';
  email = '';
  password = '';
  errorMessage = '';

  constructor(private authService: AuthService, private router: Router) { }

  register() {
    this.authService.register(this.fullName, this.email, this.password).subscribe({
      next: (response: AuthResponseDto) => {
        console.log('Roles:', response.roles); // Debug
        // Save JWT
        localStorage.setItem('token', response.token);

        // Redirect based on role
        if (response.roles.includes('Admin')) {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/customer']);
        }
      },
      error: (err) => {
        if (err.status === 400) {
          this.errorMessage = 'Please fill all required fields correctly.';
        } else {
          this.errorMessage = 'Registration failed. Try again.';
        }
      }
    });
  }
}
