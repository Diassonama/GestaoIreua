import { Box } from "@mui/material";
import { Outlet } from "react-router-dom";

export function AuthLayout() {
  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "#eef2f0", display: "grid", placeItems: "center", p: 2 }}>
      <Outlet />
    </Box>
  );
}
