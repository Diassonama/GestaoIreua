import { Box, CircularProgress, Typography } from "@mui/material";

export function Loading({ label = "A carregar dados..." }: { label?: string }) {
  return (
    <Box sx={{ minHeight: 220, display: "grid", placeItems: "center" }}>
      <Box sx={{ textAlign: "center" }}>
        <CircularProgress size={30} />
        <Typography color="text.secondary" sx={{ mt: 1.5 }}>
          {label}
        </Typography>
      </Box>
    </Box>
  );
}
