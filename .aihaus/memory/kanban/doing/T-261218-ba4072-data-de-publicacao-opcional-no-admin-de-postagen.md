---
id: T-261218-ba4072-data-de-publicacao-opcional-no-admin-de-postagen
room: feature
created: 2026-12-18T20:21:31.299Z
---

# Goal

Data de publicacao opcional no admin de postagens

## Acceptance

- [ ] Criar postagem tem o campo opcional "Data de publicação (horário de Brasília)" (`datetime-local`); vazio grava a data e hora atuais (comportamento de hoje); preenchido grava a data informada convertida de Brasília para UTC.
- [ ] Editar postagem mostra o campo preenchido com a data atual da postagem em horário de Brasília; alterar grava a nova data; deixar vazio mantém a data existente.
- [ ] Data no futuro (depois do momento atual em Brasília) é recusada com a mensagem "A data de publicação não pode estar no futuro." e nada é gravado.
- [ ] As listas e a página da postagem passam a ordenar e exibir pela data informada (sem mudança nessas páginas além do efeito da data).
- [ ] Testes de integração cobrem os critérios acima e a suíte completa passa.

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

## Evidence
