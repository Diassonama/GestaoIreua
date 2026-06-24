export type ResourceRecord = Record<string, unknown> & { id?: number | string };

export interface ResourceField {
  name: string;
  label: string;
  type?: "text" | "number" | "date" | "email" | "password" | "file" | "boolean";
  required?: boolean;
  list?: boolean;
  detail?: boolean;
  form?: boolean;
  defaultValue?: string | number;
  multiline?: boolean;
  rows?: number;
}

export interface ResourceConfig {
  key: string;
  title: string;
  singular: string;
  endpoint: string;
  listPath?: string;
  createPath: string;
  updatePath?: (id: string) => string;
  canCreate?: boolean;
  canEdit?: boolean;
  canDelete?: boolean;
  canDownload?: boolean;
  canView?: boolean;
  createLabel?: string;
  createTitle?: string;
  submitLabel?: string;
  fields: ResourceField[];
}
