export type AppRole =
  | "ADMINISTRADOR"
  | "SECRETARIA"
  | "LIDER_COMUNIDADE"
  | "UTILIZADOR";

export interface AuthUser {
  id: string;
  nome: string;
  email: string;
  role: AppRole;
  rawRoles: string[];
  permissions: string[];
  profileId?: number;
  comunidadeId?: number;
  estruturaIgrejaId?: number;
}

export interface LoginCredentials {
  userNameOrEmail: string;
  password: string;
}

export interface AuthResponse {
  token?: string;
  accessToken?: string;
  refreshToken?: string;
  userId?: string;
  userName?: string;
  email?: string;
  nomeCompleto?: string;
  role?: string;
  profileId?: number;
  comunidadeId?: number;
  estruturaIgrejaId?: number;
}
