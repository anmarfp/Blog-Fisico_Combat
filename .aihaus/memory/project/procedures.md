# Procedures

## Development closeout

1. Run affected checks.
2. Run broader repository checks required by the Definition of Done.
3. Record commands, exit codes, and degraded checks.
4. Review the diff and update durable memory only when warranted.

## Operational procedures

Add repeatable, verified procedures with prerequisites, rollback, and stop
conditions. Do not copy one-off terminal history here.

### Build e testes (verificado em 2026-11-04)

- Pré-requisito: .NET 10 SDK (10.0.403). Em shells abertos antes da instalação,
  acrescente `C:\Program Files\dotnet` ao PATH.
- `dotnet build FisicoCombat.sln -v q` (exit 0 esperado; desde 2026-12 há 8 avisos NuGet
  NU1902/NU1903 dos pacotes Identity 10.0.14 — ver `knowledge.md`; nenhum aviso CS).
- `dotnet test FisicoCombat.sln -- xUnit.MaxParallelThreads=2` (164 testes em ~20 s em d67b7af; paralelismo
  limitado; cada classe de teste sobe o app com SQLite em memória próprio via
  `tests/FisicoCombat.Tests/Infra/FabricaApp.cs`, reviewed 1efc7a8).
- Migrações: `dotnet ef migrations add <Nome> --project src/FisicoCombat.Web
  --output-dir Data/Migrations` (ferramenta local em `dotnet-tools.json`; rode
  `dotnet tool restore` antes). O app aplica migrações na inicialização.
- CI: `.github/workflows/ci.yml` (reviewed 1efc7a8) roda build e testes em push para `main` e em PRs.

### Integração

- Repositório: https://github.com/anmarfp/Blog-Fisico_Combat (público).
- Branch de integração: `main`. Trabalho em branch própria por tarefa, PR para
  `main`, merge após CI verde e revisão.

### Fluxo de entrega com agentes (usado em 2026-11-04, PRs #1–#5)

1. Tarefa no kanban com Acceptance, Context e Owned files disjuntos; commit da
   tarefa em `main` antes de criar a worktree; mover para `doing`.
2. Executor em worktree isolada a partir do SHA base; um commit, sem push;
   relatório com SHA, comando de teste + exit code e
   `node .aihaus/tools/scope-check.mjs --base <sha> --allow <pastas> --json`.
3. Orquestrador confere escopo/diff e dispara revisor somente leitura no SHA
   candidato. FAIL → correção por agente novo na mesma worktree (novo commit)
   → reverificação. Limite: 2 ciclos.
4. Ensaio de integração: mesclar candidatos num branch local temporário e rodar
   a suíte completa antes de abrir PRs.
5. Push do SHA revisado para branch nomeada (`git push origin <sha>:refs/heads/<nome>`),
   PR com resumo + verificação, CI verde, `gh pr merge --merge --delete-branch`.
6. Ajustes transversais (fuso, índices, Program.cs) num PR próprio do
   orquestrador, também com revisão independente.
7. Verificação final em clone limpo; `evidence/<tarefa>.json`
   (`node .aihaus/tools/evidence-validate.mjs`), mover tarefa para `done`,
   remover worktrees já integradas (`git worktree remove`, `git branch -D`).
   O `gh pr merge --delete-branch` avisa que não apagou a branch local quando a
   worktree ainda existe; é inofensivo (remova a worktree e depois a branch).

### Executores pelo Antigravity CLI (usado em 2026-12-18, PRs #13–#15)

- CLI: `agy` (em `%LOCALAPPDATA%\agy\bin`). Modelos: `agy models` (em 2026-12-18 não havia
  "argon" nem "3.8 flash"; o responsável escolheu `gemini-4-neon-high`). Pergunte antes de
  trocar de modelo: o harness proíbe substituição silenciosa.
- Disparo sem interação, um por worktree, em segundo plano:
  `cd <worktree> && agy --model gemini-4-neon-high --effort high --dangerously-skip-permissions --print-timeout 0 -p "$(cat comum.md briefing.md)" > log 2>&1`.
  O relatório final sai no stdout; o log fica vazio enquanto o agente trabalha (não é falha;
  confira `tasklist | grep agy` e `git -C <worktree> status`). Cada execução levou ~5–7 min (medido pelos logs).
- Briefings ficam fora da worktree (scratchpad do orquestrador), para não sujar o scope-check.
  Um briefing comum (regras, testes, entrega, linha `Co-Authored-By: Gemini Neon`) mais um
  específico por tarefa com causa raiz, owned files e comando de scope-check pronto.
- Revisão em outra família: subagente Claude novo, somente leitura, no SHA candidato,
  rodando só o filtro de testes da tarefa (a suíte completa roda no ensaio de integração).
- O deploy tem `concurrency: publicacao-producao`: mergear várias PRs seguidas é seguro.

### Popular o blog com posts do Instagram (usado em 2026-12-18)

- Autorização: o responsável (professor do CT) confirmou em 2026-12-18 a autorização de uso de
  imagem dos alunos e dos responsáveis para as fotos do perfil público @fisicocombat.
- Leitura: o perfil e as publicações abrem sem login pelo subagente `web-fetch` (legenda, data
  e URL assinada da imagem). Pelo `curl`, a página devolve só a casca em JavaScript. As imagens
  baixam pelo `curl` direto da CDN (`scontent-*.cdninstagram.com`) enquanto a URL vale (`oe=`).
  Erro 403 indica URL transcrita com erro: peça a URL de novo.
- Conteúdo local, fora do Git (fotos de menores, repositório público): `Docs/conteudo-instagram/`
  com `conteudo.json` (modalidades e postagens), `fotos/` e `publicar.mjs`.
- Publicação: `node Docs/conteudo-instagram/publicar.mjs <url> <arquivo-credenciais> [--simular]`.
  Ele entra pelos formulários do admin (antiforgery e cookies), cria as modalidades que faltam e
  as postagens com foto, sem duplicar títulos. O arquivo de credenciais (e-mail e senha, uma
  linha cada) é criado pelo responsável em `Docs/`; o agente não o lê nem exibe. Antes, teste num
  banco local: `ConnectionStrings__Padrao`, `Armazenamento__PastaUploads` e `AdminInicial__*`
  temporários com `dotnet run --no-launch-profile --urls http://localhost:5099`.
- Data: desde a PR #19 o admin tem o campo opcional "Data de publicação (horário de Brasília)"
  (`DataPublicacao`, sem datas futuras). `publicar.mjs --ajustar-datas` grava a data de cada post
  (`data` do `conteudo.json`, às 12h) pelo formulário de edição, de forma idempotente. A data
  original também fica no fim do texto ("Publicado originalmente no Instagram do CT em …").
- Primeira leva: 4 modalidades e 10 postagens em produção em 2026-12-18, com as datas originais
  (conferido em `/Postagens`: 10 postagens de 10/12/2026 a 11/10/2025, 10 imagens com HTTP 200).

### Atualizar o pacote aihaus

- npm 12 bloqueia tarballs por URL: use `npm exec --yes --allow-remote=root
  --package=<url do .tgz da release> -- aihaus init --target . --json`
  (rode antes com `--check`).

## Assignments

- Sessão do usuário: orquestrador. Executores: subagentes de implementação em
  worktrees isoladas, no máximo 4 em paralelo, um commit descritivo cada, sem push.
  Perfil pedido pelo responsável em 2026-12-18: Antigravity (`agy`) com raciocínio High;
  modelo `gemini-4-neon-high` (argon e 3.8 flash indisponíveis).
- Revisão: agente separado, somente leitura, sobre o SHA candidato (de preferência outra
  família de modelo que a do executor).
- Testes: `xUnit.MaxParallelThreads=2`.

## Autonomy

- 2026-11-04, Marco Antônio Ferreira Pinto: autorizou o orquestrador a fazer
  push, abrir PRs e fazer merge em `main` do repositório acima e encerrar as
  worktrees (pedido de orquestração da sessão; repositório criado pelo
  responsável para este fim). Não autoriza deploy em produção nem uso de
  credenciais de nuvem; esses pedem aprovação explícita.
