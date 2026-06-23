import { useCallback, useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Divider,
  IconButton,
  MenuItem,
  Paper,
  Skeleton,
  TextField,
  Tooltip,
  Typography,
} from "@mui/material";
import { AddOutlined, CloseOutlined, ContactPhoneOutlined } from "@mui/icons-material";
import { getApiError } from "../../api/axiosConfig";
import { contactoService } from "../../services/contactoService";
import type { Contacto, TipoContacto } from "../../types/contacto";

interface Props {
  comunidadeId: number;
}

export function ComunidadeContactos({ comunidadeId }: Props) {
  const [contactos, setContactos] = useState<Contacto[]>([]);
  const [tipos, setTipos] = useState<TipoContacto[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [open, setOpen] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const [tipoContactoId, setTipoContactoId] = useState<number | "">("");
  const [valor, setValor] = useState("");
  const [responsavel, setResponsavel] = useState("");

  const tiposPorId = useMemo(
    () => new Map(tipos.map((tipo) => [tipo.id, tipo.nome])),
    [tipos],
  );

  const load = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const [contactosData, tiposData] = await Promise.all([
        contactoService.getByComunidade(comunidadeId),
        contactoService.getTipos(),
      ]);
      setContactos(contactosData);
      setTipos(tiposData);
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  }, [comunidadeId]);

  useEffect(() => {
    void load();
  }, [load]);

  const closeDialog = () => {
    setOpen(false);
    setTipoContactoId("");
    setValor("");
    setResponsavel("");
  };

  const adicionarContacto = async () => {
    if (!tipoContactoId || !valor.trim() || !responsavel.trim()) {
      setError("Preencha o tipo, o contacto e o responsável.");
      return;
    }

    setSaving(true);
    setError("");
    try {
      await contactoService.create({
        tipoContactoId,
        valor: valor.trim(),
        responsavelLider: responsavel.trim(),
        comunidadeId,
      });
      closeDialog();
      setSuccess("Contacto adicionado com sucesso.");
      await load();
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 900, mt: 2 }}>
        <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", gap: 2, mb: 2 }}>
          <Box sx={{ display: "flex", alignItems: "center", gap: 1.25 }}>
            <ContactPhoneOutlined color="primary" />
            <Box>
              <Typography variant="h3">Contactos</Typography>
              <Typography variant="body2" color="text.secondary">
                Contactos associados a esta comunidade.
              </Typography>
            </Box>
          </Box>
          <Button variant="contained" startIcon={<AddOutlined />} onClick={() => setOpen(true)}>
            Adicionar
          </Button>
        </Box>

        {error && <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError("")}>{error}</Alert>}
        {success && <Alert severity="success" sx={{ mb: 2 }} onClose={() => setSuccess("")}>{success}</Alert>}

        {loading ? (
          <Box sx={{ display: "grid", gap: 1 }}>
            <Skeleton height={52} />
            <Skeleton height={52} />
          </Box>
        ) : contactos.length ? (
          <Box>
            {contactos.map((contacto, index) => (
              <Box key={contacto.id}>
                {index > 0 && <Divider />}
                <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "180px 1fr 1fr" }, gap: 2, py: 1.75 }}>
                  <Box>
                    <Typography variant="caption" color="text.secondary">Tipo</Typography>
                    <Typography fontWeight={650}>{tiposPorId.get(contacto.tipoContactoId) ?? "Contacto"}</Typography>
                  </Box>
                  <Box>
                    <Typography variant="caption" color="text.secondary">Contacto</Typography>
                    <Typography>{contacto.valor}</Typography>
                  </Box>
                  <Box>
                    <Typography variant="caption" color="text.secondary">Responsável</Typography>
                    <Typography>{contacto.responsavelLider}</Typography>
                  </Box>
                </Box>
              </Box>
            ))}
          </Box>
        ) : (
          <Box sx={{ py: 4, textAlign: "center" }}>
            <Typography fontWeight={650}>Nenhum contacto cadastrado</Typography>
            <Typography variant="body2" color="text.secondary">Utilize “Adicionar” para criar o primeiro contacto.</Typography>
          </Box>
        )}
      </Paper>

      <Dialog open={open} onClose={closeDialog} fullWidth maxWidth="sm">
        <DialogTitle sx={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
          Adicionar contacto
          <Tooltip title="Fechar"><IconButton onClick={closeDialog}><CloseOutlined /></IconButton></Tooltip>
        </DialogTitle>
        <DialogContent sx={{ display: "grid", gap: 2.5, pt: "12px !important" }}>
          <TextField
            select
            label="Tipo de contacto"
            value={tipoContactoId}
            onChange={(event) => setTipoContactoId(Number(event.target.value))}
            required
            fullWidth
          >
            {tipos.map((tipo) => <MenuItem key={tipo.id} value={tipo.id}>{tipo.nome}</MenuItem>)}
          </TextField>
          <TextField label="Contacto" value={valor} onChange={(event) => setValor(event.target.value)} placeholder="Ex.: +244 923 000 000" required fullWidth />
          <TextField label="Responsável" value={responsavel} onChange={(event) => setResponsavel(event.target.value)} required fullWidth />
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 2.5 }}>
          <Button onClick={closeDialog} disabled={saving}>Cancelar</Button>
          <Button variant="contained" onClick={adicionarContacto} disabled={saving}>
            {saving ? "A guardar..." : "Guardar contacto"}
          </Button>
        </DialogActions>
      </Dialog>
    </>
  );
}
