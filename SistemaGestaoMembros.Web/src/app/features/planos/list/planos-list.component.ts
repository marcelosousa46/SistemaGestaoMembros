import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { PlanoService } from '../../../core/services/plano.service';
import { Plano } from '../../../core/models/plano.model';

@Component({
  selector: 'app-planos-list',
  templateUrl: './planos-list.component.html',
  styleUrls: ['./planos-list.component.scss']
})
export class PlanosListComponent implements OnInit {
  planos: Plano[] = [];
  planosFiltrados: Plano[] = [];
  loading = false;
  error = '';

  // Filtros
  nomeFilter = '';
  statusFilter = '';

  constructor(
    private planoService: PlanoService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.carregarPlanos();
  }

  carregarPlanos(): void {
    this.loading = true;
    this.error = '';

    this.planoService.obterTodos().subscribe({
      next: (planos) => {
        this.planos = planos;
        this.planosFiltrados = planos;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar planos.';
        this.loading = false;
        console.error('Erro:', error);
      }
    });
  }

  aplicarFiltros(): void {
    this.planosFiltrados = this.planos.filter(plano => {
      const matchNome = !this.nomeFilter ||
        plano.nome.toLowerCase().includes(this.nomeFilter.toLowerCase());

      const matchStatus = !this.statusFilter ||
        (this.statusFilter === 'ativo' && plano.ativo) ||
        (this.statusFilter === 'inativo' && !plano.ativo);

      return matchNome && matchStatus;
    });
  }

  limparFiltros(): void {
    this.nomeFilter = '';
    this.statusFilter = '';
    this.planosFiltrados = this.planos;
  }

  editar(id: number): void {
    this.router.navigate(['/planos/editar', id]);
  }

  alternarStatus(plano: Plano): void {
    if (plano.ativo) {
      this.desativar(plano);
    } else {
      this.ativar(plano);
    }
  }

  ativar(plano: Plano): void {
    if (!confirm(`Deseja ativar o plano "${plano.nome}"?`)) {
      return;
    }

    this.planoService.ativar(plano.id).subscribe({
      next: () => {
        plano.ativo = true;
        alert('Plano ativado com sucesso!');
      },
      error: (error) => {
        this.error = 'Erro ao ativar plano.';
        console.error('Erro:', error);
      }
    });
  }

  desativar(plano: Plano): void {
    if (!confirm(`Deseja desativar o plano "${plano.nome}"?`)) {
      return;
    }

    this.planoService.desativar(plano.id).subscribe({
      next: () => {
        plano.ativo = false;
        alert('Plano desativado com sucesso!');
      },
      error: (error) => {
        this.error = 'Erro ao desativar plano.';
        console.error('Erro:', error);
      }
    });
  }

  excluir(plano: Plano): void {
    if (!confirm(`Tem certeza que deseja excluir o plano "${plano.nome}"?\n\nEsta ação não pode ser desfeita.`)) {
      return;
    }

    this.planoService.excluir(plano.id).subscribe({
      next: () => {
        alert('Plano excluído com sucesso!');
        this.carregarPlanos();
      },
      error: (error) => {
        if (typeof error.error === 'string') {
          this.error = error.error;
        } else {
          this.error = 'Erro ao excluir plano. O plano pode ter membros vinculados.';
        }
        console.error('Erro:', error);
      }
    });
  }

  formatarMoeda(valor: number): string {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(valor);
  }

  getStatusClass(ativo: boolean): string {
    return ativo ? 'badge-success' : 'badge-secondary';
  }

  getStatusLabel(ativo: boolean): string {
    return ativo ? 'Ativo' : 'Inativo';
  }
}
