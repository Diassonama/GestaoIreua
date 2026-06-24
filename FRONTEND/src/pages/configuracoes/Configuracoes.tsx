import { useCallback, useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Chip,
  Divider,
  MenuItem,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from "@mui/material";
import { RestartAltOutlined, SaveOutlined } from "@mui/icons-material";
import { api, getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";

interface ConfiguracaoSistema {
  id: number;
  anoExercicio: number;
  registosPorPagina: number;
  tipoReciboPadrao: string;
  valorCotaMensalPadrao: number;
  diaVencimentoCota: number;
  dataUltimaModificacao: string;
}

interface SerieDocumento {
  id: number;
  templateId: number;
  templateNome: string;
  siglaDoc: string;
  serie: string;
  ano: number;
  numerador: number;
  dataUltimoDoc?: string | null;
  ativa: boolean;
}

interface SerieFinanceira {
  id: number;
  tipoDocumento: string;
  ano: number;
  ultimoNumero: number;
}

interface SeriesResumo {
  documentos: SerieDocumento[];
  financeiras: SerieFinanceira[];
}

const tiposRecibo = ["RECIBO", "FATURA-RECIBO", "COMPROVATIVO"];
const escopos = [
  { value: "TODAS", label: "Documentos e financeiro" },
  { value: "DOCUMENTOS", label: "Apenas documentos" },
  { value: "FINANCEIRAS", label: "Apenas financeiro" },
] as const;

type Escopo = (typeof escopos)[number]["value"];

const formatoData = (value?: string | null) => {
  if (!value) return "-";
  return new Date(value).toLocaleDateString("pt-AO");
};

export function Configuracoes() {
  const [form, setForm] = useState<ConfiguracaoSistema | null>(null);
  const [series, setSeries] = useState<SeriesResumo>({ documentos: [], financeiras: [] });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [resetting, setResetting] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  const [escopo, setEscopo] = useState<Escopo>("TODAS");
  const [templateId, setTemplateId] = useState<number | "">("");
  const [tipoDocumento, setTipoDocumento] = useState("");
  const [novoNumero, setNovoNumero] = useState(0);

  const carregarSeries = useCallback(async (ano: number) => {
    const response = await api.get<SeriesResumo>("/ConfiguracaoSistema/series", { params: { ano } });
    setSeries(response.data);
  }, []);

  useEffect(() => {
    let ativo = true;

    api.get<ConfiguracaoSistema>("/ConfiguracaoSistema/atual")
      .then(async (response) => {
        if (!ativo) return;
        setForm(response.data);
        await carregarSeries(response.data.anoExercicio);
      })
      .catch((requestError) => {
        if (ativo) setError(getApiError(requestError));
      })
      .finally(() => {
        if (ativo) setLoading(false);
      });

    return () => {
      ativo = false;
    };
  }, [carregarSeries]);

  const tiposFinanceiros = useMemo(
    () => Array.from(new Set(series.financeiras.map((serie) => serie.tipoDocumento))).sort((a, b) => a.localeCompare(b, "pt")),
    [series.financeiras],
  );

  if (loading || !form) return <Loading label="A carregar configurações..." />;

  const atualizarCampo = (field: keyof ConfiguracaoSistema, value: string | number) => {
    setForm((current) => current ? { ...current, [field]: value } : current);
  };

  const guardar = async () => {
    setSaving(true);
    setError("");
    setSuccess("");

    try {
      const payload = {
        anoExercicio: Number(form.anoExercicio),
        registosPorPagina: Number(form.registosPorPagina),
        tipoReciboPadrao: form.tipoReciboPadrao,
        valorCotaMensalPadrao: Number(form.valorCotaMensalPadrao),
        diaVencimentoCota: Number(form.diaVencimentoCota),
      };

      const response = await api.put<ConfiguracaoSistema>("/ConfiguracaoSistema/atual", payload);
      setForm(response.data);
      await carregarSeries(response.data.anoExercicio);
      setSuccess("Configurações guardadas com sucesso.");
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setSaving(false);
    }
  };

  const reiniciarSeries = async () => {
    const ano = Number(form.anoExercicio);
    const alvo = escopos.find((item) => item.value === escopo)?.label.toLowerCase() ?? "series";
    const confirmado = window.confirm(`Confirmar reinicio das series de ${alvo} do ano ${ano}? Os proximos numeros voltarao a partir de ${novoNumero}.`);

    if (!confirmado) return;

    setResetting(true);
    setError("");
    setSuccess("");

    try {
      const response = await api.post<{ seriesDocumentosReiniciadas: number; seriesFinanceirasReiniciadas: number }>(
        "/ConfiguracaoSistema/reiniciar-series",
        {
          ano,
          reiniciarDocumentos: escopo === "TODAS" || escopo === "DOCUMENTOS",
          reiniciarFinanceiras: escopo === "TODAS" || escopo === "FINANCEIRAS",
          templateId: templateId === "" ? null : Number(templateId),
          tipoDocumento: tipoDocumento || null,
          novoNumero: Number(novoNumero),
        },
      );

      await carregarSeries(ano);
      setSuccess(`Series reiniciadas: ${response.data.seriesDocumentosReiniciadas} de documentos e ${response.data.seriesFinanceirasReiniciadas} financeiras.`);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setResetting(false);
    }
  };

  return (
    <>
      <PageHeader title="Configurações" description="Parâmetros administrativos, cotas e reinício de séries." />

      {error && <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError("")}>{error}</Alert>}
      {success && <Alert severity="success" sx={{ mb: 2 }} onClose={() => setSuccess("")}>{success}</Alert>}

      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, mb: 3 }}>
        <Box sx={{ display: "grid", gap: 3 }}>
          <Box>
            <Typography variant="h3">Configuração central</Typography>
            <Typography color="text.secondary" sx={{ mt: 0.5 }}>
              Defina o ano de exercício, paginação e valores usados na emissão de cotas.
            </Typography>
          </Box>

          <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", md: "repeat(3, 1fr)" }, gap: 2 }}>
            <TextField
              label="Ano de exercício"
              type="number"
              value={form.anoExercicio}
              onChange={(event) => atualizarCampo("anoExercicio", Number(event.target.value))}
              required
            />
            <TextField
              label="Registos por página"
              type="number"
              value={form.registosPorPagina}
              onChange={(event) => atualizarCampo("registosPorPagina", Number(event.target.value))}
              required
            />
            <TextField
              select
              label="Tipo de recibo padrão"
              value={form.tipoReciboPadrao}
              onChange={(event) => atualizarCampo("tipoReciboPadrao", event.target.value)}
              required
            >
              {tiposRecibo.map((tipo) => (
                <MenuItem key={tipo} value={tipo}>{tipo}</MenuItem>
              ))}
            </TextField>
            <TextField
              label="Valor da cota mensal"
              type="number"
              value={form.valorCotaMensalPadrao}
              onChange={(event) => atualizarCampo("valorCotaMensalPadrao", Number(event.target.value))}
              required
            />
            <TextField
              label="Dia de vencimento da cota"
              type="number"
              value={form.diaVencimentoCota}
              onChange={(event) => atualizarCampo("diaVencimentoCota", Number(event.target.value))}
              required
            />
            <TextField
              label="Última modificação"
              value={formatoData(form.dataUltimaModificacao)}
              InputProps={{ readOnly: true }}
            />
          </Box>

          <Box sx={{ display: "flex", justifyContent: "flex-end" }}>
            <Button variant="contained" startIcon={<SaveOutlined />} onClick={guardar} disabled={saving}>
              {saving ? "A guardar..." : "Guardar configuração"}
            </Button>
          </Box>
        </Box>
      </Paper>

      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 } }}>
        <Box sx={{ display: "grid", gap: 3 }}>
          <Box>
            <Typography variant="h3">Reinício das séries</Typography>
            <Typography color="text.secondary" sx={{ mt: 0.5 }}>
              Reinicie numeradores de documentos e movimentos financeiros do ano selecionado.
            </Typography>
          </Box>

          <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", md: "repeat(5, 1fr)" }, gap: 2 }}>
            <TextField
              select
              label="Séries"
              value={escopo}
              onChange={(event) => setEscopo(event.target.value as Escopo)}
            >
              {escopos.map((item) => (
                <MenuItem key={item.value} value={item.value}>{item.label}</MenuItem>
              ))}
            </TextField>
            <TextField
              select
              label="Template de documento"
              value={templateId}
              onChange={(event) => setTemplateId(event.target.value === "" ? "" : Number(event.target.value))}
              disabled={escopo === "FINANCEIRAS"}
            >
              <MenuItem value="">Todos</MenuItem>
              {series.documentos.map((serie) => (
                <MenuItem key={serie.id} value={serie.templateId}>{serie.templateNome}</MenuItem>
              ))}
            </TextField>
            <TextField
              select
              label="Tipo financeiro"
              value={tipoDocumento}
              onChange={(event) => setTipoDocumento(event.target.value)}
              disabled={escopo === "DOCUMENTOS"}
            >
              <MenuItem value="">Todos</MenuItem>
              {tiposFinanceiros.map((tipo) => (
                <MenuItem key={tipo} value={tipo}>{tipo}</MenuItem>
              ))}
            </TextField>
            <TextField
              label="Novo número"
              type="number"
              value={novoNumero}
              onChange={(event) => setNovoNumero(Number(event.target.value))}
            />
            <Button
              variant="outlined"
              color="error"
              startIcon={<RestartAltOutlined />}
              onClick={reiniciarSeries}
              disabled={resetting}
              sx={{ minHeight: 56 }}
            >
              {resetting ? "A reiniciar..." : "Reiniciar"}
            </Button>
          </Box>

          <Divider />

          <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", lg: "1fr 1fr" }, gap: 3 }}>
            <Box>
              <Typography variant="h4" sx={{ mb: 1.5 }}>Séries de documentos</Typography>
              <TableContainer>
                <Table size="small">
                  <TableHead>
                    <TableRow>
                      <TableCell>Documento</TableCell>
                      <TableCell>Série</TableCell>
                      <TableCell align="right">Número atual</TableCell>
                      <TableCell>Estado</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {series.documentos.map((serie) => (
                      <TableRow hover key={serie.id}>
                        <TableCell>
                          <Typography fontWeight={700}>{serie.templateNome}</Typography>
                          <Typography variant="caption" color="text.secondary">{serie.siglaDoc} · {formatoData(serie.dataUltimoDoc)}</Typography>
                        </TableCell>
                        <TableCell>{serie.serie}/{serie.ano}</TableCell>
                        <TableCell align="right">{serie.numerador}</TableCell>
                        <TableCell>
                          <Chip size="small" label={serie.ativa ? "Ativa" : "Inativa"} color={serie.ativa ? "success" : "default"} variant="outlined" />
                        </TableCell>
                      </TableRow>
                    ))}
                    {!series.documentos.length && (
                      <TableRow>
                        <TableCell colSpan={4} align="center" sx={{ py: 4 }}>Nenhuma série de documento encontrada.</TableCell>
                      </TableRow>
                    )}
                  </TableBody>
                </Table>
              </TableContainer>
            </Box>

            <Box>
              <Typography variant="h4" sx={{ mb: 1.5 }}>Séries financeiras</Typography>
              <TableContainer>
                <Table size="small">
                  <TableHead>
                    <TableRow>
                      <TableCell>Tipo</TableCell>
                      <TableCell>Ano</TableCell>
                      <TableCell align="right">Último número</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {series.financeiras.map((serie) => (
                      <TableRow hover key={serie.id}>
                        <TableCell>{serie.tipoDocumento}</TableCell>
                        <TableCell>{serie.ano}</TableCell>
                        <TableCell align="right">{serie.ultimoNumero}</TableCell>
                      </TableRow>
                    ))}
                    {!series.financeiras.length && (
                      <TableRow>
                        <TableCell colSpan={3} align="center" sx={{ py: 4 }}>Nenhuma série financeira encontrada.</TableCell>
                      </TableRow>
                    )}
                  </TableBody>
                </Table>
              </TableContainer>
            </Box>
          </Box>
        </Box>
      </Paper>
    </>
  );
}
