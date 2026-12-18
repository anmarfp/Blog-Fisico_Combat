---
id: T-261218-fb60d9-comentarios-sessao-de-conta-excluida-e-limite-de
room: feature
created: 2026-12-18T19:22:40.764Z
---

# Goal

Comentarios: sessao de conta excluida e limite de pendentes (itens 4 e 5 dos Próximos passos de `knowledge.md`).

## Acceptance

- [x] Dado um cookie de autenticação real (obtido pelo formulário de login) de uma conta que foi excluída, quando a pessoa envia um comentário, então a sessão é encerrada (cookie `fisicocombat.auth` removido na resposta), nada é gravado e ela é levada a `/Conta/Entrar` com `ReturnUrl` da postagem e a mensagem "Sua sessão expirou. Entre novamente para comentar." visível na tela de login.
- [x] Dado um usuário comum com 5 comentários `Pendente` (em qualquer postagem), quando envia outro, então nada é gravado e o formulário reaparece com o erro "Você já tem 5 comentários aguardando moderação. Aguarde a aprovação do administrador para enviar outros."; com 4 pendentes (aprovados e rejeitados não contam) o comentário é gravado normalmente.
- [x] Administradores não têm limite de pendentes.
- [x] Testes de integração cobrem os três critérios acima e a suíte completa passa.

## Context

- Decisões confirmadas pelo usuário em 2026-12-18: limite = 5 pendentes por usuário em todo o blog; administradores isentos.
- Causa raiz (item 4): `Pages/Postagens/Detalhes.cshtml.cs` `OnPostComentarAsync` devolve `Challenge()` quando o usuário do cookie não existe; `Pages/Conta/Entrar.cshtml.cs` `OnGet` vê `IsSignedIn(User)` verdadeiro (principal do cookie) e redireciona para `/`, sem mensagem.
- Mensagens usam `TempData["Mensagem"]` exibido em `Pages/Shared/_Layout.cshtml`.
- Testes: `tests/FisicoCombat.Tests/Infra/FabricaApp.cs` autentica por `X-Teste-Usuario`; sem o cabeçalho vale o cookie real do Identity (`knowledge.md`).
- Base: main dc5f5e8 + commit das tarefas.

## Owned files

- `src/FisicoCombat.Web/Pages/Postagens/Detalhes.cshtml.cs`, `Pages/Postagens/Detalhes.cshtml`
- `tests/FisicoCombat.Tests/Publico/ComentariosTests.cs` (novo)

## Business-rule gaps

## Log

- 2026-12-18: decisões confirmadas pelo usuário: limite 5 pendentes em todo o blog; administradores isentos.
- Implementado por executor Gemini Neon High (Antigravity, `agy`) na worktree `comentarios` a partir de 5e714ad; candidato 8483f29 (scope-check ok).
- Revisão independente somente leitura (subagente Claude, contexto novo) no SHA 8483f29: PASS. Não bloqueantes: contagem e gravação sem transação (dois envios simultâneos podem chegar a 6); a janela do bug é de até 5 min (SecurityStampValidator).
- Integrado por PR #13 (CI verde) em main d67b7af.

## Evidence

Artifact: evidence/T-261218-fb60d9.json
