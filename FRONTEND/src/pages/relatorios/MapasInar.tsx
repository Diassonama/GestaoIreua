import { Fragment, useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from "@mui/material";
import { AssessmentOutlined, PictureAsPdfOutlined, RefreshOutlined } from "@mui/icons-material";
import { api, getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";

type ReportRow = Record<string, string | number | boolean | null | undefined>;

interface ReportColumn {
  key: string;
  label: string;
  align?: "left" | "right";
  width?: number | string;
  nowrap?: boolean;
}

interface ReportConfig {
  key: string;
  title: string;
  description: string;
  endpoint: string;
  pdfEndpoint: string;
  columns: ReportColumn[];
}

const mapasInar: ReportConfig[] = [
  {
    key: "ministros",
    title: "Relação nominal de pastores e ministros de culto",
    description: "Identificação nominal dos ministros por género, função, formação e estrutura.",
    endpoint: "/Relatorios/ministros-culto",
    pdfEndpoint: "/Relatorios/inar-ministros/pdf",
    columns: [
      { key: "nome", label: "Nome" },
      { key: "genero", label: "Género" },
      { key: "funcao", label: "Função" },
      { key: "tipoPessoa", label: "Tipo" },
      { key: "formacaoAcademica", label: "Formação académica" },
      { key: "formacaoReligiosa", label: "Formação religiosa" },
      { key: "comunidade", label: "Comunidade" },
      { key: "estrutura", label: "Estrutura" },
    ],
  },
  {
    key: "ministerios-comunidades",
    title: "Mapa de descrição geral dos ministérios, comunidades e congregações",
    description: "Descrição das comunidades e estruturas internas com credencial, responsável e estado.",
    endpoint: "/Relatorios/estruturas-internas",
    pdfEndpoint: "/Relatorios/inar-ministerios-comunidades/pdf",
    columns: [
      { key: "ordem", label: "Nº", align: "right" },
      { key: "tipo", label: "Tipo" },
      { key: "credencial", label: "Credencial" },
      { key: "nome", label: "Nome", width: 300 },
      { key: "comunidade", label: "Comunidade" },
      { key: "responsavelResumo", label: "Responsável" },
      { key: "estado", label: "Estado" },
    ],
  },
  {
    key: "lugares-culto",
    title: "Mapa de descrição dos lugares de culto",
    description: "Templos, paróquias e locais de culto agrupados por província e município.",
    endpoint: "/Relatorios/lugares-culto",
    pdfEndpoint: "/Relatorios/inar-lugares-culto/pdf",
    columns: [
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "localizacao", label: "Localização" },
    ],
  },
  {
    key: "dados-provincia",
    title: "Mapa de dados por província",
    description: "Consolidado estatístico por província e município com membros, servos e estruturas.",
    endpoint: "/Relatorios/estatisticos",
    pdfEndpoint: "/Relatorios/inar-dados-provincia/pdf",
    columns: [
      { key: "ordem", label: "Nº", align: "right" },
      { key: "nivel", label: "Nível" },
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "comunidadesAtivas", label: "Comunidades", align: "right" },
      { key: "estruturasAtivas", label: "Estruturas", align: "right" },
      { key: "pessoas", label: "Servos", align: "right" },
      { key: "fieisEstimados", label: "Membros estimados", align: "right" },
      { key: "masculino", label: "Masculino", align: "right" },
      { key: "feminino", label: "Feminino", align: "right" },
      { key: "faixa18A35", label: "18-35", align: "right" },
      { key: "faixa36A59", label: "36-59", align: "right" },
      { key: "faixa60Mais", label: "60+", align: "right" },
    ],
  },
];

const formatValue = (value: ReportRow[string]) => {
  if (value === null || value === undefined || value === "") return "—";
  if (typeof value === "boolean") return value ? "Sim" : "Não";
  return String(value);
};

const renderCellValue = (row: ReportRow, column: ReportColumn) => {
  if (column.key === "responsavelResumo") {
    return <Box sx={{ whiteSpace: "pre-line", lineHeight: 1.45 }}>{formatValue(row[column.key])}</Box>;
  }

  return formatValue(row[column.key]);
};

export function MapasInar() {
  const [selectedKey, setSelectedKey] = useState(mapasInar[0].key);
  const [rows, setRows] = useState<ReportRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const selectedReport = useMemo(
    () => mapasInar.find((report) => report.key === selectedKey) ?? mapasInar[0],
    [selectedKey],
  );

  const load = async () => {
    setLoading(true);
    setError("");
    try {
      const response = await api.get<ReportRow[]>(selectedReport.endpoint);
      setRows(response.data);
    } catch (requestError) {
      setError(getApiError(requestError));
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const downloadPdf = async () => {
    setError("");
    try {
      const response = await api.get<Blob>(selectedReport.pdfEndpoint, { responseType: "blob" });
      const disposition = response.headers["content-disposition"] as string | undefined;
      const encodedName = disposition?.match(/filename\*=UTF-8''([^;]+)/i)?.[1];
      const simpleName = disposition?.match(/filename="?([^";]+)"?/i)?.[1];
      const fileName = encodedName ? decodeURIComponent(encodedName) : simpleName || `${selectedReport.key}.pdf`;
      const url = URL.createObjectURL(response.data);
      const link = document.createElement("a");
      link.href = url;
      link.download = fileName;
      link.click();
      URL.revokeObjectURL(url);
    } catch (requestError) {
      setError(getApiError(requestError));
    }
  };

  useEffect(() => {
    void load();
  }, [selectedReport.endpoint]);

  return (
    <>
      <PageHeader
        title="Mapas INAR"
        description="Mapas institucionais para submissão ao INAR com base nos dados já cadastrados no sistema."
      />

      {error && <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError("")}>{error}</Alert>}

      <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", md: "repeat(2, 1fr)", xl: "repeat(4, 1fr)" }, gap: 1.5, mb: 2 }}>
        {mapasInar.map((report) => {
          const selected = report.key === selectedKey;
          return (
            <Paper
              key={report.key}
              variant="outlined"
              onClick={() => setSelectedKey(report.key)}
              sx={{
                p: 1.75,
                cursor: "pointer",
                borderColor: selected ? "primary.main" : "divider",
                bgcolor: selected ? "rgba(23, 107, 91, 0.08)" : "background.paper",
              }}
            >
              <Typography fontWeight={800}>{report.title}</Typography>
              <Typography variant="caption" color="text.secondary">{report.description}</Typography>
            </Paper>
          );
        })}
      </Box>

      <Paper variant="outlined" sx={{ p: 2.5, mb: 2 }}>
        <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "flex-start", gap: 2, flexWrap: "wrap" }}>
          <Box sx={{ flex: "1 1 360px" }}>
            <Typography variant="h3">{selectedReport.title}</Typography>
            <Typography variant="body2" color="text.secondary">{selectedReport.description}</Typography>
          </Box>
          <Button variant="contained" startIcon={loading ? <AssessmentOutlined /> : <RefreshOutlined />} onClick={load} disabled={loading}>
            {loading ? "A consultar..." : "Atualizar"}
          </Button>
          <Button variant="outlined" startIcon={<PictureAsPdfOutlined />} onClick={downloadPdf}>
            Baixar PDF
          </Button>
        </Box>
      </Paper>

      {loading ? (
        <Loading label="A carregar mapa..." />
      ) : (
        <Paper variant="outlined" sx={{ overflow: "hidden" }}>
          <TableContainer>
            <Table size="small" sx={{ minWidth: 980 }}>
              <TableHead>
                <TableRow>
                  {selectedReport.columns.map((column) => (
                    <TableCell
                      key={column.key}
                      align={column.align}
                      sx={{ width: column.width, whiteSpace: column.nowrap ? "nowrap" : undefined }}
                    >
                      {column.label}
                    </TableCell>
                  ))}
                </TableRow>
              </TableHead>
              <TableBody>
                {rows.map((row, index) => {
                  const provincia = formatValue(row.provincia);
                  const municipio = formatValue(row.municipio);
                  const previous = rows[index - 1];
                  const mudouProvincia = selectedReport.key === "lugares-culto" && (!previous || previous.provincia !== row.provincia);
                  const mudouMunicipio = selectedReport.key === "lugares-culto" && (!previous || previous.provincia !== row.provincia || previous.municipio !== row.municipio);

                  return (
                    <Fragment key={`linha-${index}`}>
                      {mudouProvincia && (
                        <TableRow>
                          <TableCell colSpan={selectedReport.columns.length} sx={{ bgcolor: "rgba(23, 107, 91, 0.1)", fontWeight: 900 }}>
                            {provincia}
                          </TableCell>
                        </TableRow>
                      )}
                      {mudouMunicipio && (
                        <TableRow>
                          <TableCell colSpan={selectedReport.columns.length} sx={{ pl: 4, bgcolor: "rgba(0, 0, 0, 0.03)", fontWeight: 800 }}>
                            {municipio}
                          </TableCell>
                        </TableRow>
                      )}
                      <TableRow hover>
                        {selectedReport.columns.map((column) => (
                          <TableCell
                            key={column.key}
                            align={column.align}
                            sx={{ width: column.width, whiteSpace: column.nowrap ? "nowrap" : undefined }}
                          >
                            {renderCellValue(row, column)}
                          </TableCell>
                        ))}
                      </TableRow>
                    </Fragment>
                  );
                })}
                {!rows.length && (
                  <TableRow>
                    <TableCell colSpan={selectedReport.columns.length}>
                      <Box sx={{ py: 6, textAlign: "center" }}>
                        <Typography fontWeight={700}>Nenhum registo encontrado</Typography>
                        <Typography variant="body2" color="text.secondary">Ainda não há dados para este mapa.</Typography>
                      </Box>
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </TableContainer>
        </Paper>
      )}
    </>
  );
}
