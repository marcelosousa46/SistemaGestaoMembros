import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MensalidadeService } from '../../../core/services/mensalidade.service';
import { MembroService } from '../../../core/services/membro.service';
import { Mensalidade, StatusMensalidade, getStatusMensalidadeLabel, getStatusMensalidadeBadgeClass, getFormaPagamentoLabel } from '../../../core/models/mensalidade.model';
import { Membro } from '../../../core/models/membro.model';

@Component({
  selector: 'app-mensalidades-list',
  templateUrl: './mensalidades-list.component.html',
  styleUrls: ['./mensalidades-list.component.scss']
})
export class MensalidadesListComponent implements OnInit {
  mensalidades: Mensalidade[] = [];
  mensalidadesFiltradas: Mensalidade[] = [];
  membros: Membro[] = [];
  loading = true;
  error = '';

  // Filtros
  membroFilter = '';
  statusFilter: StatusMensalidade | '' = '';
  competenciaFilter = '';

  // Status enum para template
  StatusMensalidade = StatusMensalidade;

  constructor(
    private mensalidadeService: MensalidadeService,
    private membroService: MembroService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.carregarMembros();
    this.carregarMensaliades();
  }

  carregarMembros(): void {
    this.membroService.obterTodos().subscribe({
      next: (membros) => {
        this.membros = membros;
      },
      error: (error) => {
        console.error('Erro ao carregar membros:', error);
      }
    });
  }

  carregarMensaliades(): void {
    this.loading = true;
    this.error = '';

    this.mensalidadeService.obterTodas().subscribe({
      next: (mensalidades) => {
        this.mensalidades = mensalidades;
        this.aplicarFiltros();
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar mensalidades.';
        this.loading = false;
        console.error('Erro:', error);
      }
    });
  }

  aplicarFiltros(): void {
    let resultado = [...this.mensalidades];

    if (this.membroFilter) {
      resultado = resultado.filter(m =>
        m.nomeMembro.toLowerCase().includes(this.membroFilter.toLowerCase())
      );
    }

    if (this.statusFilter !== '') {
      resultado = resultado.filter(m => m.status === this.statusFilter);
    }

    if (this.competenciaFilter) {
      resultado = resultado.filter(m =>
        m.competencia.includes(this.competenciaFilter)
      );
    }

    this.mensalidadesFiltradas = resultado;
  }

  limparFiltros(): void {
    this.membroFilter = '';
    this.statusFilter = '';
    this.competenciaFilter = '';
    this.aplicarFiltros();
  }

  pagar(mensalidade: Mensalidade): void {
    this.router.navigate(['/mensalidades/pagar', mensalidade.id]);
  }

  cancelar(id: number): void {
    if (confirm('Deseja realmente cancelar esta mensalidade?')) {
      this.mensalidadeService.cancelar(id).subscribe({
        next: () => {
          this.carregarMensaliades();
        },
        error: (error) => {
          alert('Erro ao cancelar mensalidade.');
          console.error('Erro:', error);
        }
      });
    }
  }

  getStatusLabel(status: StatusMensalidade): string {
    return getStatusMensalidadeLabel(status);
  }

  getStatusBadgeClass(status: StatusMensalidade): string {
    return getStatusMensalidadeBadgeClass(status);
  }

  getFormaPagamentoLabel = getFormaPagamentoLabel;

  formatarMoeda(valor: number): string {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(valor);
  }

  formatarData(data: Date): string {
    return new Date(data).toLocaleDateString('pt-BR');
  }

  estaVencida(mensalidade: Mensalidade): boolean {
    const hoje = new Date();
    hoje.setHours(0, 0, 0, 0);
    const vencimento = new Date(mensalidade.dataVencimento);
    vencimento.setHours(0, 0, 0, 0);
    return vencimento < hoje && mensalidade.status === StatusMensalidade.Pendente;
  }
}
