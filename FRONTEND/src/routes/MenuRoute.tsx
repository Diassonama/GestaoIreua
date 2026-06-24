import type { ReactNode } from "react";
import { Navigate, useLocation } from "react-router-dom";
import { Loading } from "../components/Loading/Loading";
import { useMenuPermissions } from "../hooks/useMenuPermissions";

export function MenuRoute({ children }: { children: ReactNode }) {
  const location = useLocation();
  const { canAccessPath, loading } = useMenuPermissions();

  if (loading) return <Loading label="A carregar permissões..." />;

  if (!canAccessPath(location.pathname)) {
    return <Navigate to="/unauthorized" replace />;
  }

  return children;
}
