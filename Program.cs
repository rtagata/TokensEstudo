using Microsoft.ML.Tokenizers;
using TokensEstudo;

// ============================================================
// PROGRAMA PRINCIPAL
// So cria o tokenizador e chama cada passo da licao em
// ordem, cada um no seu arquivo.
// ============================================================
var tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o");

Passo1Tokenizacao.Executar(tokenizer);
var orcamento = Passo2OrcamentoPrompt.Executar(tokenizer);
Passo3ContextWindow.Executar(tokenizer, orcamento);
Passo4Custo.Executar(orcamento);
Passo5Estrategias.Executar(tokenizer, orcamento);