import { useContext } from "react";
import { MenuPermissionsContext } from "../contexts/MenuPermissionsContext";

export const useMenuPermissions = () => {
  const context = useContext(MenuPermissionsContext);
  if (!context) throw new Error("useMenuPermissions deve ser utilizado dentro de MenuPermissionsProvider.");
  return context;
};
