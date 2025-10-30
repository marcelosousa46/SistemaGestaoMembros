import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { MembroService } from '../../../core/services/membro.service';
import { Membro, StatusMembro } from '../../../core/models/membro.model';

@Component({
  selector: 'app-membros-list',
  templateUrl: './membros-list.component.html',
  styleUrls: ['./membros-list.component.scss']
})
export class MembrosListComponent implements OnInit {
  membros: Membro[] = [];
  membrosFiltrados: Membro[] = [];
  loading = true;
  error = '';
  searchTerm = '';
  statusFilter: StatusMembro | 'todos' = 'todos';

  StatusMembro = StatusMembro;

  constructor(
    private membroService: MembroService,
    private router: Router,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    this.carregarMembros();
  }

  carregarMembros(): void {
    this.loading = true;
    this.error = '';

    this.membroService.obterTodos().subscribe({
      next: (membros) => {
        this.membros = membros;
        this.aplicarFiltros();
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar membros. Tente novamente.';
        this.loading = false;
        console.error('Erro:', error);
      }
    });
  }

  aplicarFiltros(): void {
    let resultado = [...this.membros];

    // Filtro por nome
    if (this.searchTerm) {
      resultado = resultado.filter(m =>
        m.nome.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        m.email.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        m.cpf.includes(this.searchTerm)
      );
    }

    // Filtro por status
    if (this.statusFilter !== 'todos') {
      resultado = resultado.filter(m => m.status === this.statusFilter);
    }

    this.membrosFiltrados = resultado;
  }

  onSearchChange(): void {
    this.aplicarFiltros();
  }

  onStatusFilterChange(): void {
    this.aplicarFiltros();
  }

  verDetalhes(id: number): void {
    this.router.navigate(['/membros', id]);
  }

  editarMembro(id: number): void {
    this.router.navigate(['/membros', 'editar', id]);
  }

  alterarStatus(membro: Membro, novoStatus: StatusMembro): void {
    if (confirm(`Deseja alterar o status de ${membro.nome} para ${this.getStatusText(novoStatus)}?`)) {
      this.membroService.alterarStatus(membro.id, novoStatus).subscribe({
        next: () => {
          membro.status = novoStatus;
          this.aplicarFiltros();
        },
        error: (error) => {
          alert('Erro ao alterar status. Tente novamente.');
          console.error('Erro:', error);
        }
      });
    }
  }

  excluirMembro(membro: Membro): void {
    if (confirm(`Tem certeza que deseja excluir o membro ${membro.nome}? Esta ação não pode ser desfeita.`)) {
      this.membroService.remover(membro.id).subscribe({
        next: () => {
          this.carregarMembros();
        },
        error: (error) => {
          alert('Erro ao excluir membro. Tente novamente.');
          console.error('Erro:', error);
        }
      });
    }
  }

  getStatusClass(status: StatusMembro): string {
    switch (status) {
      case StatusMembro.Ativo:
        return 'badge bg-success';
      case StatusMembro.Inativo:
        return 'badge bg-secondary';
      case StatusMembro.Afastado:
        return 'badge bg-warning text-dark';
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
