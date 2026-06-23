import { useState } from "react";
import { Alert, Box, Button, Paper, TextField, Typography } from "@mui/material";
import { AssessmentOutlined } from "@mui/icons-material";
import { api, getApiError } from "../../api/axiosConfig";
import { PageHeader } from "../../components/PageHeader/PageHeader";

interface Balance {
  totalArrecadadoCotas: number;
  totalArrecadadoTaxas: number;
  totalGeral: number;
}

const today = new Date().toISOString().slice(0, 10);
const yearStart = `${new Date().getFullYear()}-01-01`;

export function Relatorios() {
  const [de, setDe] = useState(yearStart);
  const [ate, setAte] = useState(today);
  const [data, setData] = useState<Balance | null>(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const load = async () => {
    setLoading(true);
    setError("");
    try {
      const response = await api.get<Balance>("/Financeiro/balanco", { params: { de, ate } });
      setData(response.data);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  };

  return (
    <>
      <PageHeader title="Relatórios" description="Análise financeira por período." />
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Paper variant="outlined" sx={{ p: 2.5, mb: 2 }}>
        <Box sx={{ display: "flex", flexWrap: "wrap", alignItems: "center", gap: 2 }}>
          <TextField type="date" label="Data inicial" value={de} onChange={(event) => setDe(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          <TextField type="date" label="Data final" value={ate} onChange={(event) => setAte(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          <Button variant="contained" startIcon={<AssessmentOutlined />} onClick={load} disabled={loading}>{loading ? "A consultar..." : "Gerar resumo"}</Button>
        </Box>
      </Paper>
      {data && (
        <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "repeat(3, 1fr)" }, gap: 2 }}>
          {[
            ["Cotas mensais", data.totalArrecadadoCotas],
            ["Taxas documentais", data.totalArrecadadoTaxas],
            ["Total arrecadado", data.totalGeral],
          ].map(([label, value]) => (
            <Paper variant="outlined" sx={{ p: 2.5 }} key={String(label)}>
              <Typography color="text.secondary">{label}</Typography>
              <Typography fontSize={26} fontWeight={750} sx={{ mt: 1 }}>{Number(value).toLocaleString("pt-AO", { style: "currency", currency: "AOA" })}</Typography>
            </Paper>
          ))}
        </Box>
      )}
    </>
  );
}
