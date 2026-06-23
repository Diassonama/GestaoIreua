import { useEffect, useState } from "react";
import { Alert, Box, Button, Paper, Typography } from "@mui/material";
import { ArrowBackOutlined, EditOutlined } from "@mui/icons-material";
import { useNavigate, useParams } from "react-router-dom";
import { getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { ComunidadeContactos } from "../../components/ComunidadeContactos/ComunidadeContactos";
import { resources } from "../../config/resources";
import { resourceService } from "../../services/resourceService";
import type { ResourceRecord } from "../../types/resource";

export function ResourceDetails() {
  const { resourceKey = "", id = "" } = useParams();
  const config = resources[resourceKey];
  const navigate = useNavigate();
  const [record, setRecord] = useState<ResourceRecord | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!config) return;
    resourceService.getById(config, id)
      .then(setRecord)
      .catch((requestError) => setError(getApiError(requestError)));
  }, [config, id]);

  if (!config) return <Alert severity="error">Módulo não configurado.</Alert>;
  if (error) return <Alert severity="error">{error}</Alert>;
  if (!record) return <Loading />;

  return (
    <>
      <PageHeader title={config.singular} description={`Detalhes do registo nº ${id}.`} />
      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 900 }}>
        <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" }, gap: 3 }}>
          {config.fields.filter((field) => field.detail !== false).map((field) => (
            <Box key={field.name}><Typography variant="caption" color="text.secondary">{field.label}</Typography><Typography fontWeight={650}>{String(record[field.name] ?? "—")}</Typography></Box>
          ))}
        </Box>
        <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 1.5, mt: 4 }}>
          <Button startIcon={<ArrowBackOutlined />} onClick={() => navigate(`/${config.key}`)}>Voltar</Button>
          <Button variant="contained" startIcon={<EditOutlined />} onClick={() => navigate(`/${config.key}/editar/${id}`)}>Editar</Button>
        </Box>
      </Paper>
      {resourceKey === "comunidades" && <ComunidadeContactos comunidadeId={Number(id)} />}
    </>
  );
}
