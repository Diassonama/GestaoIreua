import { createContext, useCallback, useEffect, useMemo, useState, type ReactNode } from "react";
import { authService } from "../services/authService";
import type { AppRole, AuthUser, LoginCredentials } from "../types/auth";
import {
  buildUser,
  clearSession,
  getSavedUser,
  getToken,
  isTokenExpired,
  saveUser,
  setToken,
} from "../utils/jwt";

interface AuthContextValue {
  user: AuthUser | null;
  loading: boolean;
  isAuthenticated: boolean;
  login: (credentials: LoginCredentials) => Promise<void>;
  logout: () => void;
  hasRole: (roles: AppRole[]) => boolean;
  hasPermission: (permissions: string[]) => boolean;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const token = getToken();
    if (!token || isTokenExpired(token)) {
      clearSession();
      setLoading(false);
      return;
    }
    const saved = getSavedUser();
    const currentUser = saved || buildUser(token);
    saveUser(currentUser);
    setUser(currentUser);
    setLoading(false);
  }, []);

  const login = useCallback(async (credentials: LoginCredentials) => {
    const response = await authService.login(credentials);
    const token = response.token || response.accessToken;
    if (!token) throw new Error("A API não retornou um token de acesso.");
    const authenticatedUser = buildUser(token, response);
    setToken(token);
    saveUser(authenticatedUser);
    setUser(authenticatedUser);
  }, []);

  const logout = useCallback(() => {
    clearSession();
    setUser(null);
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      loading,
      isAuthenticated: Boolean(user && getToken()),
      login,
      logout,
      hasRole: (roles) => Boolean(user && roles.includes(user.role)),
      hasPermission: (permissions) =>
        Boolean(user && permissions.some((permission) => user.permissions.includes(permission))),
    }),
    [user, loading, login, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
