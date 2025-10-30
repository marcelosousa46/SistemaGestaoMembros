import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PlanoService } from '../../../core/services/plano.service';
import { CriarPlanoRequest, AtualizarPlanoRequest } from '../../../core/models/plano.model';

@Component({
  selector: 'app-plano-form',
  templateUrl: './plano-form.component.html',
  styleUrls: ['./plano-form.component.scss']
})
export class PlanoFormComponent implements OnInit {
  planoForm!: FormGroup;
  loading = false;
  submitted = false;
  error = '';
  isEditMode = false;
  planoId: number | null = null;
  pageTitle = 'Novo Plano';

  constructor(
    private formBuilder: FormBuilder,
    private planoService: PlanoService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.checkEditMode();
  }

  initForm(): void {
    this.planoForm = this.formBuilder.group({
      nome: ['', [Validators.required, Validators.maxLength(100)]],
      descricao: ['', Validators.maxLength(500)],
      valorMensal: [0, [Validators.required, Validators.min(0.01)]],
      diaVencimento: [10, [Validators.required, Validators.min(1), Validators.max(28)]],
      permiteDesconto: [true],
      descontoMaximo: [0, [Validators.min(0), Validators.max(100)]],
      multiplicadorPontos: [1, [Validators.required, Validators.min(0)]]
    });
  }

  checkEditMode(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.planoId = parseInt(id, 10);
      this.pageTitle = 'Editar Plano';
      this.carregarPlano();
    }
  }

  carregarPlano(): void {
    if (!this.planoId) return;

    this.loading = true;
    this.planoService.obterPorId(this.planoId).subscribe({
      next: (plano) => {
        this.planoForm.patchValue({
          nome: plano.nome,
          descricao: plano.descricao,
          valorMensal: plano.valorMensal,
          diaVencimento: plano.diaVencimento,
          permiteDesconto: plano.permiteDesconto,
          descontoMaximo: plano.descontoMaximo,
          multiplicadorPontos: plano.multiplicadorPontos
        });
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar dados do plano.';
        this.loading = false;
        console.error('Erro:', error);
      }
    });
  }

  get f() {
    return this.planoForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.error = '';

    if (this.planoForm.invalid) {
      return;
    }

    this.loading = true;

    if (this.isEditMode && this.planoId) {
      const request: AtualizarPlanoRequest = {
        id: this.planoId,
        ...this.planoForm.value
      };

      this.planoService.atualizar(request).subscribe({
        next: () => {
          alert('Plano atualizado com sucesso!');
          this.router.navigate(['/planos']);
        },
        error: (error) => {
          if (typeof error.error === 'string') {
            this.error = error.error;
          } else if (error.error?.message) {
            this.error = error.error.message;
          } else if (error.error?.title) {
            this.error = error.error.title;
          } else if (error.message) {
            this.error = error.message;
          } else {
            this.error = 'Erro ao atualizar plano. Tente novamente.';
          }
          this.loading = false;
          console.error('Erro completo:', error);
        }
      });
    } else {
      const request: CriarPlanoRequest = this.planoForm.value;

      this.planoService.criar(request).subscribe({
        next: () => {
          alert('Plano criado com sucesso!');
          this.router.navigate(['/planos']);
        },
        error: (error) => {
          if (typeof error.error === 'string') {
            this.error = error.error;
          } else if (error.error?.message) {
            this.error = error.error.message;
          } else if (error.error?.title) {
            this.error = error.error.title;
          } else if (error.message) {
            this.error = error.message;
          } else {
            this.error = 'Erro ao criar plano. Tente novamente.';
          }
          this.loading = false;
          console.error('Erro completo:', error);
        }
      });
    }
  }

  cancelar(): void {
    this.router.navigate(['/planos']);
  }
}
