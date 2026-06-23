import { useEffect, useState } from "react";
import { Alert, Box, Paper, Typography } from "@mui/material";
import { AccountTreeOutlined, ChurchOutlined, PeopleOutline, TrendingUpOutlined } from "@mui/icons-material";
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from "recharts";
import { api } from "../../api/axiosConfig";
import { PageHeader } from "../../components/PageHeader/PageHeader";
import { useAuth } from "../../hooks/useAuth";

interface Stats { comunidades: number; pessoas: number; estruturas: number }

export function Dashboard() {
  const { user } = useAuth();
  const [stats, setStats] = useState<Stats>({ comunidades: 0, pessoas: 0, estruturas: 0 });
  const [apiWarning, setApiWarning] = useState(false);

  useEffect(() => {
    Promise.allSettled([api.get("/Comunidade"), api.get("/Pessoa"), api.get("/EstruturasIgreja")])
      .then(([communities, people, structures]) => {
        const count = (result: PromiseSettledResult<{ data: unknown }>) =>
          result.status === "fulfilled" && Array.isArray(result.value.data) ? result.value.data.length : 0;
        setStats({ comunidades: count(communities), pessoas: count(people), estruturas: count(structures) });
        setApiWarning([communities, people, structures].some((result) => result.status === "rejected"));
      });
  }, []);

  const cards = [
    { label: "Comunidades", value: stats.comunidades, icon: ChurchOutlined, color: "#176b5b", bg: "#e5f1ee" },
    { label: "Pessoas", value: stats.pessoas, icon: PeopleOutline, color: "#285f87", bg: "#e5edf3" },
    { label: "Estruturas", value: stats.estruturas, icon: AccountTreeOutlined, color: "#a26916", bg: "#f6eddd" },
    { label: "Registos ativos", value: stats.comunidades + stats.pessoas + stats.estruturas, icon: TrendingUpOutlined, color: "#8b4a57", bg: "#f4e8eb" },
  ];
  const chartData = cards.slice(0, 3).map((item) => ({ name: item.label, total: item.value }));

  return (
    <>
      <PageHeader title={`Olá, ${user?.nome.split(" ")[0] || "utilizador"}`} description="Resumo atual da organização e atividade cadastral." />
      {apiWarning && <Alert severity="warning" sx={{ mb: 2 }}>Alguns indicadores não puderam ser atualizados. Confirme se a API está em execução.</Alert>}
      <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", sm: "1fr 1fr", xl: "repeat(4, 1fr)" }, gap: 2, mb: 3 }}>
        {cards.map((card) => {
          const Icon = card.icon;
          return (
            <Paper key={card.label} variant="outlined" sx={{ p: 2.25 }}>
              <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                <Box><Typography color="text.secondary" fontSize={13}>{card.label}</Typography><Typography fontSize={30} fontWeight={750} sx={{ mt: 0.25 }}>{card.value.toLocaleString("pt-AO")}</Typography></Box>
                <Box sx={{ width: 44, height: 44, display: "grid", placeItems: "center", bgcolor: card.bg, color: card.color, borderRadius: 1 }}><Icon /></Box>
              </Box>
            </Paper>
          );
        })}
      </Box>
      <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", lg: "minmax(0, 1.5fr) minmax(280px, .7fr)" }, gap: 2 }}>
        <Paper variant="outlined" sx={{ p: 2.5, minHeight: 330 }}>
          <Typography variant="h3">Distribuição cadastral</Typography>
          <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>Comparativo dos principais módulos.</Typography>
          <ResponsiveContainer width="100%" height={245}>
            <BarChart data={chartData} margin={{ top: 10, right: 10, left: -20, bottom: 0 }}>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#e2e7e5" />
              <XAxis dataKey="name" tickLine={false} axisLine={false} />
              <YAxis allowDecimals={false} tickLine={false} axisLine={false} />
              <Tooltip cursor={{ fill: "#f3f5f4" }} />
              <Bar dataKey="total" fill="#176b5b" radius={[4, 4, 0, 0]} />
            </BarChart>
          </ResponsiveContainer>
        </Paper>
        <Paper variant="outlined" sx={{ p: 2.5 }}>
          <Typography variant="h3">Sessão atual</Typography>
          <Box sx={{ mt: 2.5, display: "grid", gap: 2 }}>
            <Box><Typography variant="caption" color="text.secondary">Perfil</Typography><Typography fontWeight={700}>{user?.role.replaceAll("_", " ")}</Typography></Box>
            <Box><Typography variant="caption" color="text.secondary">Email</Typography><Typography sx={{ overflowWrap: "anywhere" }}>{user?.email || "Não informado"}</Typography></Box>
            <Box><Typography variant="caption" color="text.secondary">Comunidade</Typography><Typography>{user?.comunidadeId ? `Nº ${user.comunidadeId}` : "Acesso global"}</Typography></Box>
          </Box>
        </Paper>
      </Box>
    </>
  );
}
