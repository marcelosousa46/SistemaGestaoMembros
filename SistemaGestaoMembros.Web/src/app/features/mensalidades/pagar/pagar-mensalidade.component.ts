import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MensalidadeService } from '../../../core/services/mensalidade.service';
import { Mensalidade, PagarMensalidadeRequest, FormaPagamento, getFormaPagamentoLabel } from '../../../core/models/mensalidade.model';

@Component({
  selector: 'app-pagar-mensalidade',
  templateUrl: './pagar-mensalidade.component.html',
  styleUrls: ['./pagar-mensalidade.component.scss']
})
export class PagarMensalidadeComponent implements OnInit {
  pagamentoForm!: FormGroup;
  mensalidade: Mensalidade | null = null;
  loading = false;
  submitted = false;
  error = '';
  mensalidadeId: number | null = null;

  formasPagamento = [
    { value: FormaPagamento.Dinheiro, label: 'Dinheiro' },
    { value: FormaPagamento.CartaoDebito, label: 'Cartão de Débito' },
    { value: FormaPagamento.CartaoCredito, label: 'Cartão de Crédito' },
    { value: FormaPagamento.Pix, label: 'PIX' },
    { value: FormaPagamento.TransferenciaBancaria, label: 'Transferência Bancária' },
    { value: FormaPagamento.Boleto, label: 'Boleto' },
    { value: FormaPagamento.Cheque, label: 'Cheque' }
  ];

  constructor(
    private formBuilder: FormBuilder,
    private mensalidadeService: MensalidadeService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.carregarMensalidade();
  }

  initForm(): void {
    const hoje = new Date().toISOString().split('T')[0];

    this.pagamentoForm = this.formBuilder.group({
      valorPago: [0, [Validators.required, Validators.min(0.01)]],
      formaPagamento: [FormaPagamento.Dinheiro, Validators.required],
      dataPagamento: [hoje, Validators.required]
    });
  }

  carregarMensalidade(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.mensalidadeId = parseInt(id, 10);
      this.loading = true;

      this.mensalidadeService.obterPorId(this.mensalidadeId).subscribe({
        next: (mensalidade) => {
          this.mensalidade = mensalidade;
          this.pagamentoForm.patchValue({
            valorPago: mensalidade.valorTotal
          });
          this.loading = false;
        },
        error: (error) => {
          this.error = 'Erro ao carregar mensalidade.';
          this.loading = false;
          console.error('Erro:', error);
        }
      });
    }
  }

  get f() {
    return this.pagamentoForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.error = '';

    if (this.pagamentoForm.invalid || !this.mensalidadeId) {
      return;
    }

    this.loading = true;

    const request: PagarMensalidadeRequest = {
      mensalidadeId: this.mensalidadeId,
      valorPago: this.pagamentoForm.value.valorPago,
      formaPagamento: this.pagamentoForm.value.formaPagamento,
      dataPagamento: new Date(this.pagamentoForm.value.dataPagamento)
    };

    this.mensalidadeService.pagar(request).subscribe({
      next: () => {
        alert('Pagamento realizado com sucesso!');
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
          this.error = 'Erro ao processar pagamento. Tente novamente.';
        }
        this.loading = false;
        console.error('Erro completo:', error);
      }
    });
  }

  cancelar(): void {
    this.router.navigate(['/mensalidades']);
  }

  formatarMoeda(valor: number): string {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(valor);
  }

  formatarData(data: Date): string {
    return new Date(data).toLocaleDateString('pt-BR');
  }
}
