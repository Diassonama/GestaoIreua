import type { ReactNode } from "react";
import { Navigate, useLocation } from "react-router-dom";
import { Loading } from "../components/Loading/Loading";
import { useAuth } from "../hooks/useAuth";
import type { AppRole } from "../types/auth";

interface Props {
  children: ReactNode;
  allowedRoles?: AppRole[];
}

export function PrivateRoute({ children, allowedRoles }: Props) {
  const { loading, isAuthenticated, user } = useAuth();
  const location = useLocation();

  if (loading) return <Loading label="A validar sessão..." />;
  if (!isAuthenticated) return <Navigate to="/login" replace state={{ from: location.pathname }} />;
  if (allowedRoles?.length && (!user || !allowedRoles.includes(user.role))) {
    return <Navigate to="/unauthorized" replace />;
  }
  return children;
}
