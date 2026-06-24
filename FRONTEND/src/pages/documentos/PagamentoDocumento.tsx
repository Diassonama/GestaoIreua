import { useEffect, useMemo, useState } from "react";
import { Alert, Box, Button, Divider, MenuItem, Paper, TextField, Typography } from "@mui/material";
import { ArrowBackOutlined, PaymentOutlined } from "@mui/icons-material";
import { useLocation, useNavigate } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { loadRelationOptions } from "../../config/relations";
import { resources } from "../../config/resources";
import { resourceService } from "../../services/resourceService";
import type { ResourceRecord } from "../../types/resource";

interface DocumentoGerado {
  documentoId: number;
  numeroDocumento: string;
}

interface PrecoDocumento {
  templateId: number;
  valorEmissao: number;
}

interface FormaPagamento {
  id: number;
  nome: string;
  isActive: boolean;
}

interface LocationState {
  emissao?: ResourceRecord;
}

export function PagamentoDocumento() {
  const navigate = useNavigate();
  const { state } = useLocation() as { state: LocationState | null };
  const emissao = state?.emissao;
  const [preco, setPreco] = useState<PrecoDocumento | null>(null);
  const [formasPagamento, setFormasPagamento] = useState<FormaPagamento[]>([]);
  const [labels, setLabels] = useState<Record<string, Map<number, string>>>({});
  const [formaPagamentoId, setFormaPagamentoId] = useState<number | "">("");
  const [documentoId, setDocumentoId] = useState<number | null>(() => {
    const id = Number(emissao?.id);
    return Number.isFinite(id) && id > 0 ? id : null;
  });
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!emissao) {
      navigate("/documentos", { replace: true });
      return;
    }

    Promise.all([
      api.get<PrecoDocumento>(`/PrecosDocumento/template/${Number(emissao.templateId)}`),
      api.get<FormaPagamento[]>("/FormasPagamento"),
      loadRelationOptions(["templateId", "comunidadeId", "estruturaIgrejaId", "pessoaId"]),
    ])
      .then(([precoResponse, formasResponse, relationOptions]) => {
        setPreco(precoResponse.data);
        setFormasPagamento(
          formasResponse.data
            .filter((forma) => forma.id > 0 && forma.isActive)
            .sort((a, b) => a.nome.localeCompare(b.nome, "pt")),
        );
        setLabels(Object.fromEntries(Object.entries(relationOptions).map(([field, options]) => [
          field,
          new Map(options.map((option) => [option.id, option.label])),
        ])));
      })
      .catch((requestError) => setError(getApiError(requestError)))
      .finally(() => setLoading(false));
  }, [emissao, navigate]);

  const resumo = useMemo(() => {
    if (!emissao) return [];
    const label = (field: string) => labels[field]?.get(Number(emissao[field])) ?? "—";
    return [
      ["Template", label("templateId")],
      ["Comunidade", label("comunidadeId")],
      ["Estrutura", emissao.estruturaIgrejaId ? label("estruturaIgrejaId") : "Não aplicável"],
      ["Pessoa", label("pessoaId")],
    ];
  }, [emissao, labels]);

  if (!emissao || loading) return <Loading label="A preparar o pagamento..." />;

  const confirmar = async () => {
    if (documentoId && emissao?.pago) {
      setSubmitting(true);
      setError("");
      try {
        await resourceService.download(resources.documentos, String(documentoId));
        navigate("/documentos", { replace: true });
      } catch (requestError) {
        setError(getApiError(requestError));
      } finally {
        setSubmitting(false);
      }
      return;
    }

    if (!formaPagamentoId) {
      setError("Selecione a forma de pagamento.");
      return;
    }

    setSubmitting(true);
    setError("");
    try {
      let id = documentoId;
      if (!id) {
        const response = await api.post<DocumentoGerado>("/DocumentosEmitido/emitir", emissao);
        id = response.data.documentoId;
        setDocumentoId(id);
      }

      await api.post("/Financeiro/documentos/pagar", {
        documentoId: id,
        formaPagamentoId: Number(formaPagamentoId),
      });
      await resourceService.download(resources.documentos, String(id));
      navigate("/documentos", { replace: true });
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <>
      <PageHeader title="Pagamento da emissão" description="Confirmação financeira do documento." />
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 760 }}>
        <Typography variant="h3">Resumo do documento</Typography>
        <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" }, gap: 2, mt: 2 }}>
          {resumo.map(([titulo, valor]) => (
            <Box key={titulo}>
              <Typography variant="caption" color="text.secondary">{titulo}</Typography>
              <Typography fontWeight={650}>{valor}</Typography>
            </Box>
          ))}
        </Box>

        <Divider sx={{ my: 3 }} />
        <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" }, gap: 2 }}>
          <TextField
            label="Valor a pagar"
            value={preco ? Number(preco.valorEmissao).toLocaleString("pt-AO", { style: "currency", currency: "AOA" }) : "—"}
            slotProps={{ input: { readOnly: true } }}
            fullWidth
          />
          <TextField select label="Forma de pagamento" value={formaPagamentoId} onChange={(event) => setFormaPagamentoId(Number(event.target.value))} required fullWidth>
            {formasPagamento.map((forma) => <MenuItem key={forma.id} value={forma.id}>{forma.nome}</MenuItem>)}
          </TextField>
        </Box>

        <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 1.5, mt: 3 }}>
          <Button startIcon={<ArrowBackOutlined />} onClick={() => navigate(-1)} disabled={submitting}>Voltar</Button>
          <Button variant="contained" startIcon={<PaymentOutlined />} onClick={confirmar} disabled={submitting || !preco}>
            {submitting ? "A processar..." : documentoId && emissao.pago ? "Baixar documento" : "Confirmar pagamento e emitir"}
          </Button>
        </Box>
      </Paper>
    </>
  );
}
