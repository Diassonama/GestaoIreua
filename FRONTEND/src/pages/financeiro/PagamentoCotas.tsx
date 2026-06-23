import { useCallback, useEffect, useMemo, useState } from "react";
import { Alert, Box, Button, Divider, MenuItem, Paper, TextField, Typography } from "@mui/material";
import { PaymentOutlined, ReceiptLongOutlined } from "@mui/icons-material";
import { useSearchParams } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { loadRelationOptions, type RelationOption } from "../../config/relations";
import type { CotaFinanceira } from "../../types/financeiro";
import { moeda } from "../../types/financeiro";

interface FormaPagamento { id: number; nome: string; isActive: boolean }
interface TipoTransacao { id: number; codigo: string; nome: string; isActive: boolean }
interface PagamentoResposta {
  mensagem: string;
  pagamento: { transacaoId: number; totalPago: number; valorObrigatorio: number; statusPagamento: string; numeroRecibo?: string };
}

export function PagamentoCotas() {
  const [searchParams] = useSearchParams();
  const cotaInicial = Number(searchParams.get("cotaId") || 0);
  const [comunidades, setComunidades] = useState<RelationOption[]>([]);
  const [cotas, setCotas] = useState<CotaFinanceira[]>([]);
  const [formas, setFormas] = useState<FormaPagamento[]>([]);
  const [tipoTransacaoId, setTipoTransacaoId] = useState(0);
  const [comunidadeId, setComunidadeId] = useState<number | "">("");
  const [cotaId, setCotaId] = useState<number | "">(cotaInicial || "");
  const [formaPagamentoId, setFormaPagamentoId] = useState<number | "">("");
  const [valorPago, setValorPago] = useState<number | "">("");
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const ano = new Date().getFullYear();

  const carregar = useCallback(async () => {
    setLoading(true);
    try {
      const [cotasResponse, formasResponse, tiposResponse, relations] = await Promise.all([
        api.get<CotaFinanceira[]>("/Financeiro/cotas", { params: { ano, status: "EM_ABERTO" } }),
        api.get<FormaPagamento[]>("/FormasPagamento"),
        api.get<TipoTransacao[]>("/TiposTransacao"),
        loadRelationOptions(["comunidadeId"]),
      ]);
      setCotas(cotasResponse.data);
      setFormas(formasResponse.data.filter((item) => item.isActive && item.id > 0));
      setComunidades(relations.comunidadeId ?? []);
      setTipoTransacaoId(tiposResponse.data.find((item) => item.isActive && item.codigo.toUpperCase() === "COTA_MENSAL")?.id ?? 0);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  }, [ano]);

  useEffect(() => { void carregar(); }, [carregar]);
  const cota = useMemo(() => cotas.find((item) => item.id === Number(cotaId)), [cotas, cotaId]);
  const cotasFiltradas = useMemo(() => comunidadeId ? cotas.filter((item) => item.comunidadeId === comunidadeId) : cotas, [cotas, comunidadeId]);

  useEffect(() => {
    if (cota) {
      setComunidadeId(cota.comunidadeId);
      setValorPago(cota.saldoEmDivida);
    }
  }, [cota]);

  const baixarRecibo = async (transacaoId: number) => {
    const response = await api.get<Blob>(`/Financeiro/cotas/transacoes/${transacaoId}/recibo`, { responseType: "blob" });
    const url = URL.createObjectURL(response.data);
    const link = document.createElement("a");
    link.href = url;
    link.download = `recibo-cota-${transacaoId}.pdf`;
    link.click();
    URL.revokeObjectURL(url);
  };

  const pagar = async () => {
    if (!cotaId || !formaPagamentoId || !valorPago || !tipoTransacaoId) {
      setError("Preencha a cota, o valor e a forma de pagamento.");
      return;
    }
    if (Number(valorPago) > Number(cota?.saldoEmDivida ?? 0)) {
      setError("O valor não pode exceder o saldo em dívida.");
      return;
    }

    setSubmitting(true);
    setError("");
    setSuccess("");
    try {
      const response = await api.post<PagamentoResposta>("/Financeiro/cotas/pagar", {
        cotaId: Number(cotaId), valorPago: Number(valorPago), tipoTransacaoId, formaPagamentoId: Number(formaPagamentoId),
      });
      setSuccess(`${response.data.mensagem} Recibo preparado para download.`);
      await baixarRecibo(response.data.pagamento.transacaoId);
      setCotaId("");
      setValorPago("");
      await carregar();
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setSubmitting(false);
    }
  };

  return <>
    <PageHeader title="Pagamento de cotas" description="Registe pagamentos totais ou parciais e emita o respetivo recibo." />
    {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
    {success && <Alert severity="success" icon={<ReceiptLongOutlined />} sx={{ mb: 2 }}>{success}</Alert>}
    <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 920 }}>
      <Typography variant="h3">Identificação da cota</Typography>
      <Box sx={{ mt: 2, display: "grid", gridTemplateColumns: { xs: "1fr", md: "1fr 1.4fr" }, gap: 2 }}>
        <TextField select label="Comunidade" value={comunidadeId} onChange={(event) => { setComunidadeId(event.target.value === "" ? "" : Number(event.target.value)); setCotaId(""); }} disabled={loading}>
          <MenuItem value="">Todas as comunidades</MenuItem>{comunidades.map((item) => <MenuItem key={item.id} value={item.id}>{item.label}</MenuItem>)}
        </TextField>
        <TextField select label="Cota em aberto" value={cotaId} onChange={(event) => setCotaId(Number(event.target.value))} disabled={loading} required>
          {cotasFiltradas.map((item) => <MenuItem key={item.id} value={item.id}>{item.comunidadeNome} - {String(item.mes).padStart(2, "0")}/{item.ano} - saldo {moeda(item.saldoEmDivida)}</MenuItem>)}
        </TextField>
      </Box>

      {cota && <Box sx={{ mt: 2, p: 2, bgcolor: "#f6f8f7", border: 1, borderColor: "divider", borderRadius: 1, display: "grid", gridTemplateColumns: { xs: "1fr 1fr", md: "repeat(4, 1fr)" }, gap: 2 }}>
        {[["Valor obrigatório", moeda(cota.valorObrigatorio)], ["Já pago", moeda(cota.valorPago)], ["Saldo", moeda(cota.saldoEmDivida)], ["Vencimento", new Date(`${cota.dataVencimento}T00:00:00`).toLocaleDateString("pt-AO")]].map(([label, value]) => <Box key={label}><Typography variant="caption" color="text.secondary">{label}</Typography><Typography fontWeight={700}>{value}</Typography></Box>)}
      </Box>}

      <Divider sx={{ my: 3 }} />
      <Typography variant="h3">Dados do recebimento</Typography>
      <Box sx={{ mt: 2, display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" }, gap: 2 }}>
        <TextField type="number" label="Valor recebido (Kz)" value={valorPago} onChange={(event) => setValorPago(event.target.value === "" ? "" : Number(event.target.value))} required slotProps={{ htmlInput: { min: 0.01, max: cota?.saldoEmDivida, step: 0.01 } }} />
        <TextField select label="Forma de pagamento" value={formaPagamentoId} onChange={(event) => setFormaPagamentoId(Number(event.target.value))} required>
          {formas.map((item) => <MenuItem key={item.id} value={item.id}>{item.nome}</MenuItem>)}
        </TextField>
      </Box>
      <Box sx={{ display: "flex", justifyContent: "flex-end", mt: 3 }}>
        <Button variant="contained" startIcon={<PaymentOutlined />} onClick={pagar} disabled={submitting || loading || !cota}>{submitting ? "A processar..." : "Confirmar pagamento e emitir recibo"}</Button>
      </Box>
    </Paper>
  </>;
}
