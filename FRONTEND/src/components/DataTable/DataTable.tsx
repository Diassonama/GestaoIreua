import {
  Box,
  Chip,
  IconButton,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TablePagination,
  TableRow,
  Tooltip,
  Typography,
} from "@mui/material";
import { DeleteOutline, DownloadOutlined, EditOutlined, OpenInNewOutlined, VisibilityOutlined } from "@mui/icons-material";
import type { ResourceField, ResourceRecord } from "../../types/resource";

interface Props {
  rows: ResourceRecord[];
  fields: ResourceField[];
  page: number;
  rowsPerPage: number;
  onPageChange: (page: number) => void;
  onRowsPerPageChange: (size: number) => void;
  onView?: (row: ResourceRecord) => void;
  onEdit?: (row: ResourceRecord) => void;
  onDelete?: (row: ResourceRecord) => void;
  onDownload?: (row: ResourceRecord) => void;
  onOpenFile?: (row: ResourceRecord) => void;
}

const displayValue = (value: unknown, field: ResourceField) => {
  if (typeof value === "boolean") {
    if (field.name === "pago") {
      return <Chip size="small" label={value ? "Pago" : "Pendente"} color={value ? "success" : "warning"} />;
    }
    return <Chip size="small" label={value ? "Ativo" : "Inativo"} color={value ? "success" : "default"} />;
  }
  if (value === null || value === undefined || value === "") return "—";
  if (field.type === "date") {
    const date = new Date(String(value));
    if (!Number.isNaN(date.getTime())) return date.toLocaleDateString("pt-AO");
  }
  return String(value);
};

export function DataTable({ rows, fields, page, rowsPerPage, onPageChange, onRowsPerPageChange, onView, onEdit, onDelete, onDownload, onOpenFile }: Props) {
  const columns = fields.filter((field) => field.list);
  const visibleRows = rows.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage);

  return (
    <Paper variant="outlined" sx={{ overflow: "hidden" }}>
      <TableContainer>
        <Table size="small" sx={{ minWidth: 720 }}>
          <TableHead><TableRow>{columns.map((field) => <TableCell key={field.name}>{field.label}</TableCell>)}<TableCell align="right" sx={{ width: 136 }}>Ações</TableCell></TableRow></TableHead>
          <TableBody>
            {visibleRows.map((row, index) => {
              const canEditRow = !("pago" in row) || row.pago !== true;

              return (
                <TableRow hover key={String(row.id ?? index)}>
                  {columns.map((field) => <TableCell key={field.name}>{displayValue(row[field.name], field)}</TableCell>)}
                  <TableCell align="right">
                    {onView && <Tooltip title="Visualizar"><IconButton size="small" onClick={() => onView(row)}><VisibilityOutlined fontSize="small" /></IconButton></Tooltip>}
                    {onOpenFile && <Tooltip title="Abrir documento"><IconButton size="small" color="primary" onClick={() => onOpenFile(row)}><OpenInNewOutlined fontSize="small" /></IconButton></Tooltip>}
                    {onDownload && row.pago !== false && <Tooltip title="Baixar PDF"><IconButton size="small" color="primary" onClick={() => onDownload(row)}><DownloadOutlined fontSize="small" /></IconButton></Tooltip>}
                    {onEdit && canEditRow && <Tooltip title="Editar"><IconButton size="small" onClick={() => onEdit(row)}><EditOutlined fontSize="small" /></IconButton></Tooltip>}
                    {onDelete && <Tooltip title="Eliminar"><IconButton size="small" color="error" onClick={() => onDelete(row)}><DeleteOutline fontSize="small" /></IconButton></Tooltip>}
                  </TableCell>
                </TableRow>
              );
            })}
            {!visibleRows.length && <TableRow><TableCell colSpan={columns.length + 1}><Box sx={{ py: 6, textAlign: "center" }}><Typography fontWeight={650}>Nenhum registo encontrado</Typography><Typography variant="body2" color="text.secondary">Altere a pesquisa ou crie um novo registo.</Typography></Box></TableCell></TableRow>}
          </TableBody>
        </Table>
      </TableContainer>
      <TablePagination component="div" count={rows.length} page={Math.min(page, Math.max(0, Math.ceil(rows.length / rowsPerPage) - 1))} rowsPerPage={rowsPerPage} onPageChange={(_, next) => onPageChange(next)} onRowsPerPageChange={(event) => onRowsPerPageChange(Number(event.target.value))} rowsPerPageOptions={[5, 10, 25]} labelRowsPerPage="Linhas por página" />
    </Paper>
  );
}
