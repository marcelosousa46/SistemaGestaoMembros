export interface Plano {
  id: number;
  nome: string;
  descricao: string;
  valorMensal: number;
  diaVencimento: number;
  ativo: boolean;
  permiteDesconto: boolean;
  descontoMaximo: number;
  multiplicadorPontos: number;
  dataCriacao: Date;
  dataAtualizacao?: Date;
}

export interface CriarPlanoRequest {
  nome: string;
  descricao: string;
  valorMensal: number;
  diaVencimento: number;
  permiteDesconto: boolean;
  descontoMaximo: number;
  multiplicadorPontos: number;
}

export interface AtualizarPlanoRequest {
  id: number;
  nome: string;
  descricao: string;
  valorMensal: number;
  diaVencimento: number;
  permiteDesconto: boolean;
  descontoMaximo: number;
  multiplicadorPontos: number;
}
