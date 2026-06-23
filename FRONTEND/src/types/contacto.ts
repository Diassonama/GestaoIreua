export interface Contacto {
  id: number;
  tipoContactoId: number;
  valor: string;
  responsavelLider: string;
  comunidadeId?: number;
  estruturaIgrejaId?: number;
}

export interface TipoContacto {
  id: number;
  nome: string;
  isActive: boolean;
}

export interface CriarContacto {
  tipoContactoId: number;
  valor: string;
  responsavelLider: string;
  comunidadeId?: number;
  estruturaIgrejaId?: number;
}
