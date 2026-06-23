import { createTheme } from "@mui/material/styles";

export const theme = createTheme({
  palette: {
    mode: "light",
    primary: { main: "#176b5b", dark: "#114f44", light: "#dceee9" },
    secondary: { main: "#c48a2a" },
    error: { main: "#b63a3a" },
    background: { default: "#f3f5f4", paper: "#ffffff" },
    text: { primary: "#182421", secondary: "#64706d" },
    divider: "#dfe5e2",
  },
  shape: { borderRadius: 6 },
  typography: {
    fontFamily: '"Inter", "Segoe UI", Arial, sans-serif',
    h1: { fontSize: "1.75rem", fontWeight: 700, letterSpacing: 0 },
    h2: { fontSize: "1.35rem", fontWeight: 700, letterSpacing: 0 },
    h3: { fontSize: "1.05rem", fontWeight: 700, letterSpacing: 0 },
    button: { textTransform: "none", fontWeight: 650, letterSpacing: 0 },
  },
  components: {
    MuiButton: {
      defaultProps: { disableElevation: true },
      styleOverrides: { root: { minHeight: 38 } },
    },
    MuiPaper: {
      styleOverrides: { root: { backgroundImage: "none" } },
    },
    MuiTableCell: {
      styleOverrides: {
        head: { fontWeight: 700, color: "#3f4e4a", backgroundColor: "#f6f8f7" },
      },
    },
  },
});
