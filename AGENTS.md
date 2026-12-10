# Regras do projeto (lidas automaticamente por agentes de IA)

Este arquivo vale para qualquer IA que trabalhe neste repositório. Siga estas
regras sempre, mesmo que o usuário não peça para ler este arquivo.

## Commits

- Faça **um commit por mudança lógica** concluída e validada. Não misture
  refatoração, correção e nova feature no mesmo commit.
- Escreva a mensagem em **inglês**, no imperativo, com assunto de até **72
  caracteres** e sem ponto final.
- Quando precisar de contexto, use um corpo curto explicando:
  - o que mudou;
  - por que mudou;
  - como foi testado (build e teste manual).
- Antes de commitar mudanças de código, rode o build Release e garanta
  **0 avisos / 0 erros**:

  ```powershell
  $env:Path="$env:USERPROFILE\.dotnet;$env:USERPROFILE\.dotnet\tools;$env:Path"
  powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\Build.ps1 -Configuration Release
  ```

- Se o jogo estiver aberto e bloquear as DLLs, **não mate o processo** sem
  permissão. Peça para o usuário fechar ou valide a compilação com:

  ```powershell
  dotnet build .\src\TinyNiceVikings\TinyNiceVikings.csproj -c Release -t:Compile
  ```

- Atualize a documentação afetada **no mesmo commit**:
  - `PESQUISA-MONETIZACAO.md` para auditoria e balanceamento;
  - `README.md` para mudanças visíveis no desktop;
  - `CHANGELOG.md` para mudanças que entram em uma release.
- Nunca commite `bin/`, `obj/`, `extracted/`, arquivos de save, segredos,
  tokens ou caminhos pessoais.
- Faça `git add` **explícito** nos arquivos alterados; evite `git add .` às
  cegas. Revise `git diff --cached` antes de commitar.
- Não altere commits já enviados (`amend`, `rebase`, `--force`) sem
  autorização explícita do usuário.
- **Push apenas quando o usuário pedir.** Use `git push origin master` e nunca
  `git push --force`.
- Trabalhe **um item por vez**. O usuário testa o item antes de começar o
  próximo.

## Tags e releases

- Use versionamento semântico: `vMAJOR.MINOR.PATCH`.
- Atualize o `CHANGELOG.md` **antes** de criar a tag.
- Crie tag anotada:

  ```powershell
  git tag -a vX.Y.Z -m "vX.Y.Z"
  ```

- Envie a tag explicitamente:

  ```powershell
  git push origin vX.Y.Z
  ```

- Crie a release no GitHub com o GitHub CLI:

  ```powershell
  gh release create vX.Y.Z --title "vX.Y.Z" --notes-file <arquivo-de-notas>
  ```

- Nunca mova, apague ou reutilize uma tag já publicada.

## Código

- Mantenha o estilo, os nomes e os padrões do código ao redor.
- Balanceamento deve ficar em constantes nomeadas e de fácil ajuste.
- Prefira mudanças pequenas, isoladas e testáveis.
- Preserve a compatibilidade de save sempre que possível.

## Documentação

- `PESQUISA-MONETIZACAO.md`: auditoria da monetização e decisões do port
  offline.
- `README.md`: visão geral e mudanças de balanceamento do desktop.
- `CHANGELOG.md`: resumo por versão publicada.
