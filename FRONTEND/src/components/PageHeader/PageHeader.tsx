import { Box, Button, Typography } from "@mui/material";
import { AddOutlined } from "@mui/icons-material";

interface Props {
  title: string;
  description?: string;
  onCreate?: () => void;
  createLabel?: string;
}

export function PageHeader({ title, description, onCreate, createLabel = "Novo registo" }: Props) {
  return (
    <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "flex-start", gap: 2, mb: 3 }}>
      <Box>
        <Typography variant="h1">{title}</Typography>
        {description && <Typography color="text.secondary" sx={{ mt: 0.5 }}>{description}</Typography>}
      </Box>
      {onCreate && (
        <Button variant="contained" startIcon={<AddOutlined />} onClick={onCreate}>
          {createLabel}
        </Button>
      )}
    </Box>
  );
}
