import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Membro, CriarMembroRequest, AtualizarMembroRequest, StatusMembro } from '../models/membro.model';

@Injectable({
  providedIn: 'root'
})
export class MembroService {
  private apiUrl = `${environment.apiUrl}/Membros`;

  constructor(private http: HttpClient) {}

  obterTodos(): Observable<Membro[]> {
    return this.http.get<Membro[]>(this.apiUrl);
  }

  obterPorId(id: number): Observable<Membro> {
    return this.http.get<Membro>(`${this.apiUrl}/${id}`);
  }

  buscarPorNome(nome: string): Observable<Membro[]> {
    return this.http.get<Membro[]>(`${this.apiUrl}/buscar/${nome}`);
  }

  obterPorStatus(status: StatusMembro): Observable<Membro[]> {
    return this.http.get<Membro[]>(`${this.apiUrl}/status/${status}`);
  }

  criar(request: CriarMembroRequest): Observable<Membro> {
    return this.http.post<Membro>(this.apiUrl, request);
  }

  atualizar(request: AtualizarMembroRequest): Observable<Membro> {
    return this.http.put<Membro>(`${this.apiUrl}/${request.id}`, request);
  }

  alterarStatus(id: number, novoStatus: StatusMembro): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/status`, novoStatus);
  }

  remover(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
