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
import { MapasInar } from "../pages/relatorios/MapasInar";
import { Relatorios } from "../pages/relatorios/Relatorios";
import { ResourceDetails } from "../pages/resources/ResourceDetails";
import { ResourceForm } from "../pages/resources/ResourceForm";
import { ResourceList } from "../pages/resources/ResourceList";
import { Unauthorized } from "../pages/unauthorized/Unauthorized";
import { MenuRoute } from "./MenuRoute";
import { PrivateRoute } from "./PrivateRoute";

function ResourceAccess({ children }: { children: React.ReactNode }) {
  const { resourceKey = "" } = useParams();
  return <MenuRoute key={resourceKey}>{children}</MenuRoute>;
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
        <Route path="/dashboard" element={<MenuRoute><Dashboard /></MenuRoute>} />
        <Route path="/relatorios" element={<MenuRoute><Relatorios /></MenuRoute>} />
        <Route path="/mapas-inar" element={<MenuRoute><MapasInar /></MenuRoute>} />
        <Route path="/configuracoes" element={<MenuRoute><Configuracoes /></MenuRoute>} />
        <Route path="/unauthorized" element={<Unauthorized />} />
        <Route path="/documentos/pagamento" element={<MenuRoute><PagamentoDocumento /></MenuRoute>} />
        <Route path="/financeiro/caixa" element={<MenuRoute><CaixaDashboard /></MenuRoute>} />
        <Route path="/financeiro/movimentos" element={<MenuRoute><MovimentosCaixa /></MenuRoute>} />
        <Route path="/financeiro/dividas" element={<MenuRoute><DividasCotas /></MenuRoute>} />
        <Route path="/financeiro/cotas/pagar" element={<MenuRoute><PagamentoCotas /></MenuRoute>} />
        <Route path="/permissoes" element={<MenuRoute><PermissoesPerfil /></MenuRoute>} />

        <Route path="/:resourceKey" element={<ResourceAccess><ResourceList /></ResourceAccess>} />
        <Route path="/:resourceKey/novo" element={<ResourceAccess><ResourceForm /></ResourceAccess>} />
        <Route path="/:resourceKey/editar/:id" element={<ResourceAccess><ResourceForm /></ResourceAccess>} />
        <Route path="/:resourceKey/:id" element={<ResourceAccess><ResourceDetails /></ResourceAccess>} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
