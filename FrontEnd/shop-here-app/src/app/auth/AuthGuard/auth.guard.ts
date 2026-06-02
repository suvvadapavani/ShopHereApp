import { Injectable } from "@angular/core";
import { ActivatedRouteSnapshot, CanActivate, Router } from "@angular/router";
import { AuthService } from "../AuthService/auth.service";

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private router: Router, private authService: AuthService) { }

  canActivate(route: ActivatedRouteSnapshot): boolean {
    const token = this.authService.getToken();
    if (!token) {
      this.router.navigate(['/login']);
      return false;
    }

    const expectedRoles = route.data['roles'] as string[];
    const userRoles = this.authService.getUserRoles();

    if (!expectedRoles || expectedRoles.some(r => userRoles.includes(r))) {
      return true;
    }

    if (userRoles.includes('Admin')) {
      this.router.navigate(['/admin']);
    } else {
      this.router.navigate(['/customer']);
    }
    return false;
  }
}
