import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Plano, CriarPlanoRequest, AtualizarPlanoRequest } from '../models/plano.model';

@Injectable({
  providedIn: 'root'
})
export class PlanoService {
  private apiUrl = `${environment.apiUrl}/Planos`;

  constructor(private http: HttpClient) {}

  obterTodos(): Observable<Plano[]> {
    return this.http.get<Plano[]>(this.apiUrl);
  }

  obterAtivos(): Observable<Plano[]> {
    return this.http.get<Plano[]>(`${this.apiUrl}/ativos`);
  }

  obterPorId(id: number): Observable<Plano> {
    return this.http.get<Plano>(`${this.apiUrl}/${id}`);
  }

  criar(request: CriarPlanoRequest): Observable<Plano> {
    return this.http.post<Plano>(this.apiUrl, request);
  }

  atualizar(request: AtualizarPlanoRequest): Observable<Plano> {
    return this.http.put<Plano>(`${this.apiUrl}/${request.id}`, request);
  }

  ativar(id: number): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/ativar`, {});
  }

  desativar(id: number): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/desativar`, {});
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
