import { Injectable } from '@angular/core';
import { Router, CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    if (this.authService.isAuthenticated) {
      // Verificar roles se necessário
      const requiredRoles = route.data['roles'] as string[];
      if (requiredRoles) {
        const userRoles = this.authService.currentUserValue?.roles;
        if (!userRoles) {
          this.router.navigate(['/']);
          return false;
        }

        // Verificar se o usuário tem uma das roles necessárias
        const rolesArray = Array.isArray(userRoles) ? userRoles : [userRoles];
        const hasPermission = requiredRoles.some(role => rolesArray.includes(role));

        if (!hasPermission) {
          this.router.navigate(['/']);
          return false;
        }
      }
      return true;
    }

    // Não autenticado, redirecionar para login
    this.router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
    return false;
  }
}
