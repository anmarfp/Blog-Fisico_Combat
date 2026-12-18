# Questionário on-line — Objetivo 5 da AE III

Guia prático para montar, aplicar e analisar o questionário on-line do blog do
Centro de Treinamento (CT) de artes marciais **Físico Combat** (Guaratiba, Rio de
Janeiro – RJ), usando o **Google Forms** junto com as estatísticas de acesso do
próprio blog.

Este documento não altera o código do blog. O link do formulário só será
adicionado ao site depois que o responsável criar o formulário e informar o
endereço.

## Objetivo e ligação acadêmica

Este questionário atende ao **objetivo 5 da Atividade Extensionista III (Análise)**
do Bacharelado em Engenharia de Software da UNINTER:

> Analisar o interesse da população por questionário on-line e estatísticas de
> acesso ao blog.

O projeto também está alinhado a dois Objetivos de Desenvolvimento Sustentável
(ODS) da ONU:

- **ODS 3 — Saúde e bem-estar:** incentivar a prática de atividade física e de
  artes marciais na comunidade.
- **ODS 4 — Educação de qualidade:** facilitar o acesso gratuito a informações
  confiáveis sobre treinos, técnicas, saúde e atividades do CT.

A tabela abaixo mostra o papel de cada pergunta na análise:

| # | Pergunta | Objetivo 5 (interesse e uso) | ODS 3 (Saúde e bem-estar) | ODS 4 (Educação de qualidade) |
|---|---|---|---|---|
| 1 | Faixa etária | Perfil demográfico do público alcançado | Permite ver quais idades praticam menos atividade física | Ajuda a adaptar a linguagem do blog às faixas etárias |
| 2 | Relação com o CT Físico Combat | Mostra se o blog alcança moradores fora do CT | Indica alcance na comunidade local | Mostra se o conteúdo informa famílias e vizinhos |
| 3 | Frequência de atividade física | Contexto do público respondente | Mede o nível de prática física e sedentarismo | Ajuda a criar conteúdos para iniciantes |
| 4 | Modalidades de interesse | Interesse declarado para comparar com `/Admin` | Aponta quais práticas despertam mais interesse | Orienta quais modalidades precisam de mais explicações |
| 5 | Conteúdo desejado no blog | Mostra que tipos de postagem o público procura | "Saúde e alimentação" mostra busca por hábitos saudáveis | "Vídeos de técnicas" e demais temas guiam conteúdo educativo |
| 6 | Frequência de acesso ao blog | Mede o interesse contínuo em acompanhar o blog | — | Mede a recorrência de consumo das informações do blog |
| 7 | Facilidade de usar o blog | Avalia a usabilidade do site entregue | — | Confirma se a informação está acessível sem barreiras |
| 8 | Sugestões | Reúne demandas livres não previstas nas opções | Recebe pedidos de temas ligados à saúde e bem-estar | Recebe sugestões de novos assuntos e melhorias no blog |

## Texto de apresentação e consentimento

Copie o texto abaixo e cole na **descrição do formulário** no Google Forms:

> Olá! Este questionário faz parte de um projeto acadêmico da Atividade
> Extensionista III (Engenharia de Software – UNINTER) em parceria com o CT
> Físico Combat, em Guaratiba. O objetivo é entender o interesse da comunidade
> pelas modalidades e melhorar o conteúdo do blog do CT.
>
> A participação é voluntária, anônima e leva cerca de 2 minutos. Você pode
> interromper o preenchimento a qualquer momento antes de enviar, e apenas as
> duas primeiras perguntas são obrigatórias.
>
> Não coletamos nome, e-mail, telefone nem qualquer dado que identifique você.
> Se você tiver menos de 18 anos, responda somente com a ciência do seu pai, da
> sua mãe ou de outro responsável legal.
>
> Em caso de dúvidas sobre esta pesquisa, fale com a administração do CT Físico
> Combat.

## Perguntas do questionário

Mantenha a ordem, os tipos e as opções exatamente como listados abaixo. Apenas
as perguntas **1** e **2** devem ser marcadas como **obrigatórias**; da **3** à
**8**, todas são **opcionais**.

### 1. Faixa etária

- **Tipo no Google Forms:** Múltipla escolha
- **Obrigatória:** Sim
- **Opções:**
  - Menos de 18
  - 18 a 24
  - 25 a 34
  - 35 a 44
  - 45 a 59
  - 60 ou mais

### 2. Relação com o CT Físico Combat

- **Tipo no Google Forms:** Múltipla escolha
- **Obrigatória:** Sim
- **Opções:**
  - Aluno(a)
  - Responsável por aluno(a)
  - Ex-aluno(a)
  - Morador(a) da região
  - Outro

### 3. Com que frequência pratica atividade física?

- **Tipo no Google Forms:** Múltipla escolha
- **Obrigatória:** Não (opcional)
- **Opções:**
  - Não pratico
  - 1 a 2 vezes por semana
  - 3 ou mais vezes por semana

### 4. Quais modalidades despertam seu interesse?

- **Tipo no Google Forms:** Caixas de seleção (permite marcar várias)
- **Obrigatória:** Não (opcional)
- **Opções:** todas as modalidades cadastradas no blog no momento de montar o
  formulário, mais a opção final `Nenhuma / ainda não sei`.

**Como consultar a lista atualizada no blog:**

1. Abra o blog publicado e acesse a página `/Modalidades` (menu **Modalidades**).
   Se preferir, você também pode conferir a lista no painel em
   `/Admin/Modalidades`.
2. Copie o nome de cada modalidade exatamente como aparece no blog. Usar o mesmo
   nome facilita cruzar as respostas com a tabela **Visualizações por modalidade**
   do painel `/Admin`.
3. Acrescente `Nenhuma / ainda não sei` como última opção.

### 5. Que tipo de conteúdo você gostaria de ver no blog?

- **Tipo no Google Forms:** Caixas de seleção (permite marcar várias)
- **Obrigatória:** Não (opcional)
- **Opções:**
  - Notícias e eventos
  - Vídeos de técnicas
  - Saúde e alimentação
  - Horários e aulas
  - Conquistas dos alunos
  - Outro

*Dica:* cadastre `Outro` como uma opção comum da lista, sem ativar o campo aberto
"Adicionar 'Outro'" do Google Forms. Assim, quem quiser detalhar uma ideia usa a
pergunta 8, que já traz o aviso de privacidade.

### 6. Com que frequência você acessaria o blog?

- **Tipo no Google Forms:** Múltipla escolha
- **Obrigatória:** Não (opcional)
- **Opções:**
  - Toda semana
  - Todo mês
  - Raramente

### 7. Qual é a facilidade de usar o blog?

- **Tipo no Google Forms:** Escala linear
- **Obrigatória:** Não (opcional)
- **Configuração da escala:** de `1` a `5`
  - Rótulo do `1`: `Muito difícil`
  - Rótulo do `5`: `Muito fácil`

### 8. Sugestões (opcional)

- **Tipo no Google Forms:** Parágrafo
- **Obrigatória:** Não (opcional)
- **Texto sugerido na pergunta ou descrição do campo:**
  `Deixe sugestões de temas, melhorias ou dúvidas gerais sobre o blog. Não inclua nome, telefone, e-mail nem outros dados pessoais.`

## Passo a passo no Google Forms

1. **Criar o formulário:** acesse `forms.google.com` com a conta Google do
   responsável e clique em **Formulário em branco**.
2. **Título e descrição:** defina um título claro (por exemplo, `Pesquisa de
   interesse — Blog Físico Combat`) e cole na descrição o texto da seção
   [Texto de apresentação e consentimento](#texto-de-apresentação-e-consentimento).
3. **Consultar as modalidades:** abra `/Modalidades` no blog publicado para
   anotar os nomes exatos das modalidades cadastradas antes de criar a pergunta 4.
4. **Adicionar as perguntas:** crie as 8 perguntas na ordem acima, escolhendo o
   tipo indicado em cada uma. Ative a chave **Obrigatória** somente nas perguntas
   **1** e **2**.
5. **Configurar privacidade (passo essencial):** abra a aba **Configurações**,
   expanda **Respostas** e ajuste:
   - **Coletar endereços de e-mail:** selecione **Não coletar**.
   - **Enviar aos participantes uma cópia das respostas:** deixe **Desativada**.
   - **Permitir edição das respostas:** deixe **Desativada** (exige login Google).
   - **Limitar a 1 resposta:** deixe **Desativada**. Essa opção obriga a pessoa a
     entrar em uma conta Google, o que identifica o participante e quebra o
     anonimato da pesquisa.
6. **Mensagem de confirmação:** ainda em **Configurações**, expanda
   **Apresentação** e edite a mensagem de confirmação para algo simples, como:
   `Obrigado por responder! Sua participação ajuda a melhorar o blog do CT Físico Combat.`
7. **Testar em aba anônima:** clique no ícone de visualização (olho) ou copie o
   link e abra em uma janela anônima do navegador. Confirme que:
   - o formulário abre sem pedir login Google;
   - não existe campo de e-mail;
   - apenas as perguntas 1 e 2 impedem o envio se ficarem vazias.
   Se enviar um teste, apague-o antes de divulgar (aba **Respostas** →
   **Individual** → ícone de lixeira).
8. **Vincular ao Google Sheets:** na aba **Respostas**, clique em **Link para as
   Planilhas** (ou **Criar planilha**), escolha **Criar uma nova planilha** e dê
   um nome identificável (ex.: `Respostas — Questionário Blog Físico Combat`).
   Mantenha o compartilhamento da planilha como **Restrito** (somente você).
9. **Obter o link curto:** publique o formulário (botão **Publicar** ou **Enviar**,
   conforme a versão exibida na sua conta), abra a opção de link do participante,
   marque **URL curto** e copie o endereço para divulgação.

## Divulgação e período de coleta

### Onde divulgar

- **Blog do CT:** assim que o link curto for criado e adicionado ao blog, faça
  uma postagem convidando a comunidade a participar.
- **WhatsApp do CT:** envie nos grupos de alunos e de responsáveis com uma
  mensagem curta explicando que é rápido e anônimo.
- **Instagram do CT:** publique nos stories (com figurinha de link) e deixe o
  link na bio durante o período da coleta.
- **Quadro de avisos do CT:** imprima um cartaz simples com um **QR code** que
  aponta para o link curto, para quem passa pela recepção responder pelo celular.

### Período sugerido e meta de respostas

- **Período sugerido:** de **2 a 3 semanas**. Esse prazo dá tempo para alunos de
  dias e horários diferentes, responsáveis e moradores da região verem o convite,
  sem atrasar a entrega do relatório da AE III.
- **Registro das datas:** anote o dia e a hora exatos de abertura e de
  encerramento da coleta (use os mesmos momentos para anotar as estatísticas do
  painel `/Admin`).
- **Meta orientativa (sugestão):** reunir algo em torno de 20 a 30 respostas já
  permite enxergar tendências nas porcentagens e nos cruzamentos. Trate isso
  apenas como referência — não prometa um número fixo e relate com transparência
  o total real alcançado ao final do prazo.

## Roteiro de análise

### 1. Coletar estatísticas de acesso no painel `/Admin`

O painel administrativo (`/Admin`) mostra:

- quatro cartões de totais (**Postagens**, **Professores**, **Modalidades** e
  **Comentários pendentes**);
- a tabela **Postagens mais vistas** (as 10 postagens com mais visualizações);
- a tabela **Visualizações por modalidade** (soma das visualizações das postagens
  de cada modalidade, mais a linha **Sem modalidade**).

Se o blog tiver mais de 10 postagens e você quiser acompanhar todas, consulte
também `/Admin/Postagens` (**Gerenciar postagens**), que mostra a coluna
**Visualizações** de cada publicação.

**Como medir o período da pesquisa:**

1. **No dia em que abrir o questionário:** acesse `/Admin`, anote a data/hora e
   copie os números das tabelas **Postagens mais vistas** e **Visualizações por
   modalidade** para uma aba separada da sua planilha (valores *iniciais*).
2. **No dia em que encerrar o questionário:** acesse `/Admin` novamente, anote a
   data/hora e copie os novos números (valores *finais*).
3. **Calcule as visualizações do período:**
   `Visualizações no período = Valor final − Valor inicial`
   Para postagens publicadas durante a coleta, considere `Valor inicial = 0`.

### 2. Tabular as respostas no Google Sheets

Antes de calcular, confira se não sobrou nenhuma resposta de teste.

- **Perguntas de escolha única (1, 2, 3 e 6):** conte quantas respostas cada
  opção recebeu (`n`) e calcule o percentual sobre o total de respondentes (`%`).
  Nas perguntas opcionais (3 e 6), registre também quantas pessoas deixaram em
  branco.
- **Perguntas de múltiplas opções (4 e 5):** como o Google Sheets grava as opções
  marcadas na mesma célula separadas por vírgula, conte quantas vezes cada opção
  aparece (por exemplo, com `CONT.SE` usando `"*Nome da opção*"` — se o nome de
  uma modalidade estiver contido em outro, separe antes com `SPLIT` para não
  contar em dobro) e divida pelo total de respondentes. A soma dos percentuais
  pode passar de 100% — isso é normal porque uma pessoa pode marcar várias
  opções.
- **Facilidade de uso (pergunta 7):** calcule a média das notas (`MÉDIA`) e a
  distribuição completa (quantas pessoas deram nota 1, 2, 3, 4 e 5), além de
  quantas deixaram em branco.
- **Sugestões (pergunta 8):** leia todas as respostas, apague qualquer dado
  pessoal que alguém tenha escrito por engano e agrupe os comentários por tema
  (por exemplo: novos conteúdos, horários, layout/navegação, elogios).

### 3. Cruzamentos úteis

Cruzar pares de perguntas traz achados mais ricos para o relatório:

- **Relação com o CT × Frequência de acesso (2 × 6):** indica se moradores da
  região e responsáveis têm interesse recorrente no blog, não apenas alunos. Como
  ambas são de escolha única, basta montar uma **Tabela Dinâmica** no Google
  Sheets (menu **Inserir** → **Tabela dinâmica**).
- **Faixa etária × Conteúdo desejado (1 × 5):** mostra se públicos jovens e mais
  velhos procuram tipos diferentes de postagem (por exemplo, vídeos de técnicas
  versus saúde e alimentação). Como a pergunta 5 aceita várias opções na mesma
  célula, use `CONT.SES` cruzando a faixa etária com `"*Nome do conteúdo*"`.
- **Frequência de atividade física × Modalidades de interesse (3 × 4):** ajuda a
  enxergar quais modalidades atraem pessoas que ainda não praticam atividade
  física (ligação direta com o ODS 3). Use `CONT.SES` da mesma forma que no
  cruzamento anterior.

### 4. Comparar interesse declarado com acesso real

- **Modalidades (pergunta 4 × tabela Visualizações por modalidade):** compare a
  ordem das modalidades mais escolhidas no questionário com a ordem das
  modalidades mais visualizadas no período.
  - Modalidade muito marcada no formulário e com poucas visualizações no blog
    sinaliza demanda pouco atendida (vale publicar mais conteúdo sobre ela).
  - Modalidade com muitas visualizações e poucas menções no formulário pode
    refletir um evento específico publicado no período ou visitantes externos que
    não responderam à pesquisa.
- **Conteúdos (pergunta 5 × tabela Postagens mais vistas):** verifique se os
  temas mais pedidos no questionário combinam com os assuntos das postagens mais
  acessadas no período.

### 5. Limitações a registrar no relatório

Inclua estas limitações no texto da AE III para dar rigor à análise:

- **Amostra por conveniência:** responde apenas quem viu a divulgação e decidiu
  participar. Os resultados representam o grupo respondente, e não toda a
  população de Guaratiba.
- **Sem identificação de respondentes:** por manter o formulário anônimo e sem
  login, não há trava técnica que impeça a mesma pessoa de enviar mais de uma
  resposta.
- **Contador de visualizações mede aberturas, não pessoas:** conforme a
  implementação do blog (`Postagens/Detalhes.cshtml.cs`) e a Política de
  Privacidade (`/Privacidade`), o contador apenas soma `1` no banco a cada
  abertura da postagem, sem usar cookie nem endereço IP. Recarregamentos de
  página, acessos do próprio administrador e robôs de busca também aumentam o
  número.
- **Totais acumulados:** o painel `/Admin` exibe o acumulado desde a publicação.
  Se alguma postagem ou modalidade for excluída durante a coleta, os totais do
  período ficam alterados.

### 6. Modelos de tabelas em Markdown para o relatório

Substitua os traços (`—`) pelos valores reais após encerrar a coleta.

#### Perfil e perguntas fechadas (exemplo: repetir para perguntas 1, 2, 3 e 6)

```markdown
| Opção | Respostas (n) | Percentual (%) |
|---|---:|---:|
| Menos de 18 | — | — |
| 18 a 24 | — | — |
| 25 a 34 | — | — |
| 35 a 44 | — | — |
| 45 a 59 | — | — |
| 60 ou mais | — | — |
| **Total** | **—** | **100%** |
```

#### Facilidade de uso do blog (pergunta 7)

```markdown
| Nota | Respostas (n) | Percentual (%) |
|---|---:|---:|
| 1 — Muito difícil | — | — |
| 2 | — | — |
| 3 | — | — |
| 4 | — | — |
| 5 — Muito fácil | — | — |
| Em branco | — | — |
| **Média geral (1 a 5)** | **—** | |
```

#### Interesse declarado × visualizações por modalidade no período

```markdown
| Modalidade | Menções no questionário (n) | % dos respondentes | Visualizações (início) | Visualizações (fim) | Visualizações no período |
|---|---:|---:|---:|---:|---:|
| Nome da modalidade A | — | — | — | — | — |
| Nome da modalidade B | — | — | — | — | — |
| Nenhuma / ainda não sei | — | — | — | — | — |
| Sem modalidade (blog) | — | — | — | — | — |
```

#### Postagens mais vistas no período (`/Admin`)

```markdown
| Título da postagem | Modalidade | Visualizações (início) | Visualizações (fim) | Visualizações no período |
|---|---|---:|---:|---:|
| Título da postagem 1 | — | — | — | — |
| Título da postagem 2 | — | — | — | — |
```

## LGPD e cuidados com os dados

O questionário foi desenhado para seguir o princípio da minimização da **Lei
Geral de Proteção de Dados Pessoais (LGPD, Lei nº 13.709/2018)** e acompanhar a
postura já adotada na Política de Privacidade do blog (`/Privacidade`):

- **Por que não coleta dados pessoais:** o formulário não pede nome, e-mail,
  telefone, CPF nem endereço, não exige login Google e mantém desativada a coleta
  de e-mails. A idade é perguntada apenas em faixas amplas, o que evita a
  identificação direta ou indireta de quem responde.
- **Atenção ao campo aberto (pergunta 8):** o único risco de entrada de dado
  pessoal é um participante escrever nome, telefone ou e-mail por conta própria
  na caixa de sugestões. Por isso, a pergunta alerta explicitamente contra isso,
  e o responsável deve revisar a coluna de sugestões e apagar qualquer dado
  pessoal acidental antes de tabular ou citar trechos no relatório.
- **Menores de 18 anos (LGPD, art. 14):** embora a coleta seja anônima, o texto
  inicial orienta que menores de 18 anos respondam apenas com a ciência do pai,
  da mãe ou do responsável legal.
- **Plataforma externa:** o formulário funciona nos servidores do Google Forms,
  sujeitos à Política de Privacidade do Google, mas o responsável pelo projeto
  recebe apenas as respostas anônimas na planilha.

### Como guardar e apagar a planilha ao fim da atividade

1. **Durante a coleta e a análise:** mantenha o formulário e a planilha do Google
   Sheets com acesso **Restrito** somente à conta do responsável. Não compartilhe
   por link público.
2. **No repositório e no relatório:** nunca suba a planilha bruta (nem arquivos
   `.csv` ou `.xlsx` com respostas individuais) para o repositório público no
   GitHub. Leve para o relatório da UNINTER apenas resultados agregados (tabelas,
   percentuais e resumos sem identificação).
3. **Ao encerrar a Atividade Extensionista III:** depois da entrega e aprovação
   final da disciplina, desative o recebimento de respostas no Google Forms,
   exclua o formulário e a planilha no Google Drive, esvazie a lixeira do Drive e
   apague eventuais cópias locais baixadas para o computador.
