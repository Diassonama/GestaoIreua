import { Paper, Typography } from "@mui/material";
import { PageHeader } from "../../components/PageHeader/PageHeader";

export function Configuracoes() {
  return (
    <>
      <PageHeader title="Configurações" description="Parâmetros administrativos e regras operacionais." />
      <Paper variant="outlined" sx={{ p: 3 }}>
        <Typography variant="h3">Configuração central</Typography>
        <Typography color="text.secondary" sx={{ mt: 1 }}>
          Os parâmetros de exercício, paginação e cotas são administrados pelo módulo de configuração da API.
        </Typography>
      </Paper>
    </>
  );
}
