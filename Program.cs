using Microsoft.ML.Tokenizers;

var tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o");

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

Console.WriteLine("=== Orcamento de tokens de um prompt ===");

string systemPrompt = "Voce e um revisor de codigo C# experiente. Responda em portugues, de forma direta.";
string perguntaUsuario = "Revise este codigo procurando bugs e classifique cada um como alto, medio ou baixo.";
string codigoParaRevisar = "public static int Somar(int a, int b) => a + b;";

int tokensSystem = ContarTokens(systemPrompt);
int tokensPergunta = ContarTokens(perguntaUsuario);
int tokensCodigo = ContarTokens(codigoParaRevisar);
int tokensEntrada = tokensSystem + tokensPergunta + tokensCodigo;
int tokensSaidaEstimados = 500;
int totalEstimado = tokensEntrada + tokensSaidaEstimados;

Console.WriteLine($"System prompt: {tokensSystem} tokens");
Console.WriteLine($"Pergunta do usuario: {tokensPergunta} tokens");
Console.WriteLine($"Codigo para revisar: {tokensCodigo} tokens");
Console.WriteLine($"Total de entrada: {tokensEntrada} tokens");
Console.WriteLine($"Saida estimada: {tokensSaidaEstimados} tokens");
Console.WriteLine($"Total estimado: {totalEstimado} tokens");

Console.WriteLine();
Console.WriteLine("=== Context window ===");

int limiteContexto = 4096;
double percentualUsado = (double)totalEstimado / limiteContexto * 100;

Console.WriteLine($"Limite pratico do Ollama (num_ctx padrao): {limiteContexto} tokens");
Console.WriteLine($"Uso estimado: {totalEstimado} tokens ({percentualUsado:F1}%)");
Console.WriteLine(totalEstimado <= limiteContexto ? "Cabe no contexto." : "NAO cabe no contexto.");

string codigoGrande = string.Concat(Enumerable.Repeat(codigoParaRevisar + "\n", 500));
int tokensCodigoGrande = ContarTokens(codigoGrande);

Console.WriteLine($"Codigo repetido 500 vezes: {tokensCodigoGrande} tokens");
Console.WriteLine(tokensCodigoGrande <= limiteContexto
    ? "Codigo grande cabe."
    : "Codigo grande NAO cabe, precisa dividir em pedacos (chunking).");

Console.WriteLine();
Console.WriteLine("=== Custo estimado (precos de exemplo) ===");

decimal precoEntradaPorMilhao = 2.50m;
decimal precoSaidaPorMilhao = 10.00m;

decimal custoEntrada = tokensEntrada / 1_000_000m * precoEntradaPorMilhao;
decimal custoSaida = tokensSaidaEstimados / 1_000_000m * precoSaidaPorMilhao;
decimal custoTotal = custoEntrada + custoSaida;

Console.WriteLine($"Custo de entrada: US$ {custoEntrada:F6}");
Console.WriteLine($"Custo de saida: US$ {custoSaida:F6}");
Console.WriteLine($"Custo total por chamada: US$ {custoTotal:F6}");
Console.WriteLine($"Custo de 1.000 chamadas: US$ {custoTotal * 1000:F2}");
Console.WriteLine($"Custo de 10.000 chamadas: US$ {custoTotal * 10000:F2}");
Console.WriteLine("Custo local no Ollama: US$ 0, so seu computador e seu tempo.");

Console.WriteLine();
Console.WriteLine("=== Estrategias: chunking ===");

int limiteChunk = 1000;
var linhas = codigoGrande.Split('\n', StringSplitOptions.RemoveEmptyEntries);
var chunks = new List<string>();
string chunkAtual = "";

foreach (var linha in linhas)
{
    string candidato = chunkAtual + linha + "\n";
    if (ContarTokens(candidato) > limiteChunk && chunkAtual.Length > 0)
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
    Console.WriteLine($"Pedaco {i + 1}: {ContarTokens(chunks[i])} tokens");
}

Console.WriteLine();
Console.WriteLine("=== Estrategias: historico ===");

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

Console.WriteLine($"Historico original: {historico.Length} mensagens, {historico.Sum(ContarTokens)} tokens");
Console.WriteLine($"Historico recente: {historicoRecente.Length} mensagens, {historicoRecente.Sum(ContarTokens)} tokens");
Console.WriteLine("Mensagens antigas: resumir ou descartar, nao mandar tudo de novo.");

int ContarTokens(string texto) => tokenizer.EncodeToIds(texto).Count;