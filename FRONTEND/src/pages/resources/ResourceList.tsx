import { useCallback, useEffect, useMemo, useState } from "react";
import { Alert, InputAdornment, TextField } from "@mui/material";
import { SearchOutlined } from "@mui/icons-material";
import { useNavigate, useParams } from "react-router-dom";
import { api, getApiError } from "../../api/axiosConfig";
import { ConfirmDialog } from "../../components/ConfirmDialog/ConfirmDialog";
import { DataTable } from "../../components/DataTable/DataTable";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { resources } from "../../config/resources";
import { loadRelationOptions, relationSources } from "../../config/relations";
import { useAuth } from "../../hooks/useAuth";
import { resourceService } from "../../services/resourceService";
import type { ResourceRecord } from "../../types/resource";

const resolveFileUrl = (url?: string) => {
  if (!url) return "";
  if (/^https?:\/\//i.test(url)) return url;

  const baseUrl = new URL(api.defaults.baseURL || "/", window.location.origin);
  const path = url.startsWith("/") ? url : `/${url}`;
  return `${baseUrl.origin}${path}`;
};

export function ResourceList() {
  const { resourceKey = "" } = useParams();
  const config = resources[resourceKey];
  const navigate = useNavigate();
  const { user } = useAuth();
  const [rows, setRows] = useState<ResourceRecord[]>([]);
  const [relationLabels, setRelationLabels] = useState<Record<string, Map<number, string>>>({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [deleting, setDeleting] = useState<ResourceRecord | null>(null);
  const [deleteLoading, setDeleteLoading] = useState(false);
  const [downloadingId, setDownloadingId] = useState<string | null>(null);

  const load = useCallback(async () => {
    if (!config) return;
    setLoading(true);
    setError("");
    try {
      setRows(await resourceService.getAll(config));
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setLoading(false);
    }
  }, [config]);

  useEffect(() => { void load(); }, [load]);

  useEffect(() => {
    if (!config) return;
    const relationshipFields = config.fields
      .filter((field) => field.list && relationSources[field.name])
      .map((field) => field.name);

    loadRelationOptions(relationshipFields)
      .then((options) => setRelationLabels(Object.fromEntries(
        Object.entries(options).map(([fieldName, items]) => [
          fieldName,
          new Map(items.map((item) => [item.id, item.label])),
        ]),
      )))
      .catch((requestError) => setError(getApiError(requestError)));
  }, [config]);

  const displayRows = useMemo(() => rows.map((row) => {
    const displayRow = { ...row };
    Object.entries(relationLabels).forEach(([fieldName, labels]) => {
      const id = Number(row[fieldName]);
      if (id && labels.has(id)) displayRow[fieldName] = labels.get(id);
    });
    return displayRow;
  }), [rows, relationLabels]);

  const filteredRows = useMemo(() => {
    const query = search.trim().toLocaleLowerCase("pt");
    if (!query) return displayRows;
    return displayRows.filter((row) =>
      Object.values(row).some((value) =>
        ["string", "number"].includes(typeof value) && String(value).toLocaleLowerCase("pt").includes(query),
      ),
    );
  }, [displayRows, search]);

  if (!config) return <Alert severity="error">Módulo não configurado.</Alert>;
  if (loading) return <Loading />;

  const confirmDelete = async () => {
    if (!deleting?.id) return;
    setDeleteLoading(true);
    try {
      await resourceService.delete(config, String(deleting.id));
      setDeleting(null);
      setSuccess("Registo eliminado com sucesso.");
      await load();
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setDeleteLoading(false);
    }
  };

  const download = async (row: ResourceRecord) => {
    if (!row.id) return;
    setDownloadingId(String(row.id));
    setError("");
    try {
      await resourceService.download(config, String(row.id));
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setDownloadingId(null);
    }
  };

  const openFile = (row: ResourceRecord) => {
    const url = typeof row.arquivoUrl === "string" ? resolveFileUrl(row.arquivoUrl) : "";
    if (!url) {
      setError("Este registo não tem documento anexado.");
      return;
    }

    window.open(url, "_blank", "noopener,noreferrer");
  };

  return (
    <>
      <PageHeader
        title={config.title}
        description={`Consulte e mantenha os registos de ${config.title.toLocaleLowerCase("pt")}.`}
        onCreate={config.canCreate === false ? undefined : () => navigate(`/${config.key}/novo`)}
        createLabel={config.createLabel ?? `Nova ${config.singular.toLocaleLowerCase("pt")}`}
      />
      {error && <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError("")}>{error}</Alert>}
      {success && <Alert severity="success" sx={{ mb: 2 }} onClose={() => setSuccess("")}>{success}</Alert>}
      <TextField
        size="small"
        value={search}
        onChange={(event) => { setSearch(event.target.value); setPage(0); }}
        placeholder="Pesquisar nos registos"
        sx={{ width: { xs: "100%", sm: 360 }, mb: 2 }}
        slotProps={{ input: { startAdornment: <InputAdornment position="start"><SearchOutlined /></InputAdornment> } }}
      />
      <DataTable
        rows={filteredRows}
        fields={config.fields}
        page={page}
        rowsPerPage={rowsPerPage}
        onPageChange={setPage}
        onRowsPerPageChange={(size) => { setRowsPerPage(size); setPage(0); }}
        onView={config.canView === false ? undefined : (row) => navigate(`/${config.key}/${row.id}`)}
        onEdit={config.canEdit === false ? undefined : (row) => navigate(`/${config.key}/editar/${row.id}`)}
        onDelete={config.canDelete !== false && user?.role === "ADMINISTRADOR" ? setDeleting : undefined}
        onDownload={config.canDownload && !downloadingId ? download : undefined}
        onOpenFile={resourceKey === "anexos-ministro" ? openFile : undefined}
      />
      <ConfirmDialog
        open={Boolean(deleting)}
        title={`Eliminar ${config.singular.toLocaleLowerCase("pt")}`}
        message="Esta ação não pode ser anulada. Confirma a eliminação deste registo?"
        loading={deleteLoading}
        onClose={() => setDeleting(null)}
        onConfirm={confirmDelete}
      />
    </>
  );
}
