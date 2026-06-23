import { useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Checkbox,
  FormControlLabel,
  MenuItem,
  Paper,
  TextField,
  Typography,
} from "@mui/material";
import { SaveOutlined, SelectAllOutlined } from "@mui/icons-material";
import { api, getApiError } from "../../api/axiosConfig";
import { Loading } from "../../components/Loading/Loading";
import { PageHeader } from "../../components/PageHeader/PageHeader";

interface MenuSistema {
  id: number;
  title: string;
  route?: string;
  order: number;
  isActive: boolean;
}

interface ProfileSistema {
  id: number;
  name: string;
  description?: string;
}

interface ProfileMenus {
  profileId: number;
  profileName: string;
  description?: string;
  menuIds: number[];
}

export function PermissoesPerfil() {
  const [menus, setMenus] = useState<MenuSistema[]>([]);
  const [profiles, setProfiles] = useState<ProfileSistema[]>([]);
  const [profileId, setProfileId] = useState<number | "">("");
  const [menuIds, setMenuIds] = useState<number[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  useEffect(() => {
    Promise.all([
      api.get<MenuSistema[]>("/Menu"),
      api.get<ProfileSistema[]>("/Profile"),
    ])
      .then(([menusResponse, profilesResponse]) => {
        setMenus(
          menusResponse.data
            .filter((menu) => menu.id > 0 && menu.isActive !== false)
            .sort((a, b) => a.order - b.order || a.title.localeCompare(b.title, "pt")),
        );
        setProfiles(
          profilesResponse.data
            .filter((profile) => profile.id > 0)
            .sort((a, b) => a.name.localeCompare(b.name, "pt")),
        );
      })
      .catch((requestError) => setError(getApiError(requestError)))
      .finally(() => setLoading(false));
  }, []);

  useEffect(() => {
    if (!profileId) {
      setMenuIds([]);
      return;
    }

    setError("");
    api.get<ProfileMenus>(`/ProfileMenus/${profileId}`)
      .then((response) => setMenuIds(response.data.menuIds))
      .catch((requestError) => setError(getApiError(requestError)));
  }, [profileId]);

  const selectedProfile = useMemo(
    () => profiles.find((profile) => profile.id === Number(profileId)),
    [profiles, profileId],
  );

  if (loading) return <Loading label="A carregar permissões..." />;

  const toggleMenu = (menuId: number) => {
    setMenuIds((current) =>
      current.includes(menuId)
        ? current.filter((item) => item !== menuId)
        : [...current, menuId],
    );
  };

  const selecionarTodos = () => setMenuIds(menus.map((menu) => menu.id));
  const limparTodos = () => setMenuIds([]);

  const guardar = async () => {
    if (!profileId) {
      setError("Selecione um perfil para configurar as permissões.");
      return;
    }

    setSaving(true);
    setError("");
    setSuccess("");

    try {
      await api.put(`/ProfileMenus/${profileId}`, { menuIds });
      setSuccess("Permissões guardadas com sucesso.");
    } catch (requestError) {
      setError(getApiError(requestError));
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <PageHeader
        title="Permissões"
        description="Defina quais menus cada perfil pode acessar."
      />

      {error && <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError("")}>{error}</Alert>}
      {success && <Alert severity="success" sx={{ mb: 2 }} onClose={() => setSuccess("")}>{success}</Alert>}

      <Paper variant="outlined" sx={{ p: { xs: 2, md: 3 }, maxWidth: 980 }}>
        <Box sx={{ display: "grid", gap: 3 }}>
          <TextField
            select
            label="Perfil"
            value={profileId}
            onChange={(event) => setProfileId(Number(event.target.value))}
            required
            sx={{ maxWidth: 420 }}
          >
            {profiles.map((profile) => (
              <MenuItem key={profile.id} value={profile.id}>{profile.name}</MenuItem>
            ))}
          </TextField>

          {selectedProfile?.description && (
            <Typography variant="body2" color="text.secondary">
              {selectedProfile.description}
            </Typography>
          )}

          <Box sx={{ display: "flex", gap: 1.5, flexWrap: "wrap" }}>
            <Button variant="outlined" startIcon={<SelectAllOutlined />} onClick={selecionarTodos} disabled={!profileId}>
              Marcar todos
            </Button>
            <Button variant="outlined" onClick={limparTodos} disabled={!profileId}>
              Limpar seleção
            </Button>
          </Box>

          <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", md: "1fr 1fr" }, gap: 1 }}>
            {menus.map((menu) => (
              <FormControlLabel
                key={menu.id}
                control={
                  <Checkbox
                    checked={menuIds.includes(menu.id)}
                    onChange={() => toggleMenu(menu.id)}
                    disabled={!profileId}
                  />
                }
                label={
                  <Box>
                    <Typography variant="body1" fontWeight={700}>{menu.title}</Typography>
                    {menu.route && <Typography variant="caption" color="text.secondary">{menu.route}</Typography>}
                  </Box>
                }
                sx={{
                  m: 0,
                  p: 1,
                  border: 1,
                  borderColor: "divider",
                  borderRadius: 1,
                  alignItems: "flex-start",
                }}
              />
            ))}
          </Box>

          <Box sx={{ display: "flex", justifyContent: "flex-end" }}>
            <Button
              variant="contained"
              startIcon={<SaveOutlined />}
              onClick={guardar}
              disabled={saving || !profileId}
            >
              {saving ? "A guardar..." : "Guardar permissões"}
            </Button>
          </Box>
        </Box>
      </Paper>
    </>
  );
}
