using Microsoft.ML.Tokenizers;

namespace TokensEstudo;

// ============================================================
// PASSO 5 - ESTRATEGIAS PARA NAO ESTOURAR O CONTEXTO
// Chunking divide texto grande em pedacos com limite de
// tokens. Historico antigo se resume ou descarta, nao se
// manda a conversa inteira de novo toda vez.
// ============================================================
public static class Passo5Estrategias
{
    public static void Executar(TiktokenTokenizer tokenizer, OrcamentoTokens orcamento)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 5: Estrategias, chunking ===");

        string codigoGrande = string.Concat(Enumerable.Repeat(orcamento.CodigoParaRevisar + "\n", 500));
        int limiteChunk = 1000;
        var linhas = codigoGrande.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var chunks = new List<string>();
        string chunkAtual = "";

        foreach (var linha in linhas)
        {
            string candidato = chunkAtual + linha + "\n";
            if (Passo2OrcamentoPrompt.ContarTokens(tokenizer, candidato) > limiteChunk && chunkAtual.Length > 0)
            {
                chunks.Add(chunkAtual);
                chunkAtual = linha + "\n";
            }
            else
            {
                chunkAtual = candidato;
            }
        }

        if (chunkAtual.Length > 0)
            chunks.Add(chunkAtual);

        Console.WriteLine($"Codigo grande dividido em {chunks.Count} pedacos de ate {limiteChunk} tokens:");
        for (int i = 0; i < chunks.Count; i++)
        {
            Console.WriteLine($"Pedaco {i + 1}: {Passo2OrcamentoPrompt.ContarTokens(tokenizer, chunks[i])} tokens");
        }

        Console.WriteLine();
        Console.WriteLine("=== Passo 5: Estrategias, historico ===");

        string[] historico =
        [
            "Usuario: Oi, preciso revisar um codigo.",
            "Assistente: Claro, pode mandar o codigo.",
            "Usuario: E o metodo Somar, esta correto?",
            "Assistente: Sim, mas falta validar o limite dos numeros.",
            "Usuario: E o metodo Dividir, esta correto?",
            "Assistente: Falta barrar divisao por zero."
        ];

        var historicoRecente = historico.TakeLast(3).ToArray();

        Console.WriteLine($"Historico original: {historico.Length} mensagens, {historico.Sum(t => Passo2OrcamentoPrompt.ContarTokens(tokenizer, t))} tokens");
        Console.WriteLine($"Historico recente: {historicoRecente.Length} mensagens, {historicoRecente.Sum(t => Passo2OrcamentoPrompt.ContarTokens(tokenizer, t))} tokens");
        Console.WriteLine("Mensagens antigas: resumir ou descartar, nao mandar tudo de novo.");
    }
}