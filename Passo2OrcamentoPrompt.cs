using Microsoft.ML.Tokenizers;

namespace TokensEstudo;

// ============================================================
// PASSO 2 - ORCAMENTO DE UM PROMPT INTEIRO
// Profissional conta system prompt, pergunta e codigo
// antes de enviar, para saber se cabe no limite do modelo
// e quanto vai custar, em vez de descobrir pelo erro.
// ============================================================
public static class Passo2OrcamentoPrompt
{
    public static OrcamentoTokens Executar(TiktokenTokenizer tokenizer)
    {
        Console.WriteLine("=== Passo 2: Orcamento de tokens de um prompt ===");

        string systemPrompt = "Voce e um revisor de codigo C# experiente. Responda em portugues, de forma direta.";
        string perguntaUsuario = "Revise este codigo procurando bugs e classifique cada um como alto, medio ou baixo.";
        string codigoParaRevisar = "public static int Somar(int a, int b) => a + b;";

        int tokensSystem = ContarTokens(tokenizer, systemPrompt);
        int tokensPergunta = ContarTokens(tokenizer, perguntaUsuario);
        int tokensCodigo = ContarTokens(tokenizer, codigoParaRevisar);
        int tokensEntrada = tokensSystem + tokensPergunta + tokensCodigo;
        int tokensSaidaEstimados = 500;
        int totalEstimado = tokensEntrada + tokensSaidaEstimados;

        Console.WriteLine($"System prompt: {tokensSystem} tokens");
        Console.WriteLine($"Pergunta do usuario: {tokensPergunta} tokens");
        Console.WriteLine($"Codigo para revisar: {tokensCodigo} tokens");
        Console.WriteLine($"Total de entrada: {tokensEntrada} tokens");
        Console.WriteLine($"Saida estimada: {tokensSaidaEstimados} tokens");
        Console.WriteLine($"Total estimado: {totalEstimado} tokens");

        return new OrcamentoTokens(tokensEntrada, tokensSaidaEstimados, totalEstimado, codigoParaRevisar);
    }

    public static int ContarTokens(TiktokenTokenizer tokenizer, string texto)
        => tokenizer.EncodeToIds(texto).Count;
}