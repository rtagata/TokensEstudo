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