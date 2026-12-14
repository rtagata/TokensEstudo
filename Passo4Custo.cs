namespace TokensEstudo;

// ============================================================
// PASSO 4 - CUSTO, ENTRADA CONTRA SAIDA
// Token de saida custa mais que token de entrada.
// Uma chamada e fracao de centavo, escala e que custa.
// No Ollama local, custo zero. Precos aqui sao de exemplo.
// ============================================================
public static class Passo4Custo
{
    public static void Executar(OrcamentoTokens orcamento)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 4: Custo estimado (precos de exemplo) ===");

        decimal precoEntradaPorMilhao = 2.50m;
        decimal precoSaidaPorMilhao = 10.00m;

        decimal custoEntrada = orcamento.TokensEntrada / 1_000_000m * precoEntradaPorMilhao;
        decimal custoSaida = orcamento.TokensSaidaEstimados / 1_000_000m * precoSaidaPorMilhao;
        decimal custoTotal = custoEntrada + custoSaida;

        Console.WriteLine($"Custo de entrada: US$ {custoEntrada:F6}");
        Console.WriteLine($"Custo de saida: US$ {custoSaida:F6}");
        Console.WriteLine($"Custo total por chamada: US$ {custoTotal:F6}");
        Console.WriteLine($"Custo de 1.000 chamadas: US$ {custoTotal * 1000:F2}");
        Console.WriteLine($"Custo de 10.000 chamadas: US$ {custoTotal * 10000:F2}");
        Console.WriteLine("Custo local no Ollama: US$ 0, so seu computador e seu tempo.");
    }
}