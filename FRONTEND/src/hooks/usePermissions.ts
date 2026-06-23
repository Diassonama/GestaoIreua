import { useAuth } from "./useAuth";

export const usePermissions = () => {
  const { hasRole, hasPermission, user } = useAuth();
  return { hasRole, hasPermission, role: user?.role, permissions: user?.permissions ?? [] };
};
