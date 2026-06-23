import { useCallback, useEffect, useState } from "react";
import { Alert, Box, Button, Paper, Table, TableBody, TableCell, TableContainer, TableHead, TablePagination, TableRow, TextField, Typography } from "@mui/material";
import { FilterAltOutlined, PaymentsOutlined } from "@mui/icons-material";
import { useNavigate } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import type { MovimentosResultado } from "../../types/financeiro";
import { dataLocal, hojeLocalISO, moeda } from "../../types/financeiro";

const hoje = hojeLocalISO();
const inicioMes = `${hoje.slice(0, 8)}01`;

export function MovimentosCaixa() {
  const navigate = useNavigate();
  const [de, setDe] = useState(inicioMes);
  const [ate, setAte] = useState(hoje);
  const [pagina, setPagina] = useState(1);
  const [resultado, setResultado] = useState<MovimentosResultado | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const carregar = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const response = await api.get<MovimentosResultado>("/Financeiro/movimentos", { params: { de, ate, pagina } });
      setResultado(response.data);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  }, [de, ate, pagina]);

  useEffect(() => { void carregar(); }, [carregar]);

  return <>
    <PageHeader title="Movimentos de caixa" description="Entradas financeiras por período, comunidade e forma de pagamento." />
    {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
    <Paper variant="outlined" sx={{ p: 2, mb: 2 }}>
      <Box sx={{ display: "flex", flexWrap: "wrap", gap: 1.5, alignItems: "center" }}>
        <TextField type="date" label="Data inicial" value={de} onChange={(event) => { setDe(event.target.value); setPagina(1); }} slotProps={{ inputLabel: { shrink: true } }} />
        <TextField type="date" label="Data final" value={ate} onChange={(event) => { setAte(event.target.value); setPagina(1); }} slotProps={{ inputLabel: { shrink: true } }} />
        <Button variant="outlined" startIcon={<FilterAltOutlined />} onClick={carregar} disabled={loading}>{loading ? "A consultar..." : "Aplicar filtros"}</Button>
        <Box sx={{ flex: 1 }} />
        <Button variant="contained" startIcon={<PaymentsOutlined />} onClick={() => navigate("/financeiro/cotas/pagar")}>Receber cota</Button>
      </Box>
    </Paper>

    <Paper variant="outlined" sx={{ overflow: "hidden" }}>
      <TableContainer><Table size="small">
        <TableHead><TableRow><TableCell>Data</TableCell><TableCell>Comunidade</TableCell><TableCell>Tipo</TableCell><TableCell>Descrição</TableCell><TableCell>Forma</TableCell><TableCell>Operador</TableCell><TableCell align="right">Valor</TableCell></TableRow></TableHead>
        <TableBody>
          {(resultado?.registos ?? []).map((item) => <TableRow key={item.transacaoId} hover>
            <TableCell sx={{ whiteSpace: "nowrap" }}>{dataLocal(item.dataRegisto)}</TableCell><TableCell>{item.comunidadeNome}</TableCell><TableCell>{item.tipoTransacao}</TableCell><TableCell>{item.descricao}</TableCell><TableCell>{item.formaPagamento}</TableCell><TableCell>{item.operadorNome}</TableCell><TableCell align="right" sx={{ fontWeight: 750 }}>{moeda(item.valor)}</TableCell>
          </TableRow>)}
          {!resultado?.registos.length && <TableRow><TableCell colSpan={7} align="center" sx={{ py: 5 }}><Typography color="text.secondary">Nenhum movimento encontrado.</Typography></TableCell></TableRow>}
        </TableBody>
      </Table></TableContainer>
      <TablePagination component="div" count={resultado?.totalRegistos ?? 0} page={Math.max(0, pagina - 1)} rowsPerPage={resultado?.tamanhoPagina ?? 10} rowsPerPageOptions={[resultado?.tamanhoPagina ?? 10]} onPageChange={(_, nextPage) => setPagina(nextPage + 1)} />
    </Paper>
  </>;
}
