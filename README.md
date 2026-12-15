# TokensEstudo

Estudo de tokens e context window em C# / .NET 10, parte da trilha de aplicações profissionais de LLM. Tudo grátis e local, sem API paga.

## Tecnologias

- C# / .NET 10
- JetBrains Rider
- Microsoft.ML.Tokenizers, com Microsoft.ML.Tokenizers.Data.O200kBase
- Ollama local com phi3:mini, para referência de context window

## Estrutura

Cada passo da lição em um arquivo, `Program.cs` só chama os passos em ordem.

- `Passo1Tokenizacao.cs` - o que é token, na prática
- `Passo2OrcamentoPrompt.cs` - orçamento de tokens de um prompt inteiro
- `Passo3ContextWindow.cs` - limite de contexto, entrada e saída dividindo o mesmo teto
- `Passo4Custo.cs` - custo de entrada contra custo de saída
- `Passo5Estrategias.cs` - chunking e corte de histórico
- `OrcamentoTokens.cs` - tipo com os números calculados no Passo 2 e reutilizados nos passos seguintes

## O que é cada passo

### Passo 1 - O que é token

O LLM não lê letras nem palavras inteiras, lê pedaços de texto chamados tokens. Neste passo, textos em português, inglês, código C# e números são tokenizados e comparados em caracteres, quantidade de tokens e ids. A lição é que português e código custam mais tokens do que parece, e número é agrupado em pedaços, não dígito a dígito. Quem não entende token não consegue prever custo nem limite de contexto.

### Passo 2 - Orçamento de um prompt inteiro

Prompt profissional não é só a pergunta: tem system prompt, pergunta do usuário e o código ou documento enviado junto. Neste passo, cada parte é contada separadamente com uma função reutilizável, `ContarTokens`, somada à estimativa de saída. A lição é contar antes de enviar, para saber se cabe no modelo e quanto vai custar, em vez de descobrir pelo erro.

### Passo 3 - Context window

Entrada e saída dividem o mesmo limite, a janela de contexto. Usando o limite prático padrão do Ollama, 4096 tokens, o passo mostra um prompt normal ocupando uma fração pequena da janela e um código repetido 500 vezes estourando o limite com cerca de 8000 tokens. A lição é que documento ou repositório grande nunca cabe inteiro: precisa selecionar e dividir.

### Passo 4 - Custo, entrada contra saída

Com preços de exemplo por milhão de tokens, o passo calcula custo de entrada, custo de saída, custo por chamada e o custo em 1.000 e 10.000 chamadas. A lição é que token de saída custa mais que token de entrada, uma chamada é fração de centavo e é a escala que custa. No Ollama local, o custo por chamada é zero, só computador e tempo.

### Passo 5 - Estratégias para não estourar o contexto

Duas estratégias práticas. Chunking divide o código grande em pedaços de até 1000 tokens, nenhum acima do limite, para enviar um de cada vez. Corte de histórico mantém só as mensagens recentes da conversa, porque mandar a conversa inteira de novo a cada chamada desperdiça contexto e dinheiro; o antigo se resume ou se descarta. Também entram limitar a saída e resumir documento. É a base para depois estudar embeddings e RAG.

## Como rodar

    dotnet run

## Próximo tema da trilha

Prompts e structured outputs, já concluído no repositório PromptsEstudo.