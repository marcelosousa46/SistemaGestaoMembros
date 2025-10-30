import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuditLog } from '../models/audit-log.model';

@Injectable({
  providedIn: 'root'
})
export class AuditService {
  private apiUrl = `${environment.apiUrl}/Audit`;

  constructor(private http: HttpClient) {}

  obterMeusLogs(quantidade: number = 100): Observable<AuditLog[]> {
    const params = new HttpParams().set('quantidade', quantidade.toString());
    return this.http.get<AuditLog[]>(`${this.apiUrl}/meus-logs`, { params });
  }

  obterPorUsuario(usuarioId: number, quantidade: number = 100): Observable<AuditLog[]> {
    const params = new HttpParams().set('quantidade', quantidade.toString());
    return this.http.get<AuditLog[]>(`${this.apiUrl}/usuario/${usuarioId}`, { params });
  }

  obterPorAcao(acao: string, quantidade: number = 100): Observable<AuditLog[]> {
    const params = new HttpParams().set('quantidade', quantidade.toString());
    return this.http.get<AuditLog[]>(`${this.apiUrl}/acao/${acao}`, { params });
  }

  obterPorPeriodo(dataInicio: Date, dataFim: Date): Observable<AuditLog[]> {
    const params = new HttpParams()
      .set('dataInicio', dataInicio.toISOString())
      .set('dataFim', dataFim.toISOString());
    return this.http.get<AuditLog[]>(`${this.apiUrl}/periodo`, { params });
  }

  obterTodos(pagina: number = 1, tamanhoPagina: number = 50): Observable<AuditLog[]> {
    const params = new HttpParams()
      .set('pagina', pagina.toString())
      .set('tamanhoPagina', tamanhoPagina.toString());
    return this.http.get<AuditLog[]>(this.apiUrl, { params });
  }
}
