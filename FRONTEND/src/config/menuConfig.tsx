import {
  AccountTreeOutlined,
  AccountBalanceWalletOutlined,
  AdminPanelSettingsOutlined,
  BadgeOutlined,
  BarChartOutlined,
  ChurchOutlined,
  DashboardOutlined,
  DescriptionOutlined,
  AttachFileOutlined,
  HistoryOutlined,
  HomeWorkOutlined,
  LocationCityOutlined,
  LocationOnOutlined,
  MapOutlined,
  ManageAccountsOutlined,
  MenuOutlined,
  PeopleOutline,
  MoneyOffOutlined,
  PaymentsOutlined,
  ReceiptLongOutlined,
  PersonOutline,
  PhoneOutlined,
  PriceChangeOutlined,
  RecentActorsOutlined,
  SecurityOutlined,
  SettingsOutlined,
  TextSnippetOutlined,
  WcOutlined,
} from "@mui/icons-material";
import type { SvgIconComponent } from "@mui/icons-material";
import type { AppRole } from "../types/auth";

export interface MenuItemConfig {
  title: string;
  path: string;
  icon: SvgIconComponent;
  roles: AppRole[];
}

const all: AppRole[] = ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE", "UTILIZADOR"];
const management: AppRole[] = ["ADMINISTRADOR", "SECRETARIA", "LIDER_COMUNIDADE"];
const adminSecretary: AppRole[] = ["ADMINISTRADOR", "SECRETARIA"];

export const menuConfig: MenuItemConfig[] = [
  { title: "Dashboard", path: "/dashboard", icon: DashboardOutlined, roles: all },
  { title: "Caixa", path: "/financeiro/caixa", icon: AccountBalanceWalletOutlined, roles: management },
  { title: "Movimentos", path: "/financeiro/movimentos", icon: ReceiptLongOutlined, roles: management },
  { title: "Dívidas", path: "/financeiro/dividas", icon: MoneyOffOutlined, roles: management },
  { title: "Pagamento de cotas", path: "/financeiro/cotas/pagar", icon: PaymentsOutlined, roles: management },
  { title: "Documentos", path: "/documentos", icon: DescriptionOutlined, roles: management },
  { title: "Comunidades", path: "/comunidades", icon: ChurchOutlined, roles: adminSecretary },
  { title: "Pessoas", path: "/pessoas", icon: PeopleOutline, roles: management },
  { title: "Estruturas", path: "/estruturas", icon: AccountTreeOutlined, roles: management },
  { title: "Funções", path: "/funcoes", icon: BadgeOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Tipos de pessoa", path: "/tipos-pessoa", icon: PersonOutline, roles: ["ADMINISTRADOR"] },
  { title: "Formações académicas", path: "/formacoes-academicas", icon: BadgeOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Formações religiosas", path: "/formacoes-religiosas", icon: DescriptionOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Gêneros", path: "/generos", icon: WcOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Estados civis", path: "/estados-civis", icon: HomeWorkOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Endereços", path: "/enderecos", icon: LocationOnOutlined, roles: adminSecretary },
  { title: "Municípios", path: "/municipios", icon: LocationCityOutlined, roles: adminSecretary },
  { title: "Contactos", path: "/contactos", icon: PhoneOutlined, roles: adminSecretary },
  { title: "Visitantes", path: "/visitantes", icon: RecentActorsOutlined, roles: management },
  { title: "Anexos", path: "/anexos-ministro", icon: AttachFileOutlined, roles: management },
  { title: "Tipos de anexos", path: "/tipos-documentos-anexo", icon: DescriptionOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Auditoria", path: "/logs-auditoria", icon: HistoryOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Templates", path: "/templates-documento", icon: TextSnippetOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Preços de documentos", path: "/precos-documento", icon: PriceChangeOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Menus", path: "/menus", icon: MenuOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Perfis", path: "/perfis", icon: AdminPanelSettingsOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Utilizadores", path: "/utilizadores", icon: ManageAccountsOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Permissões", path: "/permissoes", icon: SecurityOutlined, roles: ["ADMINISTRADOR"] },
  { title: "Relatórios", path: "/relatorios", icon: BarChartOutlined, roles: management },
  { title: "Mapas INAR", path: "/mapas-inar", icon: MapOutlined, roles: management },
  { title: "Configurações", path: "/configuracoes", icon: SettingsOutlined, roles: ["ADMINISTRADOR"] },
];
