import { api } from "../api/axiosConfig";
import type { Contacto, CriarContacto, TipoContacto } from "../types/contacto";

export const contactoService = {
  async getByComunidade(comunidadeId: number) {
    const { data } = await api.get<Contacto[]>("/Contacto");
    return data.filter((contacto) => contacto.comunidadeId === comunidadeId);
  },

  async getByEstrutura(estruturaIgrejaId: number) {
    const { data } = await api.get<Contacto[]>("/Contacto");
    return data.filter((contacto) => contacto.estruturaIgrejaId === estruturaIgrejaId);
  },

  async getTipos() {
    const { data } = await api.get<TipoContacto[]>("/TiposContacto");
    return data
      .filter((tipo) => tipo.id > 0 && tipo.isActive)
      .sort((a, b) => a.nome.localeCompare(b.nome, "pt"));
  },

  async create(payload: CriarContacto) {
    const { data } = await api.post<Contacto>("/Contacto/cadastrar", payload);
    return data;
  },

  async update(id: number, payload: CriarContacto) {
    const { data } = await api.put<Contacto>(`/Contacto/atualizar/${id}`, payload);
    return data;
  },

  async delete(id: number) {
    await api.delete(`/Contacto/${id}`);
  },
};
