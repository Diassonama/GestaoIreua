import { api } from "../api/axiosConfig";

export interface RelationOption {
  id: number;
  label: string;
  parentId?: number;
}

export const relationSources: Record<string, string> = {
  provinciaId: "/Provincia/selecionar",
  municipioId: "/Municipio/selecionar",
  paisId: "/Pais/selecionar",
  comunidadeId: "/Comunidade/selecionar",
  estruturaIgrejaId: "/EstruturasIgreja/selecionar",
  tipoEstruturaId: "/TiposEstrutura",
  tipoPessoaId: "/TipoPessoa",
  funcaoId: "/Funco",
  generoId: "/Genero",
  estadoCivilId: "/EstadosCivi",
  formacaoAcademicaId: "/FormacaoAcademica",
  formacaoReligiosaId: "/FormacaoReligiosa",
  tipoContactoId: "/TiposContacto",
  templateId: "/TemplatesDocumento",
  tipoDocumentoId: "/TiposDocumentosAnexo",
  pessoaId: "/Pessoa/selecionar",
  assinantePrincipalId: "/AssinantesDocumento",
  assinanteAuxiliarId: "/AssinantesDocumento",
  utilizadorId: "/User/selecionar",
  profileId: "/Profile",
  parentId: "/Menu",
};

const asRelationOption = (fieldName: string, item: Record<string, unknown>): RelationOption => ({
  id: Number(item.id),
  label: String(fieldName === "municipioId"
    ? item.municipio1 ?? item.nome ?? `Município ${item.id}`
    : fieldName === "paisId"
    ? `${item.pais ?? item.nome ?? `País ${item.id}`}${item.nacionalidade ? ` - ${item.nacionalidade}` : ""}`
    : fieldName === "provinciaId"
    ? item.provincia1 ?? item.nome ?? `Província ${item.id}`
    : fieldName === "assinantePrincipalId" || fieldName === "assinanteAuxiliarId"
      ? `${item.tituloEclesiastico ? `${item.tituloEclesiastico} ` : ""}${item.nome}${item.cargo ? ` - ${item.cargo}` : ""}`
    : fieldName === "utilizadorId"
      ? String(item.name ?? item.nome ?? item.email ?? `Utilizador ${item.id}`)
      : fieldName === "profileId"
      ? String(item.name ?? item.nome ?? `Perfil ${item.id}`)
      : item.label ?? item.title ?? item.nome ?? item.name ?? item.descricao ?? `Registo ${item.id}`),
  parentId: fieldName === "estruturaIgrejaId" || fieldName === "pessoaId"
    ? Number(item.parentId ?? item.comunidadeId)
    : undefined,
});

export async function loadRelationOptions(fieldNames: string[]) {
  const relationshipFields = [...new Set(fieldNames.filter((fieldName) => relationSources[fieldName]))];
  const entries = await Promise.all(relationshipFields.map(async (fieldName) => {
    const { data } = await api.get<Record<string, unknown>[]>(relationSources[fieldName]);
    const options = data
      .filter((item) => Number(item.id) > 0 && item.isActivo !== false && item.isActive !== false && item.status !== 0)
      .map((item) => asRelationOption(fieldName, item))
      .sort((a, b) => a.label.localeCompare(b.label, "pt"));

    return [fieldName, options] as const;
  }));

  return Object.fromEntries(entries) as Record<string, RelationOption[]>;
}
