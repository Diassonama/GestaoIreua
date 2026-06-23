import { Navigate, Route, Routes, useParams } from "react-router-dom";
import { AuthLayout } from "../layouts/AuthLayout";
import { MainLayout } from "../layouts/MainLayout";
import { Login } from "../pages/auth/Login";
import { Configuracoes } from "../pages/configuracoes/Configuracoes";
import { Dashboard } from "../pages/dashboard/Dashboard";
import { PagamentoDocumento } from "../pages/documentos/PagamentoDocumento";
import { ValidarCredencial } from "../pages/documentos/ValidarCredencial";
import { CaixaDashboard } from "../pages/financeiro/CaixaDashboard";
import { DividasCotas } from "../pages/financeiro/DividasCotas";
import { MovimentosCaixa } from "../pages/financeiro/MovimentosCaixa";
import { PagamentoCotas } from "../pages/financeiro/PagamentoCotas";
import { NotFound } from "../pages/not-found/NotFound";
import { PermissoesPerfil } from "../pages/permissoes/PermissoesPerfil";
import { Relatorios } from "../pages/relatorios/Relatorios";
import { ResourceDetails } from "../pages/resources/ResourceDetails";
import { ResourceForm } from "../pages/resources/ResourceForm";
import { ResourceList } from "../pages/resources/ResourceList";
import { Unauthorized } from "../pages/unauthorized/Unauthorized";
import type { AppRole } from "../types/auth";
import { PrivateRoute } from "./PrivateRoute";

const rolesByResource: Record<string, AppRole[]> = {
  documentos: ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"],
  "templates-documento": ["ADMINISTRADOR"],
  "precos-documento": ["ADMINISTRADOR"],
  comunidades: ["ADMINISTRADOR", "SECRETARIA"],
  pessoas: ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"],
  estruturas: ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"],
  funcoes: ["ADMINISTRADOR"],
  "tipos-pessoa": ["ADMINISTRADOR"],
  generos: ["ADMINISTRADOR"],
  "estados-civis": ["ADMINISTRADOR"],
  enderecos: ["ADMINISTRADOR", "SECRETARIA"],
  contactos: ["ADMINISTRADOR", "SECRETARIA"],
  visitantes: ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"],
  "anexos-ministro": ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"],
  "tipos-documentos-anexo": ["ADMINISTRADOR"],
  "logs-auditoria": ["ADMINISTRADOR"],
  menus: ["ADMINISTRADOR"],
  perfis: ["ADMINISTRADOR"],
};

function ResourceAccess({ children }: { children: React.ReactNode }) {
  const { resourceKey = "" } = useParams();
  const roles = rolesByResource[resourceKey] || ["ADMINISTRADOR"];
  return <PrivateRoute allowedRoles={roles}>{children}</PrivateRoute>;
}

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/validar-credencial/:codigo" element={<ValidarCredencial />} />
      <Route element={<AuthLayout />}>
        <Route path="/login" element={<Login />} />
      </Route>

      <Route
        element={
          <PrivateRoute>
            <MainLayout />
          </PrivateRoute>
        }
      >
        <Route index element={<Navigate to="/dashboard" replace />} />
        <Route path="/dashboard" element={<Dashboard />} />
        <Route path="/relatorios" element={<PrivateRoute allowedRoles={["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"]}><Relatorios /></PrivateRoute>} />
        <Route path="/configuracoes" element={<PrivateRoute allowedRoles={["ADMINISTRADOR"]}><Configuracoes /></PrivateRoute>} />
        <Route path="/unauthorized" element={<Unauthorized />} />
        <Route path="/documentos/pagamento" element={<PrivateRoute allowedRoles={["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"]}><PagamentoDocumento /></PrivateRoute>} />
        <Route path="/financeiro/caixa" element={<PrivateRoute allowedRoles={["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"]}><CaixaDashboard /></PrivateRoute>} />
        <Route path="/financeiro/movimentos" element={<PrivateRoute allowedRoles={["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"]}><MovimentosCaixa /></PrivateRoute>} />
        <Route path="/financeiro/dividas" element={<PrivateRoute allowedRoles={["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"]}><DividasCotas /></PrivateRoute>} />
        <Route path="/financeiro/cotas/pagar" element={<PrivateRoute allowedRoles={["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"]}><PagamentoCotas /></PrivateRoute>} />
        <Route path="/permissoes" element={<PrivateRoute allowedRoles={["ADMINISTRADOR"]}><PermissoesPerfil /></PrivateRoute>} />

        <Route path="/:resourceKey" element={<ResourceAccess><ResourceList /></ResourceAccess>} />
        <Route path="/:resourceKey/novo" element={<ResourceAccess><ResourceForm /></ResourceAccess>} />
        <Route path="/:resourceKey/editar/:id" element={<ResourceAccess><ResourceForm /></ResourceAccess>} />
        <Route path="/:resourceKey/:id" element={<ResourceAccess><ResourceDetails /></ResourceAccess>} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
