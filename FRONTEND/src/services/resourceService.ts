import { api } from "../api/axiosConfig";
import type { ResourceConfig, ResourceRecord } from "../types/resource";

const asList = (data: unknown): ResourceRecord[] => {
  if (Array.isArray(data)) return data as ResourceRecord[];
  if (data && typeof data === "object") {
    const value = data as Record<string, unknown>;
    const nested = value.data ?? value.items ?? value.registos;
    if (Array.isArray(nested)) return nested as ResourceRecord[];
  }
  return [];
};

export const resourceService = {
  async getAll(config: ResourceConfig) {
    const { data } = await api.get(config.listPath ?? config.endpoint);
    return asList(data);
  },

  async download(config: ResourceConfig, id: string) {
    const response = await api.get<Blob>(`${config.endpoint}/${id}/pdf`, { responseType: "blob" });
    const disposition = response.headers["content-disposition"] as string | undefined;
    const encodedName = disposition?.match(/filename\*=UTF-8''([^;]+)/i)?.[1];
    const simpleName = disposition?.match(/filename="?([^";]+)"?/i)?.[1];
    const fileName = encodedName ? decodeURIComponent(encodedName) : simpleName || `documento-${id}.pdf`;
    const url = URL.createObjectURL(response.data);
    const link = document.createElement("a");
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
  },
  async getById(config: ResourceConfig, id: string) {
    const { data } = await api.get<ResourceRecord>(`${config.endpoint}/${id}`);
    return data;
  },
  async create(config: ResourceConfig, payload: ResourceRecord) {
    const { data } = await api.post(config.createPath, payload);
    return data;
  },
  async update(config: ResourceConfig, id: string, payload: ResourceRecord) {
    const path = config.updatePath?.(id) ?? config.endpoint;
    const { data } = await api.put(path, { ...payload, id: Number(id) });
    return data;
  },
  async delete(config: ResourceConfig, id: string) {
    await api.delete(`${config.endpoint}/${id}`);
  },
};
