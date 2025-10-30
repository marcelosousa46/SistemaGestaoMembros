import { Component } from '@angular/core';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'Sistema de Gestão de Membros';

  constructor(public authService: AuthService) {}

  logout(): void {
    this.authService.logout();
  }

  getUserRole(): string {
    const roles = this.authService.currentUserValue?.roles;
    if (!roles) return 'Usuário';

    if (Array.isArray(roles)) {
      if (roles.includes('Admin')) return 'Administrador';
      if (roles.includes('Manager')) return 'Gerente';
      return 'Usuário';
    }

    if (roles === 'Admin') return 'Administrador';
    if (roles === 'Manager') return 'Gerente';
    return 'Usuário';
  }
}
