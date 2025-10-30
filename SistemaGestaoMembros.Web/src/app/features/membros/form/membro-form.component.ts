import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MembroService } from '../../../core/services/membro.service';
import { CriarMembroRequest, AtualizarMembroRequest } from '../../../core/models/membro.model';

@Component({
  selector: 'app-membro-form',
  templateUrl: './membro-form.component.html',
  styleUrls: ['./membro-form.component.scss']
})
export class MembroFormComponent implements OnInit {
  membroForm!: FormGroup;
  loading = false;
  submitted = false;
  error = '';
  isEditMode = false;
  membroId: number | null = null;
  pageTitle = 'Novo Membro';

  estados = [
    'AC', 'AL', 'AP', 'AM', 'BA', 'CE', 'DF', 'ES', 'GO', 'MA',
    'MT', 'MS', 'MG', 'PA', 'PB', 'PR', 'PE', 'PI', 'RJ', 'RN',
    'RS', 'RO', 'RR', 'SC', 'SP', 'SE', 'TO'
  ];

  constructor(
    private formBuilder: FormBuilder,
    private membroService: MembroService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.checkEditMode();
  }

  initForm(): void {
    this.membroForm = this.formBuilder.group({
      codigo: ['', [Validators.required, Validators.maxLength(20)]],
      nome: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(200)]],
      cpf: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
      rg: ['', Validators.maxLength(20)],
      dataNascimento: ['', Validators.required],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
      telefone: ['', Validators.maxLength(20)],
      celular: ['', Validators.maxLength(20)],
      logradouro: ['', [Validators.required, Validators.maxLength(200)]],
      numero: ['', [Validators.required, Validators.maxLength(10)]],
      complemento: ['', Validators.maxLength(100)],
      bairro: ['', [Validators.required, Validators.maxLength(100)]],
      cidade: ['', [Validators.required, Validators.maxLength(100)]],
      estado: ['', [Validators.required, Validators.maxLength(2)]],
      cep: ['', [Validators.required, Validators.pattern(/^\d{8}$/)]],
      observacoes: ['', Validators.maxLength(1000)]
    });
  }

  checkEditMode(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.membroId = parseInt(id, 10);
      this.pageTitle = 'Editar Membro';
      this.carregarMembro();
    }
  }

  carregarMembro(): void {
    if (!this.membroId) return;

    this.loading = true;
    this.membroService.obterPorId(this.membroId).subscribe({
      next: (membro) => {
        this.membroForm.patchValue({
          ...membro,
          dataNascimento: this.formatarDataParaInput(membro.dataNascimento)
        });
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Erro ao carregar dados do membro.';
        this.loading = false;
        console.error('Erro:', error);
      }
    });
  }

  formatarDataParaInput(data: Date): string {
    const d = new Date(data);
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  get f() {
    return this.membroForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.error = '';

    if (this.membroForm.invalid) {
      return;
    }

    this.loading = true;

    if (this.isEditMode && this.membroId) {
      const request: AtualizarMembroRequest = {
        id: this.membroId,
        ...this.membroForm.value
      };

      this.membroService.atualizar(request).subscribe({
        next: () => {
          this.router.navigate(['/membros']);
        },
        error: (error) => {
          // Extrair mensagem de erro do backend
          if (typeof error.error === 'string') {
            this.error = error.error;
          } else if (error.error?.message) {
            this.error = error.error.message;
          } else if (error.error?.title) {
            this.error = error.error.title;
          } else if (error.message) {
            this.error = error.message;
          } else {
            this.error = 'Erro ao atualizar membro. Tente novamente.';
          }
          this.loading = false;
          console.error('Erro completo:', error);
        }
      });
    } else {
      const request: CriarMembroRequest = this.membroForm.value;

      this.membroService.criar(request).subscribe({
        next: () => {
          this.router.navigate(['/membros']);
        },
        error: (error) => {
          // Extrair mensagem de erro do backend
          if (typeof error.error === 'string') {
            this.error = error.error;
          } else if (error.error?.message) {
            this.error = error.error.message;
          } else if (error.error?.title) {
            this.error = error.error.title;
          } else if (error.message) {
            this.error = error.message;
          } else {
            this.error = 'Erro ao criar membro. Tente novamente.';
          }
          this.loading = false;
          console.error('Erro completo:', error);
        }
      });
    }
  }

  cancelar(): void {
    this.router.navigate(['/membros']);
  }

  formatarCPF(event: any): void {
    let value = event.target.value.replace(/\D/g, '');
    if (value.length > 11) {
      value = value.substring(0, 11);
    }
    this.membroForm.patchValue({ cpf: value });
  }

  formatarCEP(event: any): void {
    let value = event.target.value.replace(/\D/g, '');
    if (value.length > 8) {
      value = value.substring(0, 8);
    }
    this.membroForm.patchValue({ cep: value });
  }

  buscarCEP(): void {
    const cep = this.membroForm.get('cep')?.value;
    if (cep && cep.length === 8) {
      // Integração com API de CEP pode ser adicionada aqui
      console.log('Buscar CEP:', cep);
    }
  }
}
