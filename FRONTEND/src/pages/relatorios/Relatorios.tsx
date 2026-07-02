import { Fragment, useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Button,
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

interface ComunidadeOpcao {
  id: number;
  label: string;
}

const reports: ReportConfig[] = [
  {
    key: "comunidades",
    title: "Todas as comunidades",
    description: "Lista geral de comunidades com localização, liderança e total de estruturas.",
    endpoint: "/Relatorios/comunidades",
    pdfEndpoint: "/Relatorios/comunidades/pdf",
    columns: [
      { key: "ordem", label: "Nº Ordem", align: "right" },
      { key: "comunidade", label: "Comunidade" },
      { key: "liderResumo", label: "Líder" },
      { key: "totalEstruturas", label: "N.º estruturas", align: "right" },
      { key: "estado", label: "Estado" },
    ],
  },
  {
    key: "comunidades-estruturas",
    title: "Comunidades com estruturas",
    description: "Relação entre cada comunidade e as suas estruturas internas.",
    endpoint: "/Relatorios/comunidades-estruturas",
    pdfEndpoint: "/Relatorios/comunidades-estruturas/pdf",
    columns: [
      { key: "ordem", label: "Nº Ordem", align: "right" },
      { key: "tipoEstrutura", label: "Tipo estrutura" },
      { key: "estrutura", label: "Estrutura", width: 360, nowrap: true },
      { key: "liderResumo", label: "Líder" },
    ],
  },
  {
    key: "estruturas",
    title: "Estruturas internas",
    description: "Identificação e descrição de Ministérios, Comunidades, Centros, Templos e equivalentes.",
    endpoint: "/Relatorios/estruturas-internas",
    pdfEndpoint: "/Relatorios/estruturas-internas/pdf",
    columns: [
      { key: "ordem", label: "Nº Ordem", align: "right" },
      { key: "tipo", label: "Tipo" },
      { key: "credencial", label: "Credencial" },
      { key: "nome", label: "Nome" },
      { key: "comunidade", label: "Comunidade" },
      { key: "responsavelResumo", label: "Responsável" },
      { key: "estado", label: "Estado" },
    ],
  },
  {
    key: "lugares",
    title: "Lugares de culto",
    description: "Número de lugares por província e município, com localizações por linha.",
    endpoint: "/Relatorios/lugares-culto",
    pdfEndpoint: "/Relatorios/lugares-culto/pdf",
    columns: [
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "localizacao", label: "Localizações" },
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
    description: "Responsáveis das estruturas agrupados por província, município e comunidade.",
    endpoint: "/Relatorios/responsaveis",
    pdfEndpoint: "/Relatorios/responsaveis/pdf",
    columns: [
      { key: "responsavelResumo", label: "Responsável" },
      { key: "estrutura", label: "Nome estrutura" },
    ],
  },
  {
    key: "estatisticos",
    title: "Estatísticos consolidados",
    description: "Consolidado único por geral, província e província/município com pessoas, fiéis, estruturas, género e faixa etária.",
    endpoint: "/Relatorios/estatisticos",
    pdfEndpoint: "/Relatorios/estatisticos/pdf",
    columns: [
      { key: "ordem", label: "Nº", align: "right" },
      { key: "nivel", label: "Nível" },
      { key: "provincia", label: "Província" },
      { key: "municipio", label: "Município" },
      { key: "comunidadesAtivas", label: "Comunidades", align: "right" },
      { key: "estruturasAtivas", label: "Estruturas", align: "right" },
      { key: "pessoas", label: "Pessoas", align: "right" },
      { key: "fieisEstimados", label: "Fiéis", align: "right" },
      { key: "masculino", label: "Masculino", align: "right" },
      { key: "feminino", label: "Feminino", align: "right" },
      { key: "outrosGeneros", label: "Outros", align: "right" },
      { key: "faixa0A17", label: "0-17", align: "right" },
      { key: "faixa18A35", label: "18-35", align: "right" },
      { key: "faixa36A59", label: "36-59", align: "right" },
      { key: "faixa60Mais", label: "60+", align: "right" },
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

const isMultilineColumn = (key: string) =>
  key === "liderResumo" || key === "responsavelResumo" || key === "localizacoes";

const renderCellValue = (row: ReportRow, column: ReportColumn, selectedKey: string) => {
  if (selectedKey === "responsaveis" && column.key === "responsavelResumo") {
    return (
      <Box sx={{ whiteSpace: "pre-line", lineHeight: 1.45 }}>
        <Box component="span" sx={{ display: "block", fontWeight: 800 }}>
          {formatValue(row.responsavelNome)}
        </Box>
        <Box component="span" sx={{ display: "block" }}>{formatValue(row.responsavelContacto)}</Box>
        <Box component="span" sx={{ display: "block" }}>{formatValue(row.responsavelEndereco)}</Box>
      </Box>
    );
  }

  if (isMultilineColumn(column.key)) {
    return <Box sx={{ whiteSpace: "pre-line" }}>{formatValue(row[column.key])}</Box>;
  }

  return formatValue(row[column.key]);
};

export function Relatorios() {
  const [selectedKey, setSelectedKey] = useState(reports[0].key);
  const [rows, setRows] = useState<ReportRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [comunidades, setComunidades] = useState<ComunidadeOpcao[]>([]);
  const [comunidadeFiltroId, setComunidadeFiltroId] = useState<number | "">("");

  const selectedReport = useMemo(
    () => reports.find((report) => report.key === selectedKey) ?? reports[0],
    [selectedKey],
  );

  const exigeComunidade = selectedReport.key === "comunidades-estruturas";
  const temFiltroComunidade = exigeComunidade || selectedReport.key === "estruturas";
  const comunidadeSelecionadaNome = useMemo(
    () => comunidades.find((item) => item.id === comunidadeFiltroId)?.label,
    [comunidades, comunidadeFiltroId],
  );
  const comunidadeTopo = useMemo(() => {
    if (!exigeComunidade) return "";
    if (comunidadeSelecionadaNome) return comunidadeSelecionadaNome;
    const nomeDaLista = rows[0]?.comunidade;
    return typeof nomeDaLista === "string" ? nomeDaLista : "";
  }, [comunidadeSelecionadaNome, exigeComunidade, rows]);

  const requestParams = useMemo(() => {
    if (temFiltroComunidade && comunidadeFiltroId) {
      return { comunidadeId: comunidadeFiltroId };
    }

    return undefined;
  }, [comunidadeFiltroId, temFiltroComunidade]);

  const load = async () => {
    if (exigeComunidade && !comunidadeFiltroId) {
      setRows([]);
      setError("Selecione a comunidade para consultar o relatório comunidade estrutura.");
      return;
    }


    setLoading(true);
    setError("");
    try {
      const response = await api.get<ReportRow[]>(selectedReport.endpoint, { params: requestParams });
      setRows(response.data);
    } catch (requestError) {
      setError(getApiError(requestError));
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const downloadPdf = async () => {
    if (exigeComunidade && !comunidadeFiltroId) {
      setError("Selecione a comunidade para baixar o relatório comunidade estrutura.");
      return;
    }


    setError("");
    try {
      const response = await api.get<Blob>(selectedReport.pdfEndpoint, {
        responseType: "blob",
        params: requestParams,
      });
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
  }, [selectedReport.endpoint, exigeComunidade, comunidadeFiltroId, requestParams]);

  useEffect(() => {
    api.get<Array<Record<string, unknown>>>("/Comunidade/selecionar")
      .then((response) => {
        const options = response.data
          .map((item) => ({
            id: Number(item.id),
            label: String(item.label ?? item.nome ?? `Comunidade ${item.id}`),
          }))
          .filter((item) => item.id > 0)
          .sort((a, b) => a.label.localeCompare(b.label, "pt"));

        setComunidades(options);
      })
      .catch(() => setComunidades([]));
  }, []);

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
            {exigeComunidade && comunidadeTopo && (
              <Typography variant="body2" sx={{ mt: 0.5, fontWeight: 700 }}>
                Comunidade: {comunidadeTopo}
              </Typography>
            )}
          </Box>
          {temFiltroComunidade && (
            <TextField
              select
              label={exigeComunidade ? "Comunidade *" : "Filtrar por comunidade"}
              value={comunidadeFiltroId}
              onChange={(event) => setComunidadeFiltroId(event.target.value === "" ? "" : Number(event.target.value))}
              sx={{ minWidth: 280 }}
            >
              <MenuItem value="">{exigeComunidade ? "Selecione" : "Todas"}</MenuItem>
              {comunidades.map((item) => (
                <MenuItem key={item.id} value={item.id}>{item.label}</MenuItem>
              ))}
            </TextField>
          )}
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
                  const comunidade = formatValue(row.comunidade);
                  const previous = rows[index - 1];
                  const mudouProvincia = selectedReport.key === "responsaveis" && (!previous || previous.provincia !== row.provincia);
                  const mudouMunicipio = selectedReport.key === "responsaveis" && (!previous || previous.provincia !== row.provincia || previous.municipio !== row.municipio);
                  const mudouComunidade = selectedReport.key === "responsaveis" && (!previous || previous.provincia !== row.provincia || previous.municipio !== row.municipio || previous.comunidade !== row.comunidade);

                  return (
                    <Fragment key={`grupo-${index}`}>
                      {mudouProvincia && (
                        <TableRow key={`provincia-${provincia}-${index}`}>
                          <TableCell colSpan={selectedReport.columns.length} sx={{ bgcolor: "rgba(23, 107, 91, 0.1)", fontWeight: 900 }}>
                            {provincia}
                          </TableCell>
                        </TableRow>
                      )}
                      {mudouMunicipio && (
                        <TableRow key={`municipio-${provincia}-${municipio}-${index}`}>
                          <TableCell colSpan={selectedReport.columns.length} sx={{ pl: 4, bgcolor: "rgba(0, 0, 0, 0.03)", fontWeight: 800 }}>
                            {municipio}
                          </TableCell>
                        </TableRow>
                      )}
                      {mudouComunidade && (
                        <TableRow key={`comunidade-${provincia}-${municipio}-${comunidade}-${index}`}>
                          <TableCell colSpan={selectedReport.columns.length} sx={{ pl: 7, bgcolor: "rgba(0, 0, 0, 0.015)", fontWeight: 800 }}>
                            {comunidade}
                          </TableCell>
                        </TableRow>
                      )}
                      <TableRow key={`linha-${index}`} hover>
                        {selectedReport.columns.map((column) => (
                          <TableCell
                            key={column.key}
                            align={column.align}
                            sx={{
                              width: column.width,
                              whiteSpace: column.nowrap ? "nowrap" : undefined,
                            }}
                          >
                            {renderCellValue(row, column, selectedReport.key)}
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
