import { useEffect, useMemo, useState } from "react";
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
}

interface ReportConfig {
  key: string;
  title: string;
  description: string;
  endpoint: string;
  pdfEndpoint: string;
  columns: ReportColumn[];
}

const reports: ReportConfig[] = [
  {
    key: "estruturas",
    title: "Estruturas internas",
    description: "Identificação e descrição de Ministérios, Comunidades, Centros, Templos e equivalentes.",
    endpoint: "/Relatorios/estruturas-internas",
    pdfEndpoint: "/Relatorios/estruturas-internas/pdf",
    columns: [
      { key: "tipo", label: "Tipo" },
      { key: "codigo", label: "Código" },
      { key: "nome", label: "Nome" },
      { key: "comunidade", label: "Comunidade" },
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "bairro", label: "Bairro" },
      { key: "responsavel", label: "Responsável" },
      { key: "estado", label: "Estado" },
      { key: "descricao", label: "Descrição" },
    ],
  },
  {
    key: "lugares",
    title: "Lugares de culto",
    description: "Número e localização por província, município e estrutura interna.",
    endpoint: "/Relatorios/lugares-culto",
    pdfEndpoint: "/Relatorios/lugares-culto/pdf",
    columns: [
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "estruturaInterna", label: "Estrutura interna" },
      { key: "numeroLugaresCulto", label: "N.º lugares", align: "right" },
      { key: "localizacoes", label: "Localizações" },
    ],
  },
  {
    key: "ministros",
    title: "Ministros de culto",
    description: "Identificação por género, função, formação académica e formação religiosa.",
    endpoint: "/Relatorios/ministros-culto",
    pdfEndpoint: "/Relatorios/ministros-culto/pdf",
    columns: [
      { key: "nome", label: "Nome" },
      { key: "genero", label: "Género" },
      { key: "funcao", label: "Função" },
      { key: "tipoPessoa", label: "Tipo" },
      { key: "formacaoAcademica", label: "Formação académica" },
      { key: "formacaoReligiosa", label: "Formação religiosa" },
      { key: "comunidade", label: "Comunidade" },
      { key: "estruturaInterna", label: "Estrutura interna" },
      { key: "estrutura", label: "Estrutura" },
    ],
  },
  {
    key: "fieis",
    title: "Fiéis",
    description: "Número estimado por género, faixa etária, província, município e estrutura interna.",
    endpoint: "/Relatorios/fieis",
    pdfEndpoint: "/Relatorios/fieis/pdf",
    columns: [
      { key: "genero", label: "Género" },
      { key: "faixaEtaria", label: "Faixa etária" },
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "estruturaInterna", label: "Estrutura interna" },
      { key: "estruturaNome", label: "Estrutura" },
      { key: "numeroEstimadoFieis", label: "N.º estimado", align: "right" },
    ],
  },
  {
    key: "responsaveis",
    title: "Responsáveis",
    description: "Indicação dos responsáveis provinciais, municipais e locais disponíveis no cadastro.",
    endpoint: "/Relatorios/responsaveis",
    pdfEndpoint: "/Relatorios/responsaveis/pdf",
    columns: [
      { key: "ambito", label: "Âmbito" },
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "estruturaInterna", label: "Estrutura interna" },
      { key: "estruturaNome", label: "Estrutura" },
      { key: "responsavel", label: "Responsável" },
    ],
  },
  {
    key: "estatisticos",
    title: "Estatísticos",
    description: "Indicadores consolidados de comunidades, estruturas, pessoas, fiéis e lugares de culto.",
    endpoint: "/Relatorios/estatisticos",
    pdfEndpoint: "/Relatorios/estatisticos/pdf",
    columns: [
      { key: "grupo", label: "Grupo" },
      { key: "indicador", label: "Indicador" },
      { key: "quantidade", label: "Quantidade", align: "right" },
      { key: "percentual", label: "Percentual", align: "right" },
    ],
  },
  {
    key: "financeiro-caixa",
    title: "Caixa diário",
    description: "Resumo do caixa do dia, por tipo de transação, forma de pagamento e dívida vencida.",
    endpoint: "/Relatorios/financeiro-caixa",
    pdfEndpoint: "/Relatorios/financeiro-caixa/pdf",
    columns: [
      { key: "grupo", label: "Grupo" },
      { key: "indicador", label: "Indicador" },
      { key: "quantidade", label: "Quantidade", align: "right" },
      { key: "valor", label: "Valor", align: "right" },
    ],
  },
  {
    key: "financeiro-movimentos",
    title: "Movimentos do caixa",
    description: "Entradas financeiras do mês atual por comunidade, tipo, forma de pagamento e operador.",
    endpoint: "/Relatorios/financeiro-movimentos",
    pdfEndpoint: "/Relatorios/financeiro-movimentos/pdf",
    columns: [
      { key: "dataRegisto", label: "Data" },
      { key: "comunidade", label: "Comunidade" },
      { key: "tipoTransacao", label: "Tipo" },
      { key: "formaPagamento", label: "Forma" },
      { key: "operador", label: "Operador" },
      { key: "valor", label: "Valor", align: "right" },
      { key: "descricao", label: "Descrição" },
    ],
  },
  {
    key: "financeiro-dividas",
    title: "Dívidas de cotas",
    description: "Cotas vencidas com saldo em aberto no ano atual.",
    endpoint: "/Relatorios/financeiro-dividas",
    pdfEndpoint: "/Relatorios/financeiro-dividas/pdf",
    columns: [
      { key: "comunidade", label: "Comunidade" },
      { key: "mes", label: "Mês", align: "right" },
      { key: "ano", label: "Ano", align: "right" },
      { key: "dataVencimento", label: "Vencimento" },
      { key: "valorObrigatorio", label: "Obrigatório", align: "right" },
      { key: "valorPago", label: "Pago", align: "right" },
      { key: "saldoEmDivida", label: "Dívida", align: "right" },
      { key: "statusPagamento", label: "Estado" },
      { key: "numeroFatura", label: "Fatura" },
      { key: "numeroRecibo", label: "Recibo" },
    ],
  },
  {
    key: "financeiro-balancete",
    title: "Balancete financeiro",
    description: "Cotas pagas, dívidas, taxas documentais e total arrecadado por comunidade no ano atual.",
    endpoint: "/Relatorios/financeiro-balancete",
    pdfEndpoint: "/Relatorios/financeiro-balancete/pdf",
    columns: [
      { key: "comunidade", label: "Comunidade" },
      { key: "totalPagoCotas", label: "Cotas pagas", align: "right" },
      { key: "totalDividaCotas", label: "Dívida cotas", align: "right" },
      { key: "totalPagoTaxasDocumentos", label: "Taxas documentais", align: "right" },
      { key: "totalArrecadadoGeral", label: "Total arrecadado", align: "right" },
    ],
  },
];

const formatValue = (value: ReportRow[string]) => {
  if (value === null || value === undefined || value === "") return "—";
  if (typeof value === "boolean") return value ? "Sim" : "Não";
  return String(value);
};

export function Relatorios() {
  const [selectedKey, setSelectedKey] = useState(reports[0].key);
  const [rows, setRows] = useState<ReportRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const selectedReport = useMemo(
    () => reports.find((report) => report.key === selectedKey) ?? reports[0],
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
        title="Relatórios"
        description="Relatórios institucionais exigidos para identificação, culto, ministros, fiéis e responsáveis."
      />

      {error && <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError("")}>{error}</Alert>}

      <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "repeat(2, 1fr)", lg: "repeat(3, 1fr)", xl: "repeat(4, 1fr)" }, gap: 1.5, mb: 2 }}>
        {reports.map((report) => {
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
          <Box>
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
        <Loading label="A carregar relatório..." />
      ) : (
        <Paper variant="outlined" sx={{ overflow: "hidden" }}>
          <TableContainer>
            <Table size="small" sx={{ minWidth: 980 }}>
              <TableHead>
                <TableRow>
                  {selectedReport.columns.map((column) => (
                    <TableCell key={column.key} align={column.align}>{column.label}</TableCell>
                  ))}
                </TableRow>
              </TableHead>
              <TableBody>
                {rows.map((row, index) => (
                  <TableRow key={index} hover>
                    {selectedReport.columns.map((column) => (
                      <TableCell key={column.key} align={column.align}>
                        {formatValue(row[column.key])}
                      </TableCell>
                    ))}
                  </TableRow>
                ))}
                {!rows.length && (
                  <TableRow>
                    <TableCell colSpan={selectedReport.columns.length}>
                      <Box sx={{ py: 6, textAlign: "center" }}>
                        <Typography fontWeight={700}>Nenhum registo encontrado</Typography>
                        <Typography variant="body2" color="text.secondary">Ainda não há dados para este relatório.</Typography>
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
