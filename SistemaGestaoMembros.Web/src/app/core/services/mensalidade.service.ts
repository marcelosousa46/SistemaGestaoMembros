import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Mensalidade, CriarMensalidadeRequest, PagarMensalidadeRequest } from '../models/mensalidade.model';

@Injectable({
  providedIn: 'root'
})
export class MensalidadeService {
  private apiUrl = `${environment.apiUrl}/Mensalidades`;

  constructor(private http: HttpClient) {}

  obterPorId(id: number): Observable<Mensalidade> {
    return this.http.get<Mensalidade>(`${this.apiUrl}/${id}`);
  }

  obterPorMembro(membroId: number): Observable<Mensalidade[]> {
    return this.http.get<Mensalidade[]>(`${this.apiUrl}/membro/${membroId}`);
  }

  obterTodas(): Observable<Mensalidade[]> {
    return this.http.get<Mensalidade[]>(this.apiUrl);
  }

  obterVencidas(): Observable<Mensalidade[]> {
    return this.http.get<Mensalidade[]>(`${this.apiUrl}/vencidas`);
  }

  criar(request: CriarMensalidadeRequest): Observable<Mensalidade> {
    return this.http.post<Mensalidade>(this.apiUrl, request);
  }

  pagar(request: PagarMensalidadeRequest): Observable<Mensalidade> {
    return this.http.post<Mensalidade>(`${this.apiUrl}/pagar`, request);
  }

  cancelar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
