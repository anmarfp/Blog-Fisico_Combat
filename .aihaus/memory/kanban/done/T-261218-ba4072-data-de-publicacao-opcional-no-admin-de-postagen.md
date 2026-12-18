---
id: T-261218-ba4072-data-de-publicacao-opcional-no-admin-de-postagen
room: feature
created: 2026-12-18T20:21:31.299Z
---

# Goal

Data de publicacao opcional no admin de postagens

## Acceptance

- [x] Criar postagem tem o campo opcional "Data de publicação (horário de Brasília)" (`datetime-local`); vazio grava a data e hora atuais (comportamento de hoje); preenchido grava a data informada convertida de Brasília para UTC.
- [x] Editar postagem mostra o campo preenchido com a data atual da postagem em horário de Brasília; alterar grava a nova data; deixar vazio mantém a data existente.
- [x] Data no futuro (depois do momento atual em Brasília) é recusada com a mensagem "A data de publicação não pode estar no futuro." e nada é gravado.
- [x] As listas e a página da postagem passam a ordenar e exibir pela data informada (sem mudança nessas páginas além do efeito da data).
- [x] Testes de integração cobrem os critérios acima e a suíte completa passa.

## Context

- Decisão confirmada pelo usuário em 2026-12-18: campo opcional; vazio = agora; sem datas futuras; informado em Brasília e gravado em UTC; em criar e editar. Detalhe técnico decidido pelo orquestrador: vazio na edição mantém a data existente.
- Motivo: os 10 posts migrados do Instagram em 2026-12-18 precisam da data original (ver `procedures.md`, seção "Popular o blog com posts do Instagram").
- Estado atual: `Criar.cshtml.cs` fixa `PublicadaEm = DateTime.UtcNow`; `Editar` preserva a data; `FormularioPostagemModel.AplicarAsync` copia campo a campo (não vincular `Postagem.PublicadaEm` direto, para evitar over-posting); `Services/HoraLocal.cs` só tem `DeUtc`.
- Base: main 3e44b7e + commit da tarefa.

## Owned files

- `src/FisicoCombat.Web/Pages/Admin/Postagens/FormularioPostagemModel.cs`, `Criar.cshtml.cs`, `Editar.cshtml.cs`, `_Formulario.cshtml`
- `src/FisicoCombat.Web/Services/HoraLocal.cs`
- `tests/FisicoCombat.Tests/Admin/DataPublicacaoTests.cs` (novo)

## Business-rule gaps

## Log

- 2026-12-18: implementado por executor Gemini Neon High (Antigravity) na worktree `data-publicacao` a partir de c2015b9; candidato 8d50dd9 (scope-check ok; 170 testes).
- Revisão independente somente leitura (subagente Claude) no SHA 8d50dd9: PASS. Não bloqueantes: reenviar a edição zera os segundos; datas antigas com horário de verão (até 2019) podem andar 1 h ao reeditar; envio forjado com fuso explícito desloca a hora; sem teste de valor inválido.
- Integrado pela PR #19 (main 14b754a, deploy ok). Em produção, as 10 postagens migradas receberam a data original do Instagram às 12h (`publicar.mjs --ajustar-datas`); `/Postagens` em ordem de 10/12/2026 a 11/10/2025, 10 imagens com HTTP 200.

## Evidence

Artifact: evidence/T-261218-ba4072.json
