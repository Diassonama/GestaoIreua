import { useEffect, useState } from "react";
import { Alert, Box, Button, Chip, CircularProgress, Paper, Typography } from "@mui/material";
import { DownloadOutlined, VerifiedOutlined } from "@mui/icons-material";
import { useParams } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import logo from "../../assets/ireua_logo.png";

interface Credencial {
  id: number;
  igrejaNome: string;
  lema?: string;
  tipo: string;
  codigo: string;
  codigoCredencial: string;
  nome: string;
  liderResponsavel?: string;
  endereco?: string;
  provincia?: string;
  municipio?: string;
  estado: "ATIVA" | "INATIVA" | "ANULADA";
  dataEmissao: string;
  dataValidade: string;
  codigoVerificacao: string;
  website?: string;
  telefone?: string;
  observacao?: string;
}

export function ValidarCredencial() {
  const { codigo = "" } = useParams();
  const [credencial, setCredencial] = useState<Credencial | null>(null);
  const [loading, setLoading] = useState(true);
  const [downloading, setDownloading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    api.get<Credencial>(`/DocumentosEmitido/validar-credencial/${codigo}`)
      .then((response) => setCredencial(response.data))
      .catch((requestError) => setError(getApiError(requestError)))
      .finally(() => setLoading(false));
  }, [codigo]);

  const baixar = async () => {
    setDownloading(true);
    setError("");
    try {
      const response = await api.get<Blob>(`/DocumentosEmitido/validar-credencial/${codigo}/pdf`, { responseType: "blob" });
      const url = URL.createObjectURL(response.data);
      const link = document.createElement("a");
      link.href = url;
      link.download = `${credencial?.codigoCredencial ?? "credencial"}.pdf`;
      link.click();
      URL.revokeObjectURL(url);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setDownloading(false);
    }
  };

  if (loading) {
    return <Box sx={{ minHeight: "100vh", display: "grid", placeItems: "center" }}><CircularProgress /></Box>;
  }

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "#071d3b", p: { xs: 2, md: 5 }, display: "grid", placeItems: "center" }}>
      <Paper variant="outlined" sx={{ width: "100%", maxWidth: 920, overflow: "hidden", borderColor: "#c89b3c" }}>
        <Box sx={{ bgcolor: "#071d3b", color: "white", px: 3, py: 2, display: "flex", alignItems: "center", gap: 2 }}>
          <Box component="img" src={logo} alt="I.R.E.U.A" sx={{ width: 58, height: 64, objectFit: "contain", bgcolor: "white" }} />
          <Box>
            <Typography variant="h2" color="inherit">{credencial?.igrejaNome ?? "Validação de credencial"}</Typography>
            {credencial?.lema && <Typography sx={{ color: "#d6a944" }}>{credencial.lema}</Typography>}
          </Box>
        </Box>

        <Box sx={{ p: { xs: 2.5, md: 4 } }}>
          {error && <Alert severity="error">{error}</Alert>}
          {credencial && (
            <>
              <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", gap: 2, flexWrap: "wrap", mb: 3 }}>
                <Box>
                  <Typography variant="h1">Credencial verificada</Typography>
                  <Typography color="text.secondary">{credencial.codigoCredencial}</Typography>
                </Box>
                <Chip icon={<VerifiedOutlined />} label={credencial.estado} color={credencial.estado === "ATIVA" ? "success" : "warning"} />
              </Box>

              <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" }, gap: 2.5 }}>
                {[
                  ["Tipo", credencial.tipo],
                  ["Código", credencial.codigo],
                  ["Nome", credencial.nome],
                  ["Líder responsável", credencial.liderResponsavel],
                  ["Endereço", credencial.endereco],
                  ["Província / Município", [credencial.provincia, credencial.municipio].filter(Boolean).join(" / ")],
                  ["Data de emissão", new Date(`${credencial.dataEmissao}T00:00:00`).toLocaleDateString("pt-AO")],
                  ["Data de validade", new Date(`${credencial.dataValidade}T00:00:00`).toLocaleDateString("pt-AO")],
                  ["Código de verificação", credencial.codigoVerificacao],
                ].map(([titulo, valor]) => (
                  <Box key={titulo}>
                    <Typography variant="caption" color="text.secondary">{titulo}</Typography>
                    <Typography fontWeight={650}>{valor || "—"}</Typography>
                  </Box>
                ))}
              </Box>

              <Box sx={{ display: "flex", justifyContent: "flex-end", mt: 4 }}>
                <Button variant="contained" startIcon={<DownloadOutlined />} onClick={baixar} disabled={downloading}>
                  {downloading ? "A preparar..." : "Baixar credencial"}
                </Button>
              </Box>
            </>
          )}
        </Box>
      </Paper>
    </Box>
  );
}
