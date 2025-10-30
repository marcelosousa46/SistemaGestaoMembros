import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MensalidadeService } from '../../../core/services/mensalidade.service';
import { MembroService } from '../../../core/services/membro.service';
import { CriarMensalidadeRequest } from '../../../core/models/mensalidade.model';
import { Membro } from '../../../core/models/membro.model';

@Component({
  selector: 'app-criar-mensalidade',
  templateUrl: './criar-mensalidade.component.html',
  styleUrls: ['./criar-mensalidade.component.scss']
})
export class CriarMensalidadeComponent implements OnInit {
  mensalidadeForm!: FormGroup;
  membros: Membro[] = [];
  loading = false;
  submitted = false;
  error = '';

  constructor(
    private formBuilder: FormBuilder,
    private mensalidadeService: MensalidadeService,
    private membroService: MembroService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.carregarMembros();
  }

  initForm(): void {
    // Competência padrão: mês/ano atual
    const hoje = new Date();
    const competenciaPadrao = `${String(hoje.getMonth() + 1).padStart(2, '0')}/${hoje.getFullYear()}`;

    // Vencimento padrão: dia 10 do mês atual
    const vencimentoPadrao = new Date(hoje.getFullYear(), hoje.getMonth(), 10);
    const vencimentoStr = vencimentoPadrao.toISOString().split('T')[0];

    this.mensalidadeForm = this.formBuilder.group({
      membroId: ['', Validators.required],
      planoId: [1, Validators.required], // Plano padrão
      competencia: [competenciaPadrao, [Validators.required, Validators.pattern(/^\d{2}\/\d{4}$/)]],
      dataVencimento: [vencimentoStr, Validators.required],
      valorOriginal: [0, [Validators.required, Validators.min(0.01)]]
    });
  }

  carregarMembros(): void {
    this.membroService.obterTodos().subscribe({
      next: (membros) => {
        this.membros = membros;
      },
      error: (error) => {
        this.error = 'Erro ao carregar membros.';
        console.error('Erro:', error);
      }
    });
  }

  get f() {
    return this.mensalidadeForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.error = '';

    if (this.mensalidadeForm.invalid) {
      return;
    }

    this.loading = true;

    const request: CriarMensalidadeRequest = {
      membroId: parseInt(this.mensalidadeForm.value.membroId),
      planoId: parseInt(this.mensalidadeForm.value.planoId),
      competencia: this.mensalidadeForm.value.competencia,
      dataVencimento: new Date(this.mensalidadeForm.value.dataVencimento),
      valorOriginal: parseFloat(this.mensalidadeForm.value.valorOriginal)
    };

    this.mensalidadeService.criar(request).subscribe({
      next: () => {
        alert('Mensalidade gerada com sucesso!');
        this.router.navigate(['/mensalidades']);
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
          this.error = 'Erro ao gerar mensalidade. Tente novamente.';
        }
        this.loading = false;
        console.error('Erro completo:', error);
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/mensalidades']);
  }

  gerarCompetenciaProximoMes(): void {
    const hoje = new Date();
    const proximoMes = new Date(hoje.getFullYear(), hoje.getMonth() + 1, 1);
    const competencia = `${String(proximoMes.getMonth() + 1).padStart(2, '0')}/${proximoMes.getFullYear()}`;
    const vencimento = new Date(proximoMes.getFullYear(), proximoMes.getMonth(), 10);

    this.mensalidadeForm.patchValue({
      competencia: competencia,
      dataVencimento: vencimento.toISOString().split('T')[0]
    });
  }
}
