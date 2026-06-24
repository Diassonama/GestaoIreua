import { createContext, useEffect, useMemo, useState } from "react";
import type { ReactNode } from "react";
import { api } from "../api/axiosConfig";
import { useAuth } from "../hooks/useAuth";

export interface ApiMenuItem {
  id: number;
  title: string;
  icon?: string | null;
  route?: string | null;
  parentId?: number | null;
  order: number;
}

interface MenuPermissionsContextValue {
  menus: ApiMenuItem[];
  loading: boolean;
  error: string | null;
  canAccessPath: (pathname: string) => boolean;
}

export const MenuPermissionsContext = createContext<MenuPermissionsContextValue | undefined>(undefined);

export function MenuPermissionsProvider({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  const [menus, setMenus] = useState<ApiMenuItem[]>([]);
  const [loading, setLoading] = useState(Boolean(user));
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!user) {
      setMenus([]);
      setLoading(false);
      return;
    }

    let active = true;
    setLoading(true);
    setError(null);

    api
      .get<ApiMenuItem[]>("/Auth/menus")
      .then((response) => {
        if (active) setMenus(response.data);
      })
      .catch(() => {
        if (active) {
          setMenus([]);
          setError("Não foi possível carregar os menus.");
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [user]);

  const allowedRoutes = useMemo(
    () =>
      menus
        .map((menu) => normalizePath(menu.route))
        .filter((route): route is string => Boolean(route)),
    [menus],
  );

  const value = useMemo<MenuPermissionsContextValue>(
    () => ({
      menus,
      loading,
      error,
      canAccessPath: (pathname) => {
        if (user?.role === "ADMINISTRADOR") return true;
        const normalizedPath = normalizePath(pathname);
        if (!normalizedPath) return false;
        return allowedRoutes.some(
          (route) => normalizedPath === route || normalizedPath.startsWith(`${route}/`),
        );
      },
    }),
    [allowedRoutes, error, loading, menus, user?.role],
  );

  return <MenuPermissionsContext.Provider value={value}>{children}</MenuPermissionsContext.Provider>;
}

function normalizePath(path?: string | null) {
  if (!path) return null;
  const withoutQuery = path.split("?")[0].split("#")[0].trim();
  if (!withoutQuery) return null;
  const withSlash = withoutQuery.startsWith("/") ? withoutQuery : `/${withoutQuery}`;
  return withSlash.length > 1 ? withSlash.replace(/\/+$/, "") : withSlash;
}
