namespace TokensEstudo;

// Numeros do orcamento de um prompt, calculados no Passo 2
// e reutilizados nos Passos 3, 4 e 5.
public sealed record OrcamentoTokens(
    int TokensEntrada,
    int TokensSaidaEstimados,
    int TotalEstimado,
    string CodigoParaRevisar);