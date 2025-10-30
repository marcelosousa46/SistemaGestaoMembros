export interface Usuario {
  id: number;
  nome: string;
  email: string;
  roles: string | string[];  // Aceita string ou array
  dataCadastro: Date;
}

export interface LoginRequest {
  email: string;
  senha: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  expiracao: string;
  expiracaoRefreshToken: string;
  nome: string;
  email: string;
  roles: string[];
}

export interface RegistrarRequest {
  nome: string;
  email: string;
  senha: string;
  confirmarSenha: string;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface EsqueciSenhaRequest {
  email: string;
}

export interface RedefinirSenhaRequest {
  email: string;
  token: string;
  novaSenha: string;
  confirmarSenha: string;
}

export interface AlterarSenhaRequest {
  senhaAtual: string;
  novaSenha: string;
  confirmarSenha: string;
}
