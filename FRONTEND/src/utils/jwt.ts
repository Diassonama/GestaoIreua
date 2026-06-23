import { jwtDecode } from "jwt-decode";
import type { AppRole, AuthResponse, AuthUser } from "../types/auth";

const TOKEN_KEY = "ireua_token";
const USER_KEY = "ireua_user";

type JwtPayload = Record<string, unknown> & { exp?: number; sub?: string };

const claim = (payload: JwtPayload, ...keys: string[]) => {
  for (const key of keys) {
    const value = payload[key];
    if (value !== undefined && value !== null && value !== "") return value;
  }
  return undefined;
};

const toArray = (value: unknown): string[] => {
  if (Array.isArray(value)) return value.map(String);
  if (typeof value === "string") return value.split(",").map((item) => item.trim()).filter(Boolean);
  return [];
};

export const normalizeRole = (role?: string): AppRole => {
  const normalized = (role || "").replace(/[\s_-]/g, "").toUpperCase();
  if (["ADMINISTRADOR", "ADMINGERAL", "ADMIN"].includes(normalized)) return "ADMINISTRADOR";
  if (["SECRETARIA", "SECRETARIOCOMUNIDADE", "SECRETÁRIOCOMUNIDADE"].includes(normalized)) return "SECRETARIA";
  if (["LIDERCOMUNIDADE", "LÍDERCOMUNIDADE"].includes(normalized)) return "LIDER_COMUNIDADE";
  return "UTILIZADOR";
};

export const getToken = () => localStorage.getItem(TOKEN_KEY);
export const setToken = (token: string) => localStorage.setItem(TOKEN_KEY, token);
export const clearSession = () => {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
};

export const decodeToken = (token: string): JwtPayload | null => {
  try {
    return jwtDecode<JwtPayload>(token);
  } catch {
    return null;
  }
};

export const isTokenExpired = (token: string) => {
  const payload = decodeToken(token);
  return !payload?.exp || payload.exp * 1000 <= Date.now();
};

export const buildUser = (token: string, response: AuthResponse = {}): AuthUser => {
  const payload = decodeToken(token) || {};
  const roleClaim = claim(
    payload,
    "role",
    "roles",
    "Role",
    "perfil",
    "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",
  );
  const rawRoles = [...new Set([response.role, ...toArray(roleClaim)].filter(Boolean) as string[])];
  const permissions = toArray(claim(payload, "permissions", "permission", "permissoes"));
  const profileId = Number(response.profileId ?? claim(payload, "ProfileId", "profileId")) || undefined;
  const comunidadeId = Number(response.comunidadeId ?? claim(payload, "ComunidadeId", "comunidadeId")) || undefined;
  const estruturaIgrejaId =
    Number(response.estruturaIgrejaId ?? claim(payload, "EstruturaIgrejaId", "estruturaIgrejaId")) || undefined;

  return {
    id: String(
      response.userId ??
        claim(payload, "nameid", "sub", "userId", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier") ??
        "",
    ),
    nome: String(response.nomeCompleto ?? response.userName ?? claim(payload, "nomeCompleto", "name", "unique_name") ?? "Utilizador"),
    email: String(response.email ?? claim(payload, "email") ?? ""),
    role: normalizeRole(rawRoles[0]),
    rawRoles,
    permissions,
    profileId,
    comunidadeId,
    estruturaIgrejaId,
  };
};

export const saveUser = (user: AuthUser) => localStorage.setItem(USER_KEY, JSON.stringify(user));
export const getSavedUser = (): AuthUser | null => {
  try {
    const value = localStorage.getItem(USER_KEY);
    return value ? (JSON.parse(value) as AuthUser) : null;
  } catch {
    return null;
  }
};
