import { api } from "../api/axiosConfig";
import type { AuthResponse, LoginCredentials } from "../types/auth";

export const authService = {
  async login(credentials: LoginCredentials) {
    const { data } = await api.post<AuthResponse>("/Auth/login", credentials);
    return data;
  },
};
