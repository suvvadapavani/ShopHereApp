import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent } from '@angular/common/http';
import { AuthService } from '../AuthService/auth.service';
import { Observable } from 'rxjs/internal/Observable';
import { throwError } from 'rxjs/internal/observable/throwError';
import { switchMap } from 'rxjs/internal/operators/switchMap';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';



//@Injectable()
//export class AuthInterceptor implements HttpInterceptor {
//  constructor(private authService: AuthService) { }

//  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
//    const token = this.authService.getToken(); // get access token
//    let authReq = req;

//    if (token) {
//      // attach token to request headers
//      authReq = req.clone({
//        setHeaders: { Authorization: `Bearer ${token}` }
//      });
//    }

//    return next.handle(authReq).pipe(
//      catchError(err => {
//        if (err.status === 401) {
//          // if expired, call refresh endpoint
//          return this.authService.refreshToken().pipe(
//            switchMap((res: any) => {
//              const newToken = res.token;
//              // retry original request with new token
//              const newReq = req.clone({
//                setHeaders: { Authorization: `Bearer ${newToken}` }
//              });
//              return next.handle(newReq);
//            })
//          );
//        }
//        return throwError(() => err);
//      })
//    );
//  }
//}


@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(private authService: AuthService, private router: Router) { }

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const token = this.authService.getToken();
    let authReq = req;

    if (token) {
      authReq = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
    }

    return next.handle(authReq).pipe(
      catchError(err => {
        if (err.status === 401 && !req.url.includes('/api/Auth/refresh')) {
          // Try refresh once
          return this.authService.refreshToken().pipe(
            switchMap((res: any) => {
              const newToken = res.token;
              localStorage.setItem('access_token', newToken);

              const newReq = req.clone({
                setHeaders: { Authorization: `Bearer ${newToken}` }
              });
              return next.handle(newReq);
            }),
            catchError(refreshErr => {
              // Refresh failed → logout and stop loop
              this.authService.logout().subscribe();
              this.router.navigate(['/login']);
              return throwError(() => refreshErr);
            })
          );
        }
        return throwError(() => err);
      })
    );
  }
}

