---
id: T-261218-52876c-questionario-on-line-do-objetivo-5-google-forms
room: feature
created: 2026-12-18T19:22:41.180Z
---

# Goal

Questionario on-line do objetivo 5 da AE III (Google Forms), item 8 dos Próximos passos.

## Acceptance

- [x] `documentacao/questionario.md` traz as perguntas (com tipo e opções), o passo a passo para montar no Google Forms sem coletar e-mail nem dado pessoal, o texto de apresentação/consentimento, o plano de divulgação e o roteiro de análise que cruza as respostas com as visualizações por postagem e por modalidade do painel `/Admin`.
- [x] O documento liga as perguntas ao objetivo 5 da AE III e às ODS 3 e 4.
- [x] O `README.md` aponta para o documento.

## Context

- Decisão confirmada pelo usuário em 2026-12-18: questionário no Google Forms, fora do código; o blog só ganha link quando o usuário informar o endereço.
- Perguntas aprovadas na proposta (2026-12-18): faixa etária; relação com o CT; frequência de atividade física; modalidades de interesse; conteúdo desejado; frequência de acesso; facilidade de uso (1–5); sugestões.
- Estatísticas existentes: `Pages/Admin/Index.cshtml(.cs)` (mais vistas, visualizações por modalidade), contador em `Postagens/Detalhes.cshtml.cs`.
- Executar depois da integração dos itens 4–7.

## Owned files

- `documentacao/questionario.md` (novo)
- `README.md`

## Business-rule gaps

## Log

- 2026-12-18: redigido por executor Gemini Neon High (Antigravity) na worktree `questionario` a partir de 08d6e43; candidato 6e78cbd (scope-check ok; build exit 0).
- Revisão do orquestrador (leitura integral, conferência com `Pages/Admin/Index.cshtml.cs`): aprovado. Documentação sem mudança de comportamento, sem revisão de código exigida.
- Integrado pela PR #16. Pendente fora do escopo: link do formulário no blog quando o responsável informar o endereço.

## Evidence

Artifact: evidence/T-261218-52876c.json
