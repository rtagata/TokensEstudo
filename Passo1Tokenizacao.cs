using Microsoft.ML.Tokenizers;

namespace TokensEstudo;

// ============================================================
// PASSO 1 - O QUE E TOKEN
// O LLM le pedacos de texto, nao letras nem palavras
// inteiras. Portugues, codigo e numeros gastam tokens
// de formas diferentes.
// ============================================================
public static class Passo1Tokenizacao
{
    public static void Executar(TiktokenTokenizer tokenizer)
    {
        Console.WriteLine("=== Passo 1: Tokenizacao ===");

        string[] textos =
        [
            "Olá, Rafael!",
            "Hello, Rafael!",
            "desenvolvimento de software",
            "public static int Somar(int a, int b) => a + b;",
            "1234567890"
        ];

        foreach (var texto in textos)
        {
            var ids = tokenizer.EncodeToIds(texto);
            Console.WriteLine($"Texto: {texto}");
            Console.WriteLine($"Caracteres: {texto.Length} | Tokens: {ids.Count}");
            Console.WriteLine($"IDs: {string.Join(", ", ids)}");
            Console.WriteLine();
        }
    }
}