export enum StatusMembro {
  Ativo = 0,
  Inativo = 1,
  Afastado = 2,
  Desligado = 3
}

export interface Membro {
  id: number;
  codigo: string;
  nome: string;
  cpf: string;
  rg?: string;
  dataNascimento: Date;
  email: string;
  telefone?: string;
  celular?: string;
  logradouro: string;
  numero: string;
  complemento?: string;
  bairro: string;
  cidade: string;
  estado: string;
  cep: string;
  status: StatusMembro;
  observacoes?: string;
  dataCadastro: Date;
  dataAtualizacao?: Date;
}

export interface CriarMembroRequest {
  codigo: string;
  nome: string;
  cpf: string;
  rg?: string;
  dataNascimento: string;
  email: string;
  telefone?: string;
  celular?: string;
  logradouro: string;
  numero: string;
  complemento?: string;
  bairro: string;
  cidade: string;
  estado: string;
  cep: string;
  observacoes?: string;
}

export interface AtualizarMembroRequest extends CriarMembroRequest {
  id: number;
}
