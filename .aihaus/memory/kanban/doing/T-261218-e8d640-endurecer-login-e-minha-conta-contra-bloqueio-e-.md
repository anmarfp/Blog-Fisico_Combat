---
id: T-261218-e8d640-endurecer-login-e-minha-conta-contra-bloqueio-e-
room: feature
created: 2026-12-18T19:22:41.040Z
---

# Goal

Endurecer login e Minha conta contra bloqueio e enumeracao (item 7 dos Próximos passos de `knowledge.md`).

## Acceptance

- [ ] Dada uma conta bloqueada (lockout ativo), quando a pessoa logada tenta trocar a senha ou excluir a conta em "Minha conta", então a senha digitada não é conferida (nem certa nem errada altera nada), a sessão é encerrada e ela vai para `/Conta/Entrar` com a mensagem de bloqueio já existente; a conta não é excluída e a senha não muda.
- [ ] No login, um e-mail inexistente passa pela mesma verificação de hash de senha que um e-mail existente (tempo equivalente), mantendo a mensagem única "E-mail ou senha incorretos.".
- [ ] Testes de integração cobrem os critérios acima (o do tempo, de forma determinística, verificando que o hash é calculado) e a suíte completa passa.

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

## Evidence
