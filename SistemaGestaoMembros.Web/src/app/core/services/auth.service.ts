import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import {
  Usuario,
  LoginRequest,
  LoginResponse,
  RegistrarRequest,
  RefreshTokenRequest,
  EsqueciSenhaRequest,
  RedefinirSenhaRequest,
  AlterarSenhaRequest
} from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/Auth`;
  private currentUserSubject: BehaviorSubject<Usuario | null>;
  public currentUser: Observable<Usuario | null>;

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    let user: Usuario | null = null;
    try {
      const storedUser = localStorage.getItem('currentUser');
      if (storedUser && storedUser !== 'undefined' && storedUser !== 'null') {
        user = JSON.parse(storedUser);
      }
    } catch (error) {
      console.error('Error parsing stored user from localStorage:', error);
      // Clear invalid data from localStorage
      this.clearAuthData();
    }

    this.currentUserSubject = new BehaviorSubject<Usuario | null>(user);
    this.currentUser = this.currentUserSubject.asObservable();
  }

  public get currentUserValue(): Usuario | null {
    return this.currentUserSubject.value;
  }

  public get isAuthenticated(): boolean {
    return !!this.getToken();
  }

  public get isAdmin(): boolean {
    const roles = this.currentUserValue?.roles;
    if (!roles) return false;
    return Array.isArray(roles) ? roles.includes('Admin') : roles === 'Admin';
  }

  public get isManager(): boolean {
    const roles = this.currentUserValue?.roles;
    if (!roles) return false;
    if (Array.isArray(roles)) {
      return roles.includes('Manager') || roles.includes('Admin');
    }
    return roles === 'Manager' || roles === 'Admin';
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, request)
      .pipe(
        tap(response => {
          this.setAuthData(response);
        })
      );
  }

  registrar(request: RegistrarRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/registrar`, request)
      .pipe(
        tap(response => {
          this.setAuthData(response);
        })
      );
  }

  refreshToken(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();
    if (!refreshToken) {
      this.logout();
      throw new Error('Refresh token não encontrado');
    }

    const request: RefreshTokenRequest = { refreshToken };
    return this.http.post<LoginResponse>(`${this.apiUrl}/refresh-token`, request)
      .pipe(
        tap(response => {
          this.setAuthData(response);
        })
      );
  }

  esqueciSenha(request: EsqueciSenhaRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/esqueci-senha`, request);
  }

  redefinirSenha(request: RedefinirSenhaRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/redefinir-senha`, request);
  }

  alterarSenha(request: AlterarSenhaRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/alterar-senha`, request);
  }

  obterUsuarioAutenticado(): Observable<Usuario> {
    return this.http.get<Usuario>(`${this.apiUrl}/me`);
  }

  validarToken(): Observable<boolean> {
    return this.http.get<boolean>(`${this.apiUrl}/validar-token`);
  }

  logout(): void {
    const refreshToken = this.getRefreshToken();
    if (refreshToken) {
      // Tentar revogar o token, mas não esperar pela resposta
      this.http.post(`${this.apiUrl}/revogar-token`, { refreshToken })
        .subscribe({
          error: () => {
            // Ignorar erros ao revogar token durante logout
          }
        });
    }

    this.clearAuthData();
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem('access_token');
  }

  getRefreshToken(): string | null {
    return localStorage.getItem('refresh_token');
  }

  private setAuthData(response: LoginResponse): void {
    localStorage.setItem('access_token', response.token);
    localStorage.setItem('refresh_token', response.refreshToken);

    // Construir objeto do usuário a partir da resposta
    const usuario: Usuario = {
      id: 0, // Será obtido do token ou de outra chamada
      nome: response.nome,
      email: response.email,
      roles: response.roles,
      dataCadastro: new Date()
    };

    localStorage.setItem('currentUser', JSON.stringify(usuario));
    this.currentUserSubject.next(usuario);
  }

  private clearAuthData(): void {
    localStorage.removeItem('access_token');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('currentUser');
    this.currentUserSubject.next(null);
  }
}
