import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { LoginRequest } from '../AUTHInterfaces/LoginRequest ';
import { AuthResponseDto } from '../AUTHInterfaces/AuthResponseDto ';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = 'https://localhost:44378/api/Auth';


  constructor(private http: HttpClient) { }

  //register
  register(fullName: string, email: string, password: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, { fullName, email, password }, { withCredentials: true })
      .pipe(tap((res: any) => localStorage.setItem('token', res.token)));
  }
 
  // LOGIN
  login(email: string, password: string): Observable<any> {
    // withCredentials ensures cookies (refresh token) are sent/received
    return this.http.post(`${this.apiUrl}/login`, { email, password }, { withCredentials: true })
      .pipe(tap((res: any) => {
        // store access token so Angular can attach it to requests
        localStorage.setItem('token', res.token);
      }));
  }

  // REFRESH
  refreshToken(): Observable<any> {
    // refresh token cookie is automatically sent by browser
    return this.http.post(`${this.apiUrl}/refresh`, {}, { withCredentials: true })
      .pipe(tap((res: any) => {
        // replace expired access token with new one
        localStorage.setItem('token', res.token);
      }));
  }

  // LOGOUT
  logout(): Observable<any> {
    return this.http.post(`${this.apiUrl}/logout`, {}, { withCredentials: true })
      .pipe(tap(() => {
        // clear access token on logout
        localStorage.removeItem('token');
      }));
  }

  // GET TOKEN
  getToken(): string | null {
    return localStorage.getItem('token');
  }

  // CHECK LOGIN STATE
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  getUserRoles(): string[] {
    const token = this.getToken();
    if (!token) return [];
    const payload = JSON.parse(atob(token.split('.')[1]));
    return payload['role'] ? (Array.isArray(payload['role']) ? payload['role'] : [payload['role']]) : [];
  }
}
