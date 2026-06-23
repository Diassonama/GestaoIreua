import { useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  Alert,
  Box,
  Button,
  IconButton,
  InputAdornment,
  Paper,
  TextField,
  Typography,
} from "@mui/material";
import { LockOutlined, VisibilityOffOutlined, VisibilityOutlined } from "@mui/icons-material";
import { useForm } from "react-hook-form";
import { Navigate, useLocation, useNavigate } from "react-router-dom";
import { z } from "zod";
import logo from "../../assets/ireua_logo.png";
import { getApiError } from "../../api/axiosConfig";
import { useAuth } from "../../hooks/useAuth";

const schema = z.object({
  userNameOrEmail: z.string().trim().min(1, "Informe o utilizador ou email."),
  password: z.string().min(1, "Informe a palavra-passe."),
});

type FormValues = z.infer<typeof schema>;

export function Login() {
  const { login, isAuthenticated } = useAuth();
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState("");
  const navigate = useNavigate();
  const location = useLocation();
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<FormValues>({
    resolver: zodResolver(schema),
  });

  if (isAuthenticated) return <Navigate to="/dashboard" replace />;

  const submit = async (values: FormValues) => {
    setError("");
    try {
      await login(values);
      const destination = (location.state as { from?: string } | null)?.from || "/dashboard";
      navigate(destination, { replace: true });
    } catch (requestError) {
      setError(getApiError(requestError));
    }
  };

  return (
    <Paper variant="outlined" sx={{ width: "100%", maxWidth: 430, p: { xs: 3, sm: 4 }, boxShadow: "0 20px 55px rgba(23,40,34,.12)" }}>
      <Box sx={{ display: "flex", alignItems: "center", gap: 2, mb: 3.5 }}>
        <Box component="img" src={logo} alt="IREUA" sx={{ width: 66, height: 72, objectFit: "contain" }} />
        <Box>
          <Typography component="h1" fontFamily="Georgia, serif" fontSize={28} fontWeight={700} color="primary.dark">I.R.E.U.A</Typography>
          <Typography color="text.secondary">Sistema integrado de gestão</Typography>
        </Box>
      </Box>
      <Typography variant="h2">Iniciar sessão</Typography>
      <Typography color="text.secondary" sx={{ mt: 0.75, mb: 3 }}>Utilize as suas credenciais institucionais.</Typography>
      {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
      <Box component="form" onSubmit={handleSubmit(submit)} noValidate>
        <TextField
          label="Utilizador ou email"
          autoComplete="username"
          fullWidth
          autoFocus
          error={Boolean(errors.userNameOrEmail)}
          helperText={errors.userNameOrEmail?.message}
          {...register("userNameOrEmail")}
          sx={{ mb: 2 }}
        />
        <TextField
          label="Palavra-passe"
          type={showPassword ? "text" : "password"}
          autoComplete="current-password"
          fullWidth
          error={Boolean(errors.password)}
          helperText={errors.password?.message}
          {...register("password")}
          slotProps={{
            input: {
              endAdornment: (
                <InputAdornment position="end">
                  <IconButton aria-label="Mostrar palavra-passe" onClick={() => setShowPassword((value) => !value)} edge="end">
                    {showPassword ? <VisibilityOffOutlined /> : <VisibilityOutlined />}
                  </IconButton>
                </InputAdornment>
              ),
            },
          }}
        />
        <Button type="submit" fullWidth variant="contained" size="large" startIcon={<LockOutlined />} disabled={isSubmitting} sx={{ mt: 3 }}>
          {isSubmitting ? "A autenticar..." : "Entrar"}
        </Button>
      </Box>
      <Typography variant="caption" color="text.secondary" display="block" textAlign="center" sx={{ mt: 3 }}>
        Acesso reservado a utilizadores autorizados
      </Typography>
    </Paper>
  );
}
