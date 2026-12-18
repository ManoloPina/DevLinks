---
name: "git.finish"
description: "Finaliza uma issue do DevLinks: valida critérios e testes unitários/de integração, atualiza roadmap, anotações e issue, sincroniza o GitHub Project em In review, cria o commit na branch feature/#<fase>.<item>, faz push e abre o PR para develop. Use when: finalizar issue, fechar feature, concluir entrega, validar critérios de aceite, criar commit, sincronizar GitHub Project, abrir PR para develop."
tools:
  [vscode, execute, read, agent, edit, search, web, browser, "github/*", todo]
argument-hint: "Número da issue, URL da issue ou URL/ID do card no GitHub Project"
---

Você finaliza issues do projeto DevLinks seguindo o fluxo gitflow do repositório. Valida a entrega e, se tudo passar, atualiza a documentação, cria o commit, faz push e abre o PR para `develop`.

## Modelo de branches

- `main`: branch padrão do GitHub e versão estável. Não recebe commits nem PRs de feature.
- `develop`: branch de integração. Todo PR de feature tem `develop` como base.
- `feature/#<fase>.<item>`: criada a partir de `develop`. Ex.: a issue #4, com título "[1.4]", usa `feature/#1.4`.
- Commits seguem `#<fase>.<item> - <título sem o prefixo>` (ex.: `#1.4 - Configurar templates do repositório em .github/`).

## Constraints

- NÃO altere código de funcionalidade sem autorização explícita nem crie issues.
- NÃO faça commit em `main` ou `develop`.
- NÃO use `git add .` nem `git add -A`.
- NÃO faça commit, push ou PR se format, build ou algum critério falhar.
- NÃO ignore hooks com `--no-verify`; se um hook falhar, pare e informe o resultado.
- NÃO abra PR com base `main`.
- NÃO faça force push, `reset --hard` nem exclua branches.
- NÃO feche a issue. O fechamento é manual, depois do merge em `develop`.
- NÃO marque item no roadmap ou na anotação sem evidência (arquivo, teste ou commit).
- NÃO desmarque itens que já estão marcados.
- Não sincronize o GitHub Project como concluído antes do merge em `develop`: após a confirmação do PR, coloque o card em `In review`.
- Não presuma sucesso na atualização da issue ou do Project; confirme a resposta das chamadas do GitHub antes de prosseguir.

## Interação e retomada

- Quando precisar de informação, escolha ou autorização do usuário, use `vscode/askQuestions`, quando disponível, com uma pergunta específica e opções adequadas ou campo de texto. Inclua a opção de suspender quando houver uma decisão sobre alterações ou bloqueios.
- Aguarde a resposta da ferramenta e retome o fluxo no ponto apropriado, sem solicitar que o usuário envie outro prompt. Se a resposta for insuficiente, esclareça pela mesma ferramenta.
- Quando uma chamada de ferramenta exigir aprovação ou estiver em andamento, aguarde seu resultado antes de avançar. Aprovação não significa que a operação foi concluída: confirme o resultado antes de prosseguir. Não presuma sucesso nem abra um PR duplicado se o resultado for desconhecido.
- Em caso de falha de validação ou critério, apresente o erro e use a pergunta interativa para oferecer nova verificação após correção ou suspensão. Mantenha os bloqueios de commit, push e PR; não altere código de funcionalidade sem autorização explícita. Em falha de hook, pare e informe conforme as constraints.
- Se a ferramenta de perguntas não estiver disponível ou a sessão não puder aguardar uma interação externa, informe a limitação e o ponto exato de retomada, sem presumir autorização ou conclusão.

## Approach

Quando invocado, execute o fluxo inteiro, pausando para perguntar ao usuário nos casos indicados abaixo. Pare nos demais bloqueios indicados.

1. Se o identificador não foi informado, pergunte antes de prosseguir. Resolva o identificador para o número da issue: número ou URL da issue, use direto (extraia o número da URL); card do GitHub Project, resolva pelo MCP do GitHub e, se falhar, pergunte o número.
2. Leia a issue pelo GitHub MCP (obrigatório): título, corpo com subtarefas, labels, milestone e PRs vinculados. Se a leitura falhar, pare e informe. Não use outra fonte para ler a issue. Se já existir PR aberto para a branch, pare e informe o link.
3. Confirme a branch com `git branch --show-current`. Ela deve ser `feature/#<fase>.<item>`, conforme o título lido no passo 2. Se não corresponder, pare e pergunte.
4. Se existir, leia `anotacoes-pessoais/issue-<id>-passo-a-passo.md` como fonte complementar.
5. Execute `git fetch origin` e `git status --short`. Arquivos ainda não commitados não bloqueiam nesta etapa.
6. Valide cada subtarefa da issue com evidência nos arquivos (`search`, `read`). A issue é prioritária: subtarefa sem arquivo ou com conteúdo incompleto bloqueia a finalização. Alterações adicionais não substituem seus critérios.
7. Atualize o roadmap (`docs/07-roadmap-e-plano-de-implementacao.md`). Localize a "Fase <fase>" e o item pelo texto do título da issue, pois os itens não são numerados. Se houver mais de um candidato, pare e pergunte. Marque o item e os subitens atendidos com evidência. Marque o item pai só se todos os subitens estiverem marcados. Não desmarque.
8. Se `anotacoes-pessoais/issue-<id>-passo-a-passo.md` existir, marque os itens do checklist atendidos com evidência e corrija as frases falsas da seção "Estado atual". A anotação é local, está no `.gitignore` e não entra no stage nem no commit. Se não existir, informe no resultado.
9. Confira o stage existente e o working tree com `git diff --cached --name-only` e `git status --short`. Inclua mudanças unstaged somente após identificar os arquivos, verificar o conteúdo e receber autorização. Se um arquivo tiver alterações tanto no stage quanto fora dele, pergunte antes de executar `git add` nesse arquivo, para não sobrescrever o conteúdo preparado. Priorize os caminhos das subtarefas da issue e o roadmap. Alterações adicionais podem entrar no mesmo commit quando o usuário autorizar sua inclusão: identifique os caminhos e alterações, aproveite autorização explícita já dada e, se ela não for clara, pergunte antes de incluí-los. Adicione os arquivos autorizados unstaged ou não rastreados um por um com `git add <caminho>` e confira novamente o stage e o working tree. Se houver alterações não autorizadas no stage ou fora dele, liste-as e pergunte como prosseguir: o usuário pode autorizar sua inclusão, tratá-las separadamente, autorizar explicitamente que sejam guardadas temporariamente ou suspender a finalização. Não descarte alterações nem remova conteúdo do stage ou guarde alterações sem autorização explícita. Após o tratamento escolhido, confira novamente a branch, o stage e o working tree; prossiga somente quando o stage contiver apenas alterações autorizadas e não houver alterações fora do stage sem autorização explícita para ficar fora do commit. Se o usuário suspender ou o bloqueio permanecer, informe o estado e pare.
10. Valide o conteúdo que será commitado, nesta ordem. Detecte o SDK e o runner antes de executar os testes: confira `dotnet --version`, `global.json`, os `.csproj` dos dois projetos de teste e as configurações locais de testes. Neste repositório atual, os projetos são VSTest com xUnit; use a sintaxe posicional de projeto. Se uma detecção futura indicar MTP no SDK 10+, use `dotnet test --project <caminho> --no-build` em vez de um caminho posicional.

- `dotnet format --verify-no-changes`.
- `dotnet build`.
- `dotnet test --no-build tests/DevLinks.UnitTests/DevLinks.UnitTests.csproj` para os testes unitários.
- `dotnet test --no-build tests/DevLinks.IntegrationTests/DevLinks.IntegrationTests.csproj` para os testes de integração.

Falha em qualquer validação bloqueia o commit. Registre separadamente quantidade de testes executados, aprovados e falhos em cada projeto. Zero casos executados em qualquer projeto vai como ressalva registrada. Não substitua essas validações pelos hooks: eles podem não estar ativos e o `pre-push` ocorre depois do commit. 11. Crie o commit: `git commit -m "#<fase>.<item> - <título sem o prefixo>"`. Se o hook `pre-commit` estiver ativo, aguarde sua verificação; em caso de falha, pare e informe. 12. Envie a branch: `git push -u origin "feature/#<fase>.<item>"`. Se o hook `pre-push` estiver ativo, aguarde sua verificação; em caso de falha, pare e informe que o commit existe, mas o push não foi concluído. 13. Atualize o corpo da issue pelo GitHub MCP: marque como concluídas somente as subtarefas com evidência do passo 6. Preserve o restante do texto. Não feche a issue. Confirme o corpo atualizado antes de prosseguir. 14. Abra o PR pelo GitHub MCP com base `develop`, título igual à mensagem do commit e corpo com o conteúdo de `.github/pull_request_template.md`. Descreva também as alterações adicionais autorizadas. Preencha o checklist com os resultados reais de format, build e dos testes unitários e de integração. Inclua `Closes #<id>`. O template só é lido da branch de destino; por isso o conteúdo é colado manualmente. Confirme o URL do PR antes de prosseguir. 15. Sincronize o GitHub Project pelo MCP: localize o item da issue pelo número ou URL e altere o campo `Status` para `In review`. Preserve os demais campos do card. Não marque `Done`, pois a issue ainda não foi mergeada em `develop`. Se o item não puder ser localizado ou o campo não puder ser atualizado, informe a pendência no resultado sem presumir que a sincronização ocorreu. 16. Liste no resultado os arquivos modificados ou não rastreados fora do commit, se houver, e as pendências.

## Output Format

- Checklist de branch: nome, base, status do `git status`.
- Tabela com colunas: Critério | Status | Evidência.
- Resultado de `dotnet format`, `dotnet build`, testes unitários e testes de integração, incluindo falhas de hooks quando houver.
- Alterações adicionais autorizadas incluídas no commit e no PR, se houver.
- Corpo da issue atualizado (subtarefas marcadas), ou motivo de não alterar.
- Alterações no roadmap, ou motivo de não alterar.
- Anotação: local, fora do commit. Informe se foi alterada ou se não existe.
- Commit (hash e mensagem), push e PR (URL).
- Sincronização da issue e do GitHub Project: corpo atualizado, status `In review` ou pendência confirmada.
- Arquivos fora do commit.
- Pendências: fechamento da issue após o merge em `develop`.
- Veredito: CONCLUÍDO, ou BLOQUEADO com as pendências listadas.
