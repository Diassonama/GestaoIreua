import { useCallback, useEffect, useMemo, useState } from "react";
import { Alert, Box, Button, Chip, MenuItem, Paper, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TextField, Typography } from "@mui/material";
import { FilterAltOutlined, PaymentOutlined } from "@mui/icons-material";
import { useNavigate } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { loadRelationOptions, type RelationOption } from "../../config/relations";
import type { CotaFinanceira } from "../../types/financeiro";
import { moeda } from "../../types/financeiro";

export function DividasCotas() {
  const navigate = useNavigate();
  const [ano, setAno] = useState(new Date().getFullYear());
  const [comunidadeId, setComunidadeId] = useState<number | "">("");
  const [comunidades, setComunidades] = useState<RelationOption[]>([]);
  const [cotas, setCotas] = useState<CotaFinanceira[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    loadRelationOptions(["comunidadeId"]).then((options) => setComunidades(options.comunidadeId ?? [])).catch(() => undefined);
  }, []);

  const carregar = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const response = await api.get<CotaFinanceira[]>("/Financeiro/cotas", { params: { ano, status: "DIVIDA", comunidadeId: comunidadeId || undefined } });
      setCotas(response.data);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  }, [ano, comunidadeId]);

  useEffect(() => { void carregar(); }, [carregar]);
  const total = useMemo(() => cotas.reduce((soma, cota) => soma + Number(cota.saldoEmDivida), 0), [cotas]);

  return <>
    <PageHeader title="Dívidas de cotas" description="Cotas vencidas com saldo pendente por comunidade." />
    {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
    <Paper variant="outlined" sx={{ p: 2, mb: 2 }}>
      <Box sx={{ display: "flex", gap: 1.5, flexWrap: "wrap", alignItems: "center" }}>
        <TextField type="number" label="Ano" value={ano} onChange={(event) => setAno(Number(event.target.value))} sx={{ width: 130 }} />
        <TextField select label="Comunidade" value={comunidadeId} onChange={(event) => setComunidadeId(event.target.value === "" ? "" : Number(event.target.value))} sx={{ minWidth: 280 }}>
          <MenuItem value="">Todas as comunidades</MenuItem>{comunidades.map((item) => <MenuItem key={item.id} value={item.id}>{item.label}</MenuItem>)}
        </TextField>
        <Button variant="outlined" startIcon={<FilterAltOutlined />} onClick={carregar} disabled={loading}>{loading ? "A consultar..." : "Aplicar filtros"}</Button>
        <Box sx={{ flex: 1 }} />
        <Box sx={{ textAlign: "right" }}><Typography variant="caption" color="text.secondary">Total em dívida</Typography><Typography fontSize={22} fontWeight={750} color="error.main">{moeda(total)}</Typography></Box>
      </Box>
    </Paper>
    <Paper variant="outlined" sx={{ overflow: "hidden" }}>
      <TableContainer><Table size="small">
        <TableHead><TableRow><TableCell>Comunidade</TableCell><TableCell>Período</TableCell><TableCell>Vencimento</TableCell><TableCell align="right">Obrigatório</TableCell><TableCell align="right">Pago</TableCell><TableCell align="right">Em dívida</TableCell><TableCell>Estado</TableCell><TableCell align="right">Ação</TableCell></TableRow></TableHead>
        <TableBody>
          {cotas.map((cota) => <TableRow key={cota.id} hover><TableCell>{cota.comunidadeNome}</TableCell><TableCell>{String(cota.mes).padStart(2, "0")}/{cota.ano}</TableCell><TableCell>{new Date(`${cota.dataVencimento}T00:00:00`).toLocaleDateString("pt-AO")}</TableCell><TableCell align="right">{moeda(cota.valorObrigatorio)}</TableCell><TableCell align="right">{moeda(cota.valorPago)}</TableCell><TableCell align="right" sx={{ color: "error.main", fontWeight: 750 }}>{moeda(cota.saldoEmDivida)}</TableCell><TableCell><Chip size="small" label={cota.statusPagamento} color={cota.statusPagamento === "PARCIAL" ? "warning" : "error"} variant="outlined" /></TableCell><TableCell align="right"><Button size="small" startIcon={<PaymentOutlined />} onClick={() => navigate(`/financeiro/cotas/pagar?cotaId=${cota.id}`)}>Pagar</Button></TableCell></TableRow>)}
          {!cotas.length && <TableRow><TableCell colSpan={8} align="center" sx={{ py: 5 }}><Typography color="text.secondary">Não existem dívidas vencidas para o filtro selecionado.</Typography></TableCell></TableRow>}
        </TableBody>
      </Table></TableContainer>
    </Paper>
  </>;
}
