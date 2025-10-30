import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { AuditService } from '../../core/services/audit.service';
import { AuditLog } from '../../core/models/audit-log.model';

@Component({
  selector: 'app-audit',
  templateUrl: './audit.component.html',
  styleUrls: ['./audit.component.scss']
})
export class AuditComponent implements OnInit {
  logs: AuditLog[] = [];
  logsFiltrados: AuditLog[] = [];
  loading = true;
  error = '';

  // Filtros
  acaoFilter = '';
  usuarioFilter = '';
  dataInicioFilter = '';
  dataFimFilter = '';

  // Paginação
  paginaAtual = 1;
  itensPorPagina = 20;
  totalPaginas = 1;

  acoesPossiveis = [
    'Login',
    'Registrar',
    'RefreshToken',
    'RevogarToken',
    'EsqueciSenha',
    'RedefinirSenha',
    'AlterarSenha'
  ];

  constructor(
    public authService: AuthService,
    private auditService: AuditService
  ) {}

  ngOnInit(): void {
    this.carregarLogs();
  }

  carregarLogs(): void {
    this.loading = true;
    this.error = '';

    if (this.authService.isAdmin) {
      // Admin pode ver todos os logs
      this.auditService.obterTodos(this.paginaAtual, 100).subscribe({
        next: (logs) => {
          this.logs = logs;
          this.aplicarFiltros();
          this.loading = false;
        },
        error: (error) => {
          this.error = 'Erro ao carregar logs de auditoria.';
          this.loading = false;
          console.error('Erro:', error);
        }
      });
    } else {
      // Usuários comuns veem apenas seus próprios logs
      this.auditService.obterMeusLogs(100).subscribe({
        next: (logs) => {
          this.logs = logs;
          this.aplicarFiltros();
          this.loading = false;
        },
        error: (error) => {
          this.error = 'Erro ao carregar seus logs.';
          this.loading = false;
          console.error('Erro:', error);
        }
      });
    }
  }

  aplicarFiltros(): void {
    let resultado = [...this.logs];

    // Filtro por ação
    if (this.acaoFilter) {
      resultado = resultado.filter(log =>
        log.acao.toLowerCase().includes(this.acaoFilter.toLowerCase())
      );
    }

    // Filtro por usuário (apenas Admin)
    if (this.authService.isAdmin && this.usuarioFilter) {
      resultado = resultado.filter(log =>
        log.nomeUsuario?.toLowerCase().includes(this.usuarioFilter.toLowerCase())
      );
    }

    // Filtro por data início
    if (this.dataInicioFilter) {
      const dataInicio = new Date(this.dataInicioFilter);
      resultado = resultado.filter(log => new Date(log.dataHora) >= dataInicio);
    }

    // Filtro por data fim
    if (this.dataFimFilter) {
      const dataFim = new Date(this.dataFimFilter);
      dataFim.setHours(23, 59, 59, 999);
      resultado = resultado.filter(log => new Date(log.dataHora) <= dataFim);
    }

    this.logsFiltrados = resultado;
    this.calcularPaginacao();
  }

  calcularPaginacao(): void {
    this.totalPaginas = Math.ceil(this.logsFiltrados.length / this.itensPorPagina);
    if (this.paginaAtual > this.totalPaginas) {
      this.paginaAtual = 1;
    }
  }

  get logsExibidos(): AuditLog[] {
    const inicio = (this.paginaAtual - 1) * this.itensPorPagina;
    const fim = inicio + this.itensPorPagina;
    return this.logsFiltrados.slice(inicio, fim);
  }

  limparFiltros(): void {
    this.acaoFilter = '';
    this.usuarioFilter = '';
    this.dataInicioFilter = '';
    this.dataFimFilter = '';
    this.paginaAtual = 1;
    this.aplicarFiltros();
  }

  mudarPagina(pagina: number): void {
    if (pagina >= 1 && pagina <= this.totalPaginas) {
      this.paginaAtual = pagina;
    }
  }

  get paginasArray(): number[] {
    return Array.from({ length: this.totalPaginas }, (_, i) => i + 1);
  }

  getAcaoIcon(acao: string): string {
    switch (acao.toLowerCase()) {
      case 'login':
        return 'fa-sign-in-alt text-success';
      case 'registrar':
        return 'fa-user-plus text-primary';
      case 'refreshtoken':
        return 'fa-sync text-info';
      case 'revogartoken':
        return 'fa-ban text-danger';
      case 'esquecisenha':
        return 'fa-key text-warning';
      case 'redefinirsenha':
        return 'fa-lock text-warning';
      case 'alterarsenha':
        return 'fa-shield-alt text-info';
      default:
        return 'fa-info-circle text-muted';
    }
  }

  exportarCSV(): void {
    const headers = ['Data/Hora', 'Usuário', 'Ação', 'Descrição', 'IP', 'User Agent'];
    const dados = this.logsFiltrados.map(log => [
      new Date(log.dataHora).toLocaleString('pt-BR'),
      log.nomeUsuario || '-',
      log.acao,
      log.descricao || '-',
      log.ipCliente || '-',
      log.userAgent || '-'
    ]);

    let csv = headers.join(',') + '\n';
    dados.forEach(row => {
      csv += row.map(cell => `"${cell}"`).join(',') + '\n';
    });

    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `auditoria_${new Date().toISOString().split('T')[0]}.csv`;
    link.click();
  }
}
