import { useEffect, useState } from "react";
import { Alert, Box, Button, Paper, Typography } from "@mui/material";
import { ArrowBackOutlined, EditOutlined, InsertDriveFileOutlined, OpenInNewOutlined } from "@mui/icons-material";
import { useNavigate, useParams } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { ComunidadeContactos } from "../../components/ComunidadeContactos/ComunidadeContactos";
import { resources } from "../../config/resources";
import { resourceService } from "../../services/resourceService";
import type { ResourceRecord } from "../../types/resource";

const resolveFileUrl = (url?: string) => {
  if (!url) return "";
  if (/^https?:\/\//i.test(url)) return url;

  const baseUrl = new URL(api.defaults.baseURL || "/", window.location.origin);
  const path = url.startsWith("/") ? url : `/${url}`;
  return `${baseUrl.origin}${path}`;
};

const getFileExtension = (fileNameOrUrl: string) => {
  const cleanValue = fileNameOrUrl.split("?")[0].split("#")[0];
  const extension = cleanValue.split(".").pop();
  return extension ? extension.toLowerCase() : "";
};

const isImageFile = (fileNameOrUrl: string) => ["jpg", "jpeg", "png", "webp", "gif"].includes(getFileExtension(fileNameOrUrl));
const isPdfFile = (fileNameOrUrl: string) => getFileExtension(fileNameOrUrl) === "pdf";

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

  const arquivoUrl = resourceKey === "anexos-ministro" && typeof record.arquivoUrl === "string"
    ? resolveFileUrl(record.arquivoUrl)
    : "";
  const arquivoNome = typeof record.arquivoUrl === "string"
    ? record.arquivoUrl.split("/").pop() || "Ficheiro anexo"
    : "Ficheiro anexo";

  return (
    <>
      <PageHeader title={config.singular} description={`Detalhes do registo nº ${id}.`} />
      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 900 }}>
        <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr" }, gap: 3 }}>
          {config.fields.filter((field) => field.detail !== false).map((field) => (
            <Box key={field.name}><Typography variant="caption" color="text.secondary">{field.label}</Typography><Typography fontWeight={650}>{String(record[field.name] ?? "—")}</Typography></Box>
          ))}
        </Box>
        {arquivoUrl && (
          <Box sx={{ mt: 4 }}>
            <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", gap: 1, mb: 1 }}>
              <Typography variant="h3">Ficheiro anexo</Typography>
              <Button
                component="a"
                href={arquivoUrl}
                target="_blank"
                rel="noreferrer"
                variant="outlined"
                startIcon={<OpenInNewOutlined />}
              >
                Abrir
              </Button>
            </Box>
            <Box sx={{ border: 1, borderColor: "divider", borderRadius: 1, bgcolor: "background.paper", overflow: "hidden" }}>
              {isImageFile(arquivoNome || arquivoUrl) ? (
                <Box
                  component="img"
                  src={arquivoUrl}
                  alt={arquivoNome}
                  sx={{ display: "block", width: "100%", maxHeight: 560, objectFit: "contain", bgcolor: "white" }}
                />
              ) : isPdfFile(arquivoNome || arquivoUrl) ? (
                <Box
                  component="iframe"
                  src={arquivoUrl}
                  title={arquivoNome}
                  sx={{ display: "block", width: "100%", height: { xs: 420, md: 640 }, border: 0, bgcolor: "white" }}
                />
              ) : (
                <Box sx={{ p: 2, display: "flex", alignItems: "center", gap: 1.5 }}>
                  <InsertDriveFileOutlined color="action" />
                  <Box sx={{ minWidth: 0 }}>
                    <Typography variant="body2" fontWeight={800} noWrap>{arquivoNome}</Typography>
                    <Typography variant="caption" color="text.secondary">
                      Pré-visualização direta indisponível para este formato.
                    </Typography>
                  </Box>
                </Box>
              )}
            </Box>
          </Box>
        )}
        <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 1.5, mt: 4 }}>
          <Button startIcon={<ArrowBackOutlined />} onClick={() => navigate(`/${config.key}`)}>Voltar</Button>
          {config.canEdit !== false && (
            <Button variant="contained" startIcon={<EditOutlined />} onClick={() => navigate(`/${config.key}/editar/${id}`)}>Editar</Button>
          )}
        </Box>
      </Paper>
      {resourceKey === "comunidades" && <ComunidadeContactos comunidadeId={Number(id)} />}
    </>
  );
}
