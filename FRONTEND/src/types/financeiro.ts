export interface ResumoCaixa {
  data: string;
  totalCotas: number;
  totalTaxasDocumentais: number;
  totalCaixa: number;
  quantidadeMovimentos: number;
  dividaVencida: number;
  quantidadeCotasVencidas: number;
}

export interface MovimentoFinanceiro {
  transacaoId: number;
  comunidadeId: number;
  comunidadeNome: string;
  tipoTransacao: string;
  valor: number;
  dataRegisto: string;
  descricao: string;
  operadorNome: string;
  formaPagamento: string;
}

export interface MovimentosResultado {
  registos: MovimentoFinanceiro[];
  totalRegistos: number;
  pagina: number;
  tamanhoPagina: number;
}

export interface CotaFinanceira {
  id: number;
  comunidadeId: number;
  comunidadeNome: string;
  mes: number;
  ano: number;
  valorObrigatorio: number;
  valorPago: number;
  saldoEmDivida: number;
  dataVencimento: string;
  statusPagamento: string;
  numeroFatura?: string;
  numeroRecibo?: string;
  dataPagamento?: string;
  vencida: boolean;
}

export const moeda = (valor: number) =>
  Number(valor || 0).toLocaleString("pt-AO", { style: "currency", currency: "AOA" });

export const nomeMes = (mes: number) => {
  if (mes < 1 || mes > 12) return String(mes);
  const data = new Date(2026, mes - 1, 1);
  const nome = data.toLocaleDateString("pt-AO", { month: "long" });
  return nome.charAt(0).toLocaleUpperCase("pt-AO") + nome.slice(1);
};

export const dataLocal = (valor: string) =>
  new Date(valor.endsWith("Z") ? valor : `${valor}Z`)
    .toLocaleString("pt-AO", { dateStyle: "short", timeStyle: "short" });

export const hojeLocalISO = () => {
  const data = new Date();
  const ano = data.getFullYear();
  const mes = String(data.getMonth() + 1).padStart(2, "0");
  const dia = String(data.getDate()).padStart(2, "0");
  return `${ano}-${mes}-${dia}`;
};
