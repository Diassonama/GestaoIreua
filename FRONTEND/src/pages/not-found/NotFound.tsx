import { Box, Button, Typography } from "@mui/material";
import { HomeOutlined } from "@mui/icons-material";
import { useNavigate } from "react-router-dom";

export function NotFound() {
  const navigate = useNavigate();
  return (
    <Box sx={{ minHeight: "65vh", display: "grid", placeItems: "center", textAlign: "center" }}>
      <Box>
        <Typography fontSize={72} fontWeight={800} color="primary.main">404</Typography>
        <Typography variant="h1">Página não encontrada</Typography>
        <Typography color="text.secondary" sx={{ mt: 1, mb: 3 }}>O endereço informado não existe ou foi alterado.</Typography>
        <Button variant="contained" startIcon={<HomeOutlined />} onClick={() => navigate("/dashboard")}>Ir ao Dashboard</Button>
      </Box>
    </Box>
  );
}
