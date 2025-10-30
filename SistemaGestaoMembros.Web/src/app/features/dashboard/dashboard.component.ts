import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { MembroService } from '../../core/services/membro.service';
import { AuditService } from '../../core/services/audit.service';
import { Membro, StatusMembro } from '../../core/models/membro.model';
import { AuditLog } from '../../core/models/audit-log.model';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  loading = true;
  totalMembros = 0;
  membrosAtivos = 0;
  membrosInativos = 0;
  recentLogs: AuditLog[] = [];
  recentMembros: Membro[] = [];

  constructor(
    public authService: AuthService,
    private membroService: MembroService,
    private auditService: AuditService
  ) {}

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {
    this.loading = true;

    // Carregar membros
    this.membroService.obterTodos().subscribe({
      next: (membros) => {
        this.totalMembros = membros.length;
        this.membrosAtivos = membros.filter(m => m.status === StatusMembro.Ativo).length;
        this.membrosInativos = membros.filter(m => m.status !== StatusMembro.Ativo).length;

        // Pegar os 5 membros mais recentes
        this.recentMembros = membros
          .sort((a, b) => new Date(b.dataCadastro).getTime() - new Date(a.dataCadastro).getTime())
          .slice(0, 5);
      },
      error: (error) => {
        console.error('Erro ao carregar membros:', error);
      }
    });

    // Carregar logs de auditoria
    this.auditService.obterMeusLogs(10).subscribe({
      next: (logs) => {
        this.recentLogs = logs;
        this.loading = false;
      },
      error: (error) => {
        console.error('Erro ao carregar logs:', error);
        this.loading = false;
      }
    });
  }

  getStatusClass(status: StatusMembro): string {
    switch (status) {
      case StatusMembro.Ativo:
        return 'badge bg-success';
      case StatusMembro.Inativo:
        return 'badge bg-secondary';
      case StatusMembro.Afastado:
        return 'badge bg-warning';
      case StatusMembro.Desligado:
        return 'badge bg-danger';
      default:
        return 'badge bg-secondary';
    }
  }

  getStatusText(status: StatusMembro): string {
    switch (status) {
      case StatusMembro.Ativo:
        return 'Ativo';
      case StatusMembro.Inativo:
        return 'Inativo';
      case StatusMembro.Afastado:
        return 'Afastado';
      case StatusMembro.Desligado:
        return 'Desligado';
      default:
        return 'Desconhecido';
    }
  }
}
