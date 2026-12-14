using Microsoft.ML.Tokenizers;

namespace TokensEstudo;

// ============================================================
// PASSO 3 - CONTEXT WINDOW
// Entrada e saida dividem o mesmo limite de tokens.
// Limite pratico do Ollama por padrao: 4096 tokens.
// Codigo grande nao cabe inteiro, precisa dividir.
// ============================================================
public static class Passo3ContextWindow
{
    public static void Executar(TiktokenTokenizer tokenizer, OrcamentoTokens orcamento)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 3: Context window ===");

        int limiteContexto = 4096;
        double percentualUsado = (double)orcamento.TotalEstimado / limiteContexto * 100;

        Console.WriteLine($"Limite pratico do Ollama (num_ctx padrao): {limiteContexto} tokens");
        Console.WriteLine($"Uso estimado: {orcamento.TotalEstimado} tokens ({percentualUsado:F1}%)");
        Console.WriteLine(orcamento.TotalEstimado <= limiteContexto ? "Cabe no contexto." : "NAO cabe no contexto.");

        string codigoGrande = string.Concat(Enumerable.Repeat(orcamento.CodigoParaRevisar + "\n", 500));
        int tokensCodigoGrande = Passo2OrcamentoPrompt.ContarTokens(tokenizer, codigoGrande);

        Console.WriteLine($"Codigo repetido 500 vezes: {tokensCodigoGrande} tokens");
        Console.WriteLine(tokensCodigoGrande <= limiteContexto
            ? "Codigo grande cabe."
            : "Codigo grande NAO cabe, precisa dividir em pedacos (chunking).");
    }
}