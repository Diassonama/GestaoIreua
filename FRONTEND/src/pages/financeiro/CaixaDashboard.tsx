import { useCallback, useEffect, useState } from "react";
import { Alert, Box, Button, Chip, Paper, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TextField, Typography } from "@mui/material";
import { AccountBalanceWalletOutlined, CalendarTodayOutlined, MoneyOffOutlined, PaymentsOutlined, ReceiptLongOutlined, SyncOutlined } from "@mui/icons-material";
import { useNavigate } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import type { CotaFinanceira, MovimentosResultado, ResumoCaixa } from "../../types/financeiro";
import { dataLocal, hojeLocalISO, moeda } from "../../types/financeiro";

const hoje = hojeLocalISO();

export function CaixaDashboard() {
  const navigate = useNavigate();
  const [data, setData] = useState(hoje);
  const [resumo, setResumo] = useState<ResumoCaixa | null>(null);
  const [movimentos, setMovimentos] = useState<MovimentosResultado | null>(null);
  const [dividas, setDividas] = useState<CotaFinanceira[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const carregar = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const ano = Number(data.slice(0, 4));
      const [resumoResponse, movimentosResponse, dividasResponse] = await Promise.all([
        api.get<ResumoCaixa>("/Financeiro/caixa/resumo", { params: { data } }),
        api.get<MovimentosResultado>("/Financeiro/movimentos", { params: { de: data, ate: data, pagina: 1 } }),
        api.get<CotaFinanceira[]>("/Financeiro/cotas", { params: { ano, status: "DIVIDA" } }),
      ]);
      setResumo(resumoResponse.data);
      setMovimentos(movimentosResponse.data);
      setDividas(dividasResponse.data);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  }, [data]);

  useEffect(() => { void carregar(); }, [carregar]);

  const cards = [
    { label: "Entradas do dia", value: moeda(resumo?.totalCaixa ?? 0), icon: AccountBalanceWalletOutlined, color: "#176b5b", bg: "#e5f1ee" },
    { label: "Cotas recebidas", value: moeda(resumo?.totalCotas ?? 0), icon: PaymentsOutlined, color: "#285f87", bg: "#e5edf3" },
    { label: "Taxas documentais", value: moeda(resumo?.totalTaxasDocumentais ?? 0), icon: ReceiptLongOutlined, color: "#a26916", bg: "#f6eddd" },
    { label: "Dívida vencida", value: moeda(resumo?.dividaVencida ?? 0), icon: MoneyOffOutlined, color: "#a23d45", bg: "#f7e8e9" },
  ];

  return (
    <>
      <PageHeader title="Caixa" description="Posição diária, recebimentos e valores em dívida." />
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}

      <Paper variant="outlined" sx={{ p: 2, mb: 2.5 }}>
        <Box sx={{ display: "flex", gap: 1.5, alignItems: "center", flexWrap: "wrap" }}>
          <TextField type="date" label="Dia do caixa" value={data} onChange={(event) => setData(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          <Button variant="outlined" startIcon={<SyncOutlined />} onClick={carregar} disabled={loading}>{loading ? "A atualizar..." : "Atualizar"}</Button>
          <Box sx={{ flex: 1 }} />
          <Button startIcon={<ReceiptLongOutlined />} onClick={() => navigate("/financeiro/movimentos")}>Movimentos</Button>
          <Button startIcon={<MoneyOffOutlined />} onClick={() => navigate("/financeiro/dividas")}>Dívidas</Button>
          <Button variant="contained" startIcon={<PaymentsOutlined />} onClick={() => navigate("/financeiro/cotas/pagar")}>Receber cota</Button>
        </Box>
      </Paper>

      <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr", xl: "repeat(4, 1fr)" }, gap: 2, mb: 2.5 }}>
        {cards.map((card) => {
          const Icon = card.icon;
          return <Paper key={card.label} variant="outlined" sx={{ p: 2.25 }}>
            <Box sx={{ display: "flex", justifyContent: "space-between", gap: 2, alignItems: "center" }}>
              <Box><Typography color="text.secondary" fontSize={13}>{card.label}</Typography><Typography fontSize={23} fontWeight={750} sx={{ mt: 0.5 }}>{card.value}</Typography></Box>
              <Box sx={{ width: 42, height: 42, borderRadius: 1, bgcolor: card.bg, color: card.color, display: "grid", placeItems: "center" }}><Icon /></Box>
            </Box>
          </Paper>;
        })}
      </Box>

      <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", xl: "minmax(0, 1.5fr) minmax(340px, .8fr)" }, gap: 2 }}>
        <Paper variant="outlined" sx={{ overflow: "hidden" }}>
          <Box sx={{ px: 2.5, py: 2, display: "flex", alignItems: "center", justifyContent: "space-between" }}>
            <Box><Typography variant="h3">Movimentos do dia</Typography><Typography variant="body2" color="text.secondary">{resumo?.quantidadeMovimentos ?? 0} operação(ões) registada(s).</Typography></Box>
            <CalendarTodayOutlined color="action" />
          </Box>
          <TableContainer><Table size="small">
            <TableHead><TableRow><TableCell>Hora</TableCell><TableCell>Comunidade</TableCell><TableCell>Movimento</TableCell><TableCell>Forma</TableCell><TableCell align="right">Valor</TableCell></TableRow></TableHead>
            <TableBody>
              {(movimentos?.registos ?? []).slice(0, 8).map((item) => <TableRow key={item.transacaoId} hover>
                <TableCell>{dataLocal(item.dataRegisto).split(" ").at(-1)}</TableCell><TableCell>{item.comunidadeNome}</TableCell><TableCell>{item.tipoTransacao}</TableCell><TableCell>{item.formaPagamento}</TableCell><TableCell align="right" sx={{ fontWeight: 700 }}>{moeda(item.valor)}</TableCell>
              </TableRow>)}
              {!movimentos?.registos.length && <TableRow><TableCell colSpan={5} align="center" sx={{ py: 4, color: "text.secondary" }}>Sem movimentos neste dia.</TableCell></TableRow>}
            </TableBody>
          </Table></TableContainer>
        </Paper>

        <Paper variant="outlined" sx={{ overflow: "hidden" }}>
          <Box sx={{ px: 2.5, py: 2 }}><Typography variant="h3">Dívidas prioritárias</Typography><Typography variant="body2" color="text.secondary">{resumo?.quantidadeCotasVencidas ?? 0} cota(s) vencida(s).</Typography></Box>
          <Box sx={{ px: 2, pb: 2, display: "grid", gap: 1 }}>
            {dividas.slice(0, 6).map((item) => <Box key={item.id} sx={{ py: 1.25, borderTop: 1, borderColor: "divider", display: "flex", justifyContent: "space-between", gap: 2 }}>
              <Box sx={{ minWidth: 0 }}><Typography noWrap fontWeight={650}>{item.comunidadeNome}</Typography><Typography variant="caption" color="text.secondary">Cota {String(item.mes).padStart(2, "0")}/{item.ano}</Typography></Box>
              <Box sx={{ textAlign: "right" }}><Typography fontWeight={750} color="error.main">{moeda(item.saldoEmDivida)}</Typography><Chip size="small" label="Vencida" color="error" variant="outlined" /></Box>
            </Box>)}
            {!dividas.length && <Typography color="text.secondary" sx={{ py: 3, textAlign: "center" }}>Sem dívidas vencidas.</Typography>}
          </Box>
        </Paper>
      </Box>
    </>
  );
}
