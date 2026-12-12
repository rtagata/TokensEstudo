# TokensEstudo

Estudo de tokens e context window em C# / .NET 10, parte da trilha de aplicacoes profissionais de LLM.

## Tecnologias

- C# / .NET 10
- JetBrains Rider
- Microsoft.ML.Tokenizers, com Microsoft.ML.Tokenizers.Data.O200kBase
- Ollama local com phi3:mini, para referencia de context window

Tudo gratis e local, sem API paga.

## O que foi estudado

1. O que e token: o LLM le pedacos de texto, nao letras nem palavras inteiras. Portugues, codigo e numeros gastam tokens de formas diferentes.
2. Orcamento de prompt: contar system prompt, pergunta e codigo antes de enviar, com funcao reutilizavel ContarTokens.
3. Context window: entrada e saida dividem o mesmo limite. Limite pratico do Ollama por padrao: 4096 tokens. Codigo grande nao cabe inteiro.
4. Custo: token de saida custa mais que token de entrada. Uma chamada e fracao de centavo, escala e que custa. No Ollama local, custo zero.
5. Estrategias para nao estourar: chunking, dividir texto grande em pedacos com limite de tokens, cortar historico antigo, resumir e limitar a saida.

## Como rodar

    dotnet run

## Proximo tema da trilha

Prompts e structured outputs.