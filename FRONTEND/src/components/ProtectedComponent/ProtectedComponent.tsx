import type { ReactNode } from "react";
import type { AppRole } from "../../types/auth";
import { useAuth } from "../../hooks/useAuth";

interface Props {
  allowedRoles?: AppRole[];
  permissions?: string[];
  children: ReactNode;
}

export function ProtectedComponent({ allowedRoles, permissions, children }: Props) {
  const { hasRole, hasPermission } = useAuth();
  if (allowedRoles?.length && !hasRole(allowedRoles)) return null;
  if (permissions?.length && !hasPermission(permissions)) return null;
  return children;
}
