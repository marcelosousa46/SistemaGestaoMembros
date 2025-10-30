export enum StatusMensalidade {
  Pendente = 1,
  Paga = 2,
  Vencida = 3,
  Cancelada = 4,
  PagamentoParcial = 5
}

export enum FormaPagamento {
  Dinheiro = 1,
  CartaoDebito = 2,
  CartaoCredito = 3,
  Pix = 4,
  TransferenciaBancaria = 5,
  Boleto = 6,
  Cheque = 7
}

export interface Mensalidade {
  id: number;
  membroId: number;
  nomeMembro: string;
  planoId: number;
  nomePlano: string;
  competencia: string;
  dataVencimento: Date;
  valorOriginal: number;
  valorDesconto: number;
  valorMulta: number;
  valorJuros: number;
  valorTotal: number;
  valorPago: number;
  dataPagamento?: Date;
  formaPagamento?: FormaPagamento;
  status: StatusMensalidade;
  numeroRecibo?: string;
}

export interface CriarMensalidadeRequest {
  membroId: number;
  planoId: number;
  competencia: string;
  dataVencimento: Date;
  valorOriginal: number;
}

export interface PagarMensalidadeRequest {
  mensalidadeId: number;
  valorPago: number;
  formaPagamento: FormaPagamento;
  dataPagamento: Date;
}

export function getStatusMensalidadeLabel(status: StatusMensalidade): string {
  switch (status) {
    case StatusMensalidade.Pendente:
      return 'Pendente';
    case StatusMensalidade.Paga:
      return 'Paga';
    case StatusMensalidade.Vencida:
      return 'Vencida';
    case StatusMensalidade.Cancelada:
      return 'Cancelada';
    case StatusMensalidade.PagamentoParcial:
      return 'Pagamento Parcial';
    default:
      return 'Desconhecido';
  }
}

export function getStatusMensalidadeBadgeClass(status: StatusMensalidade): string {
  switch (status) {
    case StatusMensalidade.Pendente:
      return 'badge-warning';
    case StatusMensalidade.Paga:
      return 'badge-success';
    case StatusMensalidade.Vencida:
      return 'badge-danger';
    case StatusMensalidade.Cancelada:
      return 'badge-secondary';
    case StatusMensalidade.PagamentoParcial:
      return 'badge-info';
    default:
      return 'badge-light';
  }
}

export function getFormaPagamentoLabel(forma: FormaPagamento): string {
  switch (forma) {
    case FormaPagamento.Dinheiro:
      return 'Dinheiro';
    case FormaPagamento.CartaoDebito:
      return 'Cartão de Débito';
    case FormaPagamento.CartaoCredito:
      return 'Cartão de Crédito';
    case FormaPagamento.Pix:
      return 'PIX';
    case FormaPagamento.TransferenciaBancaria:
      return 'Transferência Bancária';
    case FormaPagamento.Boleto:
      return 'Boleto';
    case FormaPagamento.Cheque:
      return 'Cheque';
    default:
      return 'Desconhecido';
  }
}
