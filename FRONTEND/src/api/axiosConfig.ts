import axios from "axios";
import { clearSession, getToken } from "../utils/jwt";

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || "/api",
  timeout: 20000,
  headers: { "Content-Type": "application/json" },
});

api.interceptors.request.use((config) => {
  const token = getToken();
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      clearSession();
      if (!window.location.pathname.startsWith("/login")) window.location.assign("/login");
    }
    return Promise.reject(error);
  },
);

export const getApiError = (error: unknown) => {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as { mensagem?: string; title?: string; errors?: Record<string, string[]> };
    if (data?.mensagem) return data.mensagem;
    if (data?.errors) return Object.values(data.errors).flat().join(" ");
    if (data?.title) return data.title;
  }
  return error instanceof Error ? error.message : "Ocorreu um erro inesperado.";
};
