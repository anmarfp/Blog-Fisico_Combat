---
id: T-261218-21f012-paginacao-no-admin-de-postagens-e-na-moderacao
room: feature
created: 2026-12-18T19:22:40.900Z
---

# Goal

Paginacao no admin de postagens e na moderacao (item 6 dos Próximos passos de `knowledge.md`).

## Acceptance

- [x] `/Admin/Postagens` mostra 20 postagens por página, na ordem atual (mais recentes primeiro), com parâmetro `pagina`; a navegação só aparece com mais de uma página.
- [x] `/Admin/Comentarios` mostra 20 comentários por página, na ordem atual, e os links de página preservam o filtro `status`; aprovar, rejeitar e excluir voltam para a mesma página e filtro.
- [x] Página menor que 1 vira 1 e maior que o total vira a última (como em `/Postagens`).
- [x] Testes de integração cobrem os critérios acima e a suíte completa passa.

## Context

- Decisões confirmadas pelo usuário em 2026-12-18: 20 por página; só Postagens do admin e Moderação (Professores e Modalidades ficam sem paginação).
- Padrão existente: `Pages/Postagens/Index.cshtml(.cs)` (`Pagina`, `TotalPaginas`, `Math.Clamp`, `Rota`, marcação Bootstrap `pagination`). Não refatorar a página pública.
- Base: main dc5f5e8 + commit das tarefas.

## Owned files

- `src/FisicoCombat.Web/Pages/Admin/Postagens/Index.cshtml`, `Index.cshtml.cs`
- `src/FisicoCombat.Web/Pages/Admin/Comentarios/Index.cshtml`, `Index.cshtml.cs`
- `src/FisicoCombat.Web/Pages/Admin/_Paginacao.cshtml` (novo, opcional)
- `tests/FisicoCombat.Tests/Admin/PaginacaoTests.cs` (novo)

## Business-rule gaps

## Log

- 2026-12-18: decisões confirmadas pelo usuário: 20 por página; só Postagens do admin e Moderação.
- Implementado por executor Gemini Neon High (Antigravity, `agy`) na worktree `paginacao-admin` a partir de 5e714ad; candidato b30534e (scope-check ok).
- Revisão independente somente leitura (subagente Claude, contexto novo) no SHA b30534e: PASS. Não bloqueante: criar, editar e excluir postagem voltam à página 1.
- Integrado por PR #14 (CI verde) em main d67b7af.

## Evidence

Artifact: evidence/T-261218-21f012.json
