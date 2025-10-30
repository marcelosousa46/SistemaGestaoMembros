export interface AuditLog {
  id: number;
  usuarioId?: number;
  nomeUsuario?: string;
  acao: string;
  entidade?: string;
  entidadeId?: string;
  descricao?: string;
  ipCliente?: string;
  userAgent?: string;
  dataHora: Date;
}
