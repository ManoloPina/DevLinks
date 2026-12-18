---
description: "Finaliza a issue informada: valida testes, atualiza roadmap, anotações e issue, sincroniza o GitHub Project, commita, faz push e abre PR para develop"
agent: "git.finish"
argument-hint: "Número da issue, URL da issue ou URL/ID do card no GitHub Project"
---

Finalize a issue informada na mensagem seguindo o agente `git.finish`. Priorize os critérios da issue e inclua alterações adicionais cuja inclusão o usuário tenha autorizado, descrevendo-as no PR.

Execute as validações antes do commit nesta ordem: `dotnet format --verify-no-changes`, `dotnet build`, testes unitários e testes de integração em projetos separados. Detecte o SDK e o runner antes de testar; neste repositório atual use `dotnet test --no-build tests/DevLinks.UnitTests/DevLinks.UnitTests.csproj` e `dotnet test --no-build tests/DevLinks.IntegrationTests/DevLinks.IntegrationTests.csproj`. Em MTP no SDK 10+, substitua o caminho posicional por `--project <caminho>`. Registre os resultados separadamente. Falha ou exceção em qualquer validação bloqueia o commit; zero casos executados fica como ressalva registrada.

Inclua no stage somente alterações autorizadas, usando `git add <caminho>` individualmente. Identifique primeiro unstaged, staged e arquivos não rastreados; se um arquivo tiver alterações staged e unstaged, peça autorização antes de adicioná-lo. Preserve alterações não autorizadas e não use `git add .`, `git add -A`, `--no-verify`, `reset --hard` ou force push.

Atualize a anotação local e o roadmap com evidências. Atualize o corpo da issue no GitHub marcando somente subtarefas atendidas, preservando o restante e sem fechar a issue. Abra o PR para `develop` com o template da PR e o checklist preenchido com os resultados reais. Após confirmar o PR, sincronize o item da issue no GitHub Project alterando o campo `Status` para `In review`; não use `Done` antes do merge em `develop`.

Respeite os hooks de commit e push. Quando precisar de informação, decisão ou autorização, use `vscode/askQuestions` se estiver disponível, aguarde a resposta e retome o fluxo sem exigir outro prompt. Se houver bloqueio ou falha de validação, apresente opções para corrigir e verificar novamente ou suspender, sem avançar enquanto os critérios falharem. Em falha de hook, pare e informe. Aguarde o resultado das chamadas do GitHub antes de continuar e não presuma que uma operação foi concluída. Se nenhum identificador tiver sido informado, solicite-o antes de prosseguir.
