import { Box, Button, Typography } from "@mui/material";
import { ArrowBackOutlined, LockOutlined } from "@mui/icons-material";
import { useNavigate } from "react-router-dom";

export function Unauthorized() {
  const navigate = useNavigate();
  return (
    <Box sx={{ minHeight: "65vh", display: "grid", placeItems: "center", textAlign: "center" }}>
      <Box>
        <LockOutlined color="primary" sx={{ fontSize: 58 }} />
        <Typography variant="h1" sx={{ mt: 2 }}>Acesso não autorizado</Typography>
        <Typography color="text.secondary" sx={{ mt: 1, mb: 3 }}>Não tens permissão para acessar esta página.</Typography>
        <Button variant="contained" startIcon={<ArrowBackOutlined />} onClick={() => navigate("/dashboard")}>Voltar ao Dashboard</Button>
      </Box>
    </Box>
  );
}
