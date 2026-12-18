---
id: T-261218-e8d640-endurecer-login-e-minha-conta-contra-bloqueio-e-
room: feature
created: 2026-12-18T19:22:41.040Z
---

# Goal

Endurecer login e Minha conta contra bloqueio e enumeracao (item 7 dos Próximos passos de `knowledge.md`).

## Acceptance

- [x] Dada uma conta bloqueada (lockout ativo), quando a pessoa logada tenta trocar a senha ou excluir a conta em "Minha conta", então a senha digitada não é conferida (nem certa nem errada altera nada), a sessão é encerrada e ela vai para `/Conta/Entrar` com a mensagem de bloqueio já existente; a conta não é excluída e a senha não muda.
- [x] No login, um e-mail inexistente passa pela mesma verificação de hash de senha que um e-mail existente (tempo equivalente), mantendo a mensagem única "E-mail ou senha incorretos.".
- [x] Testes de integração cobrem os critérios acima (o do tempo, de forma determinística, verificando que o hash é calculado) e a suíte completa passa.

## Context

- Decisão confirmada pelo usuário em 2026-12-18: conta bloqueada em "Minha conta" encerra a sessão (mesmo fluxo de `EncerrarPorBloqueioAsync`).
- Causa raiz: `Pages/Conta/Gerenciar/Index.cshtml.cs` confere a senha (`ChangePasswordAsync`/`CheckPasswordAsync`) antes de olhar `IsLockedOutAsync`, então senha certa funciona durante o bloqueio; `Pages/Conta/Entrar.cshtml.cs` só chama `PasswordSignInAsync` (PBKDF2) quando o e-mail existe.
- Lockout: 5 tentativas, 15 minutos (`Program.cs`).
- Base: main dc5f5e8 + commit das tarefas.

## Owned files

- `src/FisicoCombat.Web/Pages/Conta/Entrar.cshtml.cs`
- `src/FisicoCombat.Web/Pages/Conta/Gerenciar/Index.cshtml.cs`
- `tests/FisicoCombat.Tests/Conta/EndurecimentoTests.cs` (novo)

## Business-rule gaps

## Log

- 2026-12-18: decisão confirmada pelo usuário: conta bloqueada em Minha conta encerra a sessão.
- Implementado por executor Gemini Neon High (Antigravity, `agy`) na worktree `endurecer-login` a partir de 5e714ad; candidato 48c47c8 (scope-check ok).
- Revisão independente somente leitura com lente de segurança (subagente Claude, contexto novo) no SHA 48c47c8: PASS. Não bloqueantes registrados em knowledge.md: mensagem explícita de conta bloqueada e "e-mail já cadastrado" ainda permitem enumeração; pacotes Identity 10.0.14 com NU1902/NU1903.
- Integrado por PR #15 (CI verde) em main d67b7af.

## Evidence

Artifact: evidence/T-261218-e8d640.json
