import { useMemo, useState } from "react";
import {
  AppBar,
  Avatar,
  Box,
  Divider,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Tooltip,
  Typography,
  useMediaQuery,
  useTheme,
} from "@mui/material";
import { LogoutOutlined, MenuOutlined } from "@mui/icons-material";
import { Outlet, useLocation, useNavigate } from "react-router-dom";
import logo from "../assets/ireua_logo.png";
import { menuConfig } from "../config/menuConfig";
import { useAuth } from "../hooks/useAuth";

const drawerWidth = 252;

export function MainLayout() {
  const theme = useTheme();
  const desktop = useMediaQuery(theme.breakpoints.up("lg"));
  const [mobileOpen, setMobileOpen] = useState(false);
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const menuItems = useMemo(() => menuConfig.filter((item) => user && item.roles.includes(user.role)), [user]);

  const handleLogout = () => {
    logout();
    navigate("/login", { replace: true });
  };

  const drawer = (
    <Box sx={{ height: "100%", display: "flex", flexDirection: "column", bgcolor: "#172822", color: "#edf5f2" }}>
      <Box sx={{ height: 72, display: "flex", alignItems: "center", px: 2.25, gap: 1.5 }}>
        <Box component="img" src={logo} alt="IREUA" sx={{ width: 40, height: 44, objectFit: "contain", bgcolor: "white" }} />
        <Box>
          <Typography fontFamily="Georgia, serif" fontWeight={700} fontSize={19}>I.R.E.U.A</Typography>
          <Typography variant="caption" sx={{ color: "#9fb7ae" }}>Sistema de gestão</Typography>
        </Box>
      </Box>
      <Divider sx={{ borderColor: "rgba(255,255,255,.1)" }} />
      <List sx={{ px: 1.25, py: 1.5, overflowY: "auto" }}>
        {menuItems.map((item) => {
          const selected = location.pathname === item.path || location.pathname.startsWith(`${item.path}/`);
          const Icon = item.icon;
          return (
            <ListItemButton
              key={item.path}
              selected={selected}
              onClick={() => { navigate(item.path); setMobileOpen(false); }}
              sx={{
                minHeight: 44,
                mb: 0.35,
                color: selected ? "white" : "#b9ccc5",
                "&.Mui-selected": { bgcolor: "#176b5b", "&:hover": { bgcolor: "#176b5b" } },
                "&:hover": { bgcolor: "rgba(255,255,255,.07)", color: "white" },
              }}
            >
              <ListItemIcon sx={{ minWidth: 38, color: "inherit" }}><Icon fontSize="small" /></ListItemIcon>
              <ListItemText primary={item.title} slotProps={{ primary: { fontSize: 14, fontWeight: selected ? 700 : 500 } }} />
            </ListItemButton>
          );
        })}
      </List>
      <Box sx={{ mt: "auto", p: 1.5 }}>
        <Divider sx={{ mb: 1.5, borderColor: "rgba(255,255,255,.1)" }} />
        <Box sx={{ px: 1, display: "flex", alignItems: "center", gap: 1.25 }}>
          <Avatar sx={{ width: 34, height: 34, bgcolor: "#c48a2a", fontSize: 14 }}>
            {user?.nome?.slice(0, 1).toUpperCase()}
          </Avatar>
          <Box sx={{ minWidth: 0 }}>
            <Typography noWrap fontSize={13.5} fontWeight={700}>{user?.nome}</Typography>
            <Typography noWrap variant="caption" sx={{ color: "#9fb7ae" }}>{user?.role.replaceAll("_", " ")}</Typography>
          </Box>
        </Box>
      </Box>
    </Box>
  );

  return (
    <Box sx={{ display: "flex", minHeight: "100vh" }}>
      <AppBar
        position="fixed"
        color="inherit"
        elevation={0}
        sx={{ ml: { lg: `${drawerWidth}px` }, width: { lg: `calc(100% - ${drawerWidth}px)` }, borderBottom: 1, borderColor: "divider" }}
      >
        <Toolbar sx={{ minHeight: "64px !important" }}>
          {!desktop && <IconButton edge="start" onClick={() => setMobileOpen(true)} sx={{ mr: 1 }}><MenuOutlined /></IconButton>}
          <Box sx={{ flexGrow: 1 }}>
            <Typography fontWeight={700}>Gestão eclesiástica</Typography>
            <Typography variant="caption" color="text.secondary">Igreja de Reavivamento Espiritual Unida de Angola</Typography>
          </Box>
          <Tooltip title="Terminar sessão">
            <IconButton onClick={handleLogout}><LogoutOutlined /></IconButton>
          </Tooltip>
        </Toolbar>
      </AppBar>
      <Box component="nav" sx={{ width: { lg: drawerWidth }, flexShrink: { lg: 0 } }}>
        <Drawer
          variant={desktop ? "permanent" : "temporary"}
          open={desktop || mobileOpen}
          onClose={() => setMobileOpen(false)}
          ModalProps={{ keepMounted: true }}
          sx={{ "& .MuiDrawer-paper": { width: drawerWidth, border: 0 } }}
        >
          {drawer}
        </Drawer>
      </Box>
      <Box component="main" sx={{ flexGrow: 1, minWidth: 0, pt: "64px" }}>
        <Box sx={{ p: { xs: 2, md: 3.5 }, maxWidth: 1500, mx: "auto" }}><Outlet /></Box>
      </Box>
    </Box>
  );
}
