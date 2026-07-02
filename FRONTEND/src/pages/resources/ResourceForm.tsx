import { useEffect, useMemo, useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { Alert, Autocomplete, Box, Button, Divider, IconButton, MenuItem, Paper, TextField, Typography } from "@mui/material";
import {
  AddOutlined,
  ArrowBackOutlined,
  CloudUploadOutlined,
  DeleteOutline,
  PhotoCameraOutlined,
  SaveOutlined,
} from "@mui/icons-material";
import { Controller, useForm, useWatch } from "react-hook-form";
import { useNavigate, useParams } from "react-router-dom";
import { z } from "zod";
import { api, getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { resources } from "../../config/resources";
import { loadRelationOptions, relationSources, type RelationOption } from "../../config/relations";
import { resourceService } from "../../services/resourceService";
import { contactoService } from "../../services/contactoService";
import type { ResourceField, ResourceRecord } from "../../types/resource";
import type { TipoContacto } from "../../types/contacto";

const fieldSchema = (field: ResourceField) => {
  if (field.type === "file") {
    return z.any().optional();
  }
  if (field.type === "boolean") {
    return z.preprocess((value) => value === true || value === "true", z.boolean());
  }
  if (field.type === "number") {
    const number = z.coerce.number({ error: "Selecione uma opção válida." }).positive("Selecione uma opção válida.");
    return field.required
      ? number
      : z.preprocess((value) => value === "" || value === null ? undefined : value, number.optional());
  }
  const text = z.string();
  return field.required
    ? text.trim().min(1, `${field.label} é obrigatório.`)
    : z.preprocess((value) => value === null ? undefined : value, text.optional());
};

interface ProvinciaOption {
  id: number;
  provincia1?: string;
  status?: number;
}

interface MunicipioOption {
  id: number;
  provinciaId: number;
  municipio1?: string;
  status?: number;
}

interface ContactoFormulario {
  id?: number;
  tipoContactoId: number | "";
  valor: string;
  responsavelLider: string;
}

export function ResourceForm() {
  const { resourceKey = "", id } = useParams();
  const config = resources[resourceKey];
  const navigate = useNavigate();
  const [loadingRecord, setLoadingRecord] = useState(Boolean(id));
  const [error, setError] = useState("");
  const [provincias, setProvincias] = useState<ProvinciaOption[]>([]);
  const [municipios, setMunicipios] = useState<MunicipioOption[]>([]);
  const [provinciaId, setProvinciaId] = useState<number | "">("");
  const [loadingLocalidades, setLoadingLocalidades] = useState(false);
  const [relationOptions, setRelationOptions] = useState<Record<string, RelationOption[]>>({});
  const [loadingRelations, setLoadingRelations] = useState(false);
  const [tiposContacto, setTiposContacto] = useState<TipoContacto[]>([]);
  const [contactos, setContactos] = useState<ContactoFormulario[]>([]);
  const [contactosRemovidos, setContactosRemovidos] = useState<number[]>([]);
  const [fotoPessoa, setFotoPessoa] = useState<File | null>(null);
  const [fotoPreview, setFotoPreview] = useState<string>("");
  const [arquivoAnexo, setArquivoAnexo] = useState<File | null>(null);
  const [loadedRecord, setLoadedRecord] = useState<ResourceRecord | null>(null);
  const formFields = useMemo(() => config?.fields.filter((field) => field.form !== false) ?? [], [config]);
  const schema = useMemo(
    () => z.object(Object.fromEntries(formFields.map((field) => [field.name, fieldSchema(field)]))),
    [formFields],
  );
  const { control, clearErrors, handleSubmit, reset, setValue, formState: { errors, isSubmitting } } = useForm<ResourceRecord>({
    resolver: zodResolver(schema),
    defaultValues: Object.fromEntries(formFields.map((field) => [field.name, field.defaultValue ?? ""])),
  });
  const municipioId = useWatch({ control, name: "municipioId" });
  const comunidadeId = useWatch({ control, name: "comunidadeId" });
  const estruturaIgrejaId = useWatch({ control, name: "estruturaIgrejaId" });
  const pessoaId = useWatch({ control, name: "pessoaId" });
  const tipoPessoaId = useWatch({ control, name: "tipoPessoaId" });
  const formacaoAcademicaId = useWatch({ control, name: "formacaoAcademicaId" });
  const formacaoReligiosaId = useWatch({ control, name: "formacaoReligiosaId" });
  const anoInicioMinisterio = useWatch({ control, name: "anoInicioMinisterio" });
  const formularioComunidade = resourceKey === "comunidades";
  const formularioEstrutura = resourceKey === "estruturas";
  const formularioDocumento = resourceKey === "documentos";
  const formularioPessoa = resourceKey === "pessoas";
  const formularioComLocalidade = formularioComunidade || formularioEstrutura || formularioPessoa;
  const formularioComContactos = formularioComunidade || formularioEstrutura;
  const tipoPessoaSelecionado = relationOptions.tipoPessoaId?.find((option) => option.id === Number(tipoPessoaId));
  const pessoaEhServo = formularioPessoa && (tipoPessoaSelecionado?.label ?? "").toLocaleUpperCase("pt").includes("SERVO");
  const formacaoNaoInformada = (fieldName: "formacaoAcademicaId" | "formacaoReligiosaId", value: unknown) => {
    const option = relationOptions[fieldName]?.find((item) => item.id === Number(value));
    return !option || option.label.toLocaleUpperCase("pt") === "NÃO INFORMADO";
  };

  useEffect(() => {
    if (!formularioComLocalidade) return;

    setLoadingLocalidades(true);
    Promise.all([
      api.get<ProvinciaOption[]>("/Provincia/selecionar"),
      api.get<MunicipioOption[]>("/Municipio/selecionar"),
    ])
      .then(([provinciasResponse, municipiosResponse]) => {
        setProvincias(
          provinciasResponse.data
            .filter((provincia) => provincia.id > 0 && provincia.status !== 0)
            .sort((a, b) => (a.provincia1 ?? "").localeCompare(b.provincia1 ?? "", "pt")),
        );
        setMunicipios(
          municipiosResponse.data
            .filter((municipio) => municipio.id > 0 && municipio.status !== 0)
            .sort((a, b) => (a.municipio1 ?? "").localeCompare(b.municipio1 ?? "", "pt")),
        );
      })
      .catch((requestError) => setError(getApiError(requestError)))
      .finally(() => setLoadingLocalidades(false));
  }, [formularioComLocalidade]);

  useEffect(() => {
    const relationshipFields = formFields.map((field) => field.name).filter((fieldName) => relationSources[fieldName]);
    if (!relationshipFields.length) return;

    setLoadingRelations(true);
    loadRelationOptions(relationshipFields)
      .then(setRelationOptions)
      .catch((requestError) => setError(getApiError(requestError)))
      .finally(() => setLoadingRelations(false));
  }, [formFields]);

  useEffect(() => {
    if (!formularioComContactos) return;

    contactoService.getTipos()
      .then(setTiposContacto)
      .catch((requestError) => setError(getApiError(requestError)));

    if (id) {
      const carregarContactos = formularioComunidade
        ? contactoService.getByComunidade(Number(id))
        : contactoService.getByEstrutura(Number(id));

      carregarContactos
        .then((items) => setContactos(items.map((contacto) => ({
          id: contacto.id,
          tipoContactoId: contacto.tipoContactoId,
          valor: contacto.valor,
          responsavelLider: contacto.responsavelLider,
        }))))
        .catch((requestError) => setError(getApiError(requestError)));
    }
  }, [formularioComContactos, formularioComunidade, id]);

  useEffect(() => {
    if (!formularioComLocalidade || !municipioId || provinciaId || !municipios.length) return;
    const municipioAtual = municipios.find((municipio) => municipio.id === Number(municipioId));
    if (municipioAtual) setProvinciaId(municipioAtual.provinciaId);
  }, [formularioComLocalidade, municipioId, municipios, provinciaId]);

  useEffect(() => {
    if (!comunidadeId || !estruturaIgrejaId) return;
    const estruturaSelecionada = relationOptions.estruturaIgrejaId?.find(
      (option) => option.id === Number(estruturaIgrejaId),
    );
    if (estruturaSelecionada && estruturaSelecionada.parentId !== Number(comunidadeId)) {
      setValue("estruturaIgrejaId", "", { shouldValidate: true });
    }
  }, [comunidadeId, estruturaIgrejaId, relationOptions.estruturaIgrejaId, setValue]);

  useEffect(() => {
    if (!comunidadeId || !pessoaId) return;
    const pessoaSelecionada = relationOptions.pessoaId?.find((option) => option.id === Number(pessoaId));
    if (pessoaSelecionada && pessoaSelecionada.parentId !== Number(comunidadeId)) {
      setValue("pessoaId", "", { shouldValidate: true });
    }
  }, [comunidadeId, pessoaId, relationOptions.pessoaId, setValue]);

  useEffect(() => {
    if (!formularioDocumento || id) return;
    const origem = estruturaIgrejaId
      ? { endpoint: `/EstruturasIgreja/${Number(estruturaIgrejaId)}` }
      : comunidadeId
      ? { endpoint: `/Comunidade/${Number(comunidadeId)}` }
      : null;

    if (!origem) return;

    api.get<ResourceRecord>(origem.endpoint)
      .then(({ data }) => {
        if (typeof data.bairro === "string") {
          setValue("bairro", data.bairro, { shouldDirty: true, shouldValidate: true });
        }
        if (typeof data.rua === "string") {
          setValue("rua", data.rua, { shouldDirty: true });
        }
      })
      .catch((requestError) => setError(getApiError(requestError)));
  }, [comunidadeId, estruturaIgrejaId, formularioDocumento, id, setValue]);

  useEffect(() => {
    if (!config || !id) return;
    resourceService.getById(config, id)
      .then((record) => {
        setLoadedRecord(record);
        const normalizedRecord = Object.fromEntries(
          Object.entries(record).map(([key, value]) => {
            const field = formFields.find((item) => item.name === key);

            if (value === null && !field?.required) {
              return [key, ""];
            }

            return [key, field?.type === "number" && !field.required && value === null ? "" : value];
          }),
        );

        reset(normalizedRecord);
        if (resourceKey === "pessoas" && typeof record.fotoUrl === "string") {
          setFotoPreview(record.fotoUrl);
        }
      })
      .catch((requestError) => setError(getApiError(requestError)))
      .finally(() => setLoadingRecord(false));
  }, [config, id, reset]);

  if (!config) return <Alert severity="error">Módulo não configurado.</Alert>;
  if (loadingRecord) return <Loading label="A carregar o registo..." />;

  const onSubmit = async (values: ResourceRecord) => {
    setError("");
    try {
      if (resourceKey === "documentos" && !id) {
        navigate("/documentos/pagamento", {
          state: {
            emissao: values,
          },
        });
        return;
      }

      const contactoIncompleto = contactos.some(
        (contacto) => !contacto.tipoContactoId || !contacto.valor.trim() || !contacto.responsavelLider.trim(),
      );
      if (contactoIncompleto) {
        setError("Preencha todos os campos dos contactos adicionados.");
        return;
      }

      if (pessoaEhServo && (
        formacaoNaoInformada("formacaoAcademicaId", formacaoAcademicaId)
        || formacaoNaoInformada("formacaoReligiosaId", formacaoReligiosaId)
      )) {
        setError("Para Servo, informe a formação académica e a formação religiosa.");
        return;
      }

      if (pessoaEhServo) {
        const ano = Number(anoInicioMinisterio);
        const anoAtual = new Date().getFullYear();
        if (!ano || ano < 1900 || ano > anoAtual) {
          setError("Para Servo, informe um ano de início do ministério válido.");
          return;
        }
      }

      let arquivoUrl = typeof values.arquivoUrl === "string" ? values.arquivoUrl : "";
      if (resourceKey === "anexos-ministro") {
        if (!arquivoAnexo && !arquivoUrl) {
          setError("Selecione o documento para anexar.");
          return;
        }

        if (arquivoAnexo) {
          const formData = new FormData();
          formData.append("arquivo", arquivoAnexo);
          const uploadResponse = await api.post<{ arquivoUrl: string }>("/AnexosMinistro/upload", formData, {
            headers: { "Content-Type": "multipart/form-data" },
          });
          arquivoUrl = uploadResponse.data.arquivoUrl;
        }
      }

      const payload = Object.fromEntries(
        Object.entries(values)
          .filter(([key]) => {
            const field = formFields.find((item) => item.name === key);
            return field?.type !== "file";
          })
          .map(([key, value]) => {
            const field = formFields.find((item) => item.name === key);
            if (field?.type === "number" && !field.required && (value === "" || value === undefined)) {
              return [key, null];
            }

            return [key, value];
          }),
      );
      if (resourceKey === "anexos-ministro") {
        payload.arquivoUrl = arquivoUrl;
      }

      const resultado = id
        ? await resourceService.update(config, id, payload)
        : await resourceService.create(config, payload);

      if (resourceKey === "pessoas" && fotoPessoa) {
        const pessoaId = id ? Number(id) : Number((resultado as ResourceRecord | undefined)?.id);
        if (!pessoaId) {
          throw new Error("A pessoa foi guardada, mas a API não retornou o ID necessário para enviar a foto.");
        }

        const formData = new FormData();
        formData.append("foto", fotoPessoa);
        await api.post(`/Pessoa/${pessoaId}/foto`, formData, {
          headers: { "Content-Type": "multipart/form-data" },
        });
      }

      if (formularioComContactos && (contactos.length || contactosRemovidos.length)) {
        const ownerId = id
          ? Number(id)
          : Number((resultado as ResourceRecord | undefined)?.id);

        if (!ownerId) {
          throw new Error("O registo foi guardado, mas a API não retornou o ID necessário para associar os contactos.");
        }

        await Promise.all(contactos.map((contacto) => {
          const payload = {
            tipoContactoId: Number(contacto.tipoContactoId),
            valor: contacto.valor.trim(),
            responsavelLider: contacto.responsavelLider.trim(),
            ...(formularioComunidade ? { comunidadeId: ownerId } : { estruturaIgrejaId: ownerId }),
          };

          return contacto.id
            ? contactoService.update(contacto.id, payload)
            : contactoService.create(payload);
        }));

        await Promise.all(contactosRemovidos.map((contactoId) => contactoService.delete(contactoId)));
      }

      navigate(`/${config.key}`, { replace: true });
    } catch (requestError) {
      setError(getApiError(requestError));
    }
  };

  return (
    <>
      <PageHeader
        title={id
          ? `Editar ${config.singular.toLocaleLowerCase("pt")}`
          : config.createTitle ?? `Nova ${config.singular.toLocaleLowerCase("pt")}`}
        description="Preencha os campos abaixo e confirme para guardar."
      />
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 900 }}>
        <Box component="form" onSubmit={handleSubmit(onSubmit)} noValidate>
          <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", md: "1fr 1fr" }, gap: 2.5 }}>
            {formFields.map((field) => field.type === "file" ? (
              <Box key={field.name} sx={{ gridColumn: { xs: "auto", md: "1 / -1" }, display: "flex", alignItems: "center", gap: 2, p: 2, border: 1, borderColor: "divider", borderRadius: 1, bgcolor: "background.default" }}>
                {field.name === "fotoUpload" ? (
                  <>
                <Box sx={{ width: 86, height: 86, borderRadius: 1, bgcolor: "white", border: 1, borderColor: "divider", overflow: "hidden", display: "grid", placeItems: "center" }}>
                  {fotoPreview ? <Box component="img" src={fotoPreview} alt="Foto da pessoa" sx={{ width: "100%", height: "100%", objectFit: "cover" }} /> : <PhotoCameraOutlined color="action" />}
                </Box>
                <Box sx={{ minWidth: 0 }}>
                  <Typography variant="h3">{field.label}</Typography>
                  <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>JPG, PNG ou WEBP até 5 MB.</Typography>
                  <Button component="label" variant="outlined" startIcon={<PhotoCameraOutlined />}>
                    Selecionar foto
                    <input
                      hidden
                      type="file"
                      accept="image/png,image/jpeg,image/webp"
                      onChange={(event) => {
                        const file = event.target.files?.[0] ?? null;
                        setFotoPessoa(file);
                        setFotoPreview(file ? URL.createObjectURL(file) : "");
                      }}
                    />
                  </Button>
                </Box>
                  </>
                ) : (
                  <>
                    <Box sx={{ width: 86, height: 86, borderRadius: 1, bgcolor: "white", border: 1, borderColor: "divider", display: "grid", placeItems: "center" }}>
                      <CloudUploadOutlined color="action" />
                    </Box>
                    <Box sx={{ minWidth: 0 }}>
                      <Typography variant="h3">{field.label}</Typography>
                      <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                        PDF, Word, JPG, PNG ou WEBP até 10 MB.
                      </Typography>
                      {arquivoAnexo && (
                        <Typography variant="body2" fontWeight={700} sx={{ mb: 1 }}>
                          {arquivoAnexo.name}
                        </Typography>
                      )}
                      <Button component="label" variant="outlined" startIcon={<CloudUploadOutlined />}>
                        Selecionar documento
                        <input
                          hidden
                          type="file"
                          accept=".pdf,.doc,.docx,image/png,image/jpeg,image/webp"
                          onChange={(event) => setArquivoAnexo(event.target.files?.[0] ?? null)}
                        />
                      </Button>
                    </Box>
                  </>
                )}
              </Box>
            ) : field.name === "municipioId" && formularioComLocalidade ? (
              <Box key={`localidade-${resourceKey}`} sx={{ display: "contents" }}>
                <TextField
                  select
                  label="Província"
                  value={provinciaId}
                  onChange={(event) => {
                    const novaProvinciaId = Number(event.target.value);
                    setProvinciaId(novaProvinciaId);

                    const municipioAtual = municipios.find((municipio) => municipio.id === Number(municipioId));
                    if (municipioAtual?.provinciaId !== novaProvinciaId) {
                      setValue("municipioId", "", { shouldValidate: true });
                    }
                  }}
                  required
                  disabled={loadingLocalidades}
                  helperText={loadingLocalidades ? "A carregar províncias..." : undefined}
                  fullWidth
                >
                  {provincias.map((provincia) => (
                    <MenuItem key={provincia.id} value={provincia.id}>
                      {provincia.provincia1 ?? `Província ${provincia.id}`}
                    </MenuItem>
                  ))}
                </TextField>

                <Controller
                  name="municipioId"
                  control={control}
                  render={({ field: input }) => (
                    <TextField
                      {...input}
                      select
                      value={input.value ?? ""}
                      onChange={(event) => {
                        const value = Number(event.target.value);
                        setValue("municipioId", value, { shouldDirty: true, shouldValidate: true });
                        if (value > 0) clearErrors("municipioId");
                      }}
                      label="Município"
                      required
                      disabled={!provinciaId || loadingLocalidades}
                      error={Boolean(errors.municipioId)}
                      helperText={
                        errors.municipioId?.message as string | undefined
                          ?? (!provinciaId ? "Selecione primeiro a província." : undefined)
                      }
                      fullWidth
                    >
                      {municipios
                        .filter((municipio) => municipio.provinciaId === provinciaId)
                        .map((municipio) => (
                          <MenuItem key={municipio.id} value={municipio.id}>
                            {municipio.municipio1 ?? `Município ${municipio.id}`}
                          </MenuItem>
                        ))}
                    </TextField>
                  )}
                />
              </Box>
            ) : field.type === "boolean" ? (
              <Controller
                key={field.name}
                name={field.name}
                control={control}
                render={({ field: input }) => (
                  <TextField
                    {...input}
                    select
                    value={String(input.value ?? "false")}
                    onChange={(event) => input.onChange(event.target.value === "true")}
                    label={field.label}
                    required={field.required}
                    error={Boolean(errors[field.name])}
                    helperText={errors[field.name]?.message as string | undefined}
                    fullWidth
                  >
                    <MenuItem value="true">Sim</MenuItem>
                    <MenuItem value="false">Não</MenuItem>
                  </TextField>
                )}
              />
            ) : relationSources[field.name] ? (
              <Controller
                key={field.name}
                name={field.name}
                control={control}
                render={({ field: input }) => {
                  const filterByComunidade = field.name === "estruturaIgrejaId" || field.name === "pessoaId";
                  const options = (relationOptions[field.name] ?? []).filter((option) =>
                    !filterByComunidade || !comunidadeId || option.parentId === Number(comunidadeId)
                  );
                  const required = field.required
                    || (pessoaEhServo && (field.name === "formacaoAcademicaId" || field.name === "formacaoReligiosaId"));

                  if (resourceKey === "anexos-ministro" && field.name === "pessoaId") {
                    const selectedOption = options.find((option) => option.id === Number(input.value)) ?? null;

                    return (
                      <Autocomplete
                        options={options}
                        value={selectedOption}
                        onChange={(_, option) => input.onChange(option?.id ?? "")}
                        getOptionLabel={(option) => option.label}
                        isOptionEqualToValue={(option, value) => option.id === value.id}
                        loading={loadingRelations}
                        noOptionsText="Nenhuma pessoa encontrada"
                        renderInput={(params) => (
                          <TextField
                            {...params}
                            label={field.label}
                            required={required}
                            error={Boolean(errors[field.name])}
                            helperText={errors[field.name]?.message as string | undefined}
                            fullWidth
                          />
                        )}
                      />
                    );
                  }

                  return (
                    <TextField
                      {...input}
                      select
                      value={input.value ?? ""}
                      onChange={(event) => input.onChange(event.target.value === "" ? null : Number(event.target.value))}
                      label={field.label}
                      required={required}
                      disabled={
                        loadingRelations
                        || (filterByComunidade && !comunidadeId)
                        || (formularioDocumento && Boolean(id) && field.name === "templateId")
                      }
                      error={Boolean(errors[field.name])}
                      helperText={errors[field.name]?.message as string | undefined
                        ?? (pessoaEhServo && (field.name === "formacaoAcademicaId" || field.name === "formacaoReligiosaId")
                          ? "Obrigatório para Servo."
                          : undefined)
                        ?? (filterByComunidade && !comunidadeId ? "Selecione primeiro a comunidade." : undefined)}
                      fullWidth
                    >
                      {!required && <MenuItem value="">Nenhuma</MenuItem>}
                      {options.map((option) => (
                        <MenuItem key={option.id} value={option.id}>{option.label}</MenuItem>
                      ))}
                    </TextField>
                  );
                }}
              />
            ) : (
              <Controller
                key={field.name}
                name={field.name}
                control={control}
                render={({ field: input }) => (
                  <TextField
                    {...input}
                    value={input.value ?? ""}
                    onChange={(event) => input.onChange(field.type === "number" && event.target.value !== "" ? Number(event.target.value) : event.target.value)}
                    type={field.type || "text"}
                    label={field.label}
                    required={field.required || (pessoaEhServo && field.name === "anoInicioMinisterio")}
                    multiline={field.multiline}
                    rows={field.rows}
                    error={Boolean(errors[field.name])}
                    helperText={errors[field.name]?.message as string | undefined
                      ?? (pessoaEhServo && field.name === "anoInicioMinisterio" ? "Obrigatório para Servo." : undefined)}
                    fullWidth
                    slotProps={field.type === "date" ? { inputLabel: { shrink: true } } : undefined}
                  />
                )}
              />
            ))}
          </Box>
          {formularioComContactos && (
            <Box sx={{ mt: 4 }}>
              <Divider sx={{ mb: 3 }} />
              <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", gap: 2, mb: 2 }}>
                <Box>
                  <Typography variant="h3">
                    {formularioComunidade ? "Contactos da comunidade" : "Contactos da estrutura"}
                  </Typography>
                  <Typography variant="body2" color="text.secondary">
                    Adicione telefone, email ou outros meios de contacto.
                  </Typography>
                </Box>
                <Button
                  variant="outlined"
                  startIcon={<AddOutlined />}
                  onClick={() => setContactos((items) => [
                    ...items,
                    { tipoContactoId: "", valor: "", responsavelLider: "" },
                  ])}
                >
                  Adicionar contacto
                </Button>
              </Box>

              {contactos.length ? (
                <Box sx={{ display: "grid", gap: 2 }}>
                  {contactos.map((contacto, index) => (
                    <Box
                      key={contacto.id ?? `novo-${index}`}
                      sx={{
                        display: "grid",
                        gridTemplateColumns: { xs: "1fr", md: "200px 1fr 1fr auto" },
                        gap: 2,
                        alignItems: "start",
                        p: 2,
                        bgcolor: "background.default",
                        border: 1,
                        borderColor: "divider",
                        borderRadius: 1,
                      }}
                    >
                      <TextField
                        select
                        label="Tipo"
                        value={contacto.tipoContactoId}
                        onChange={(event) => setContactos((items) => items.map((item, itemIndex) =>
                          itemIndex === index ? { ...item, tipoContactoId: Number(event.target.value) } : item
                        ))}
                        required
                        fullWidth
                      >
                        {tiposContacto.map((tipo) => (
                          <MenuItem key={tipo.id} value={tipo.id}>{tipo.nome}</MenuItem>
                        ))}
                      </TextField>
                      <TextField
                        label="Contacto"
                        value={contacto.valor}
                        onChange={(event) => setContactos((items) => items.map((item, itemIndex) =>
                          itemIndex === index ? { ...item, valor: event.target.value } : item
                        ))}
                        placeholder="Ex.: +244 923 000 000"
                        required
                        fullWidth
                      />
                      <TextField
                        label="Responsável"
                        value={contacto.responsavelLider}
                        onChange={(event) => setContactos((items) => items.map((item, itemIndex) =>
                          itemIndex === index ? { ...item, responsavelLider: event.target.value } : item
                        ))}
                        required
                        fullWidth
                      />
                      <IconButton
                        color="error"
                        aria-label="Remover contacto"
                        onClick={() => {
                          if (contacto.id) {
                            setContactosRemovidos((items) => [...items, contacto.id!]);
                          }
                          setContactos((items) => items.filter((_, itemIndex) => itemIndex !== index));
                        }}
                      >
                        <DeleteOutline />
                      </IconButton>
                    </Box>
                  ))}
                </Box>
              ) : (
                <Typography variant="body2" color="text.secondary">
                  Nenhum contacto adicionado.
                </Typography>
              )}
            </Box>
          )}
          <Box sx={{ display: "flex", justifyContent: "flex-end", gap: 1.5, mt: 3 }}>
            <Button startIcon={<ArrowBackOutlined />} onClick={() => navigate(-1)}>Cancelar</Button>
            <Button type="submit" variant="contained" startIcon={<SaveOutlined />} disabled={isSubmitting}>
              {isSubmitting ? "A guardar..." : config.submitLabel ?? "Guardar"}
            </Button>
          </Box>
        </Box>
      </Paper>
    </>
  );
}
