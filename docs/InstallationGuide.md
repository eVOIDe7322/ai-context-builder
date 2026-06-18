# Guia de instalação local

Este projeto ainda não está publicado no npm. O comando global é disponibilizado por meio de `npm link`, que cria um link entre a instalação global do npm e esta cópia local do repositório.

O comando exposto pelo pacote é:

```text
create-ai-context
```

## Requisitos

- Node.js 18 ou mais recente.
- npm disponível no terminal.
- Uma cópia local deste repositório.

Verifique a instalação:

```bash
node --version
npm --version
```

## Entendendo o prefixo global

`npm link`, executado sem argumentos na raiz deste pacote, usa o prefixo global do npm.

Verifique o prefixo atual:

```bash
npm prefix -g
```

Em sistemas Unix, o executável é criado em `<prefix>/bin`. No Windows, ele é criado diretamente no diretório do prefixo.

Se esse diretório não estiver no `PATH`, o link poderá ser criado, mas o terminal não encontrará `create-ai-context`.

## Linux

### Opção recomendada: gerenciador de versões do Node.js

O npm recomenda instalar Node.js com um gerenciador de versões. Essa abordagem normalmente mantém Node.js, npm e pacotes globais dentro do diretório do usuário, evitando alterações em `/usr/local`.

Depois de instalar e ativar Node.js pelo gerenciador escolhido:

```bash
cd /caminho/para/ai-context-builder
npm link
create-ai-context --help
```

### Corrigir `EACCES` usando um prefixo do usuário

Se `npm prefix -g` retornar `/usr`, `/usr/local` ou outro diretório protegido, configure o npm para usar `~/.local`:

```bash
npm config set prefix "$HOME/.local"
```

Adicione o diretório de executáveis ao `PATH`.

Para Bash:

```bash
echo 'export PATH="$HOME/.local/bin:$PATH"' >> ~/.bashrc
source ~/.bashrc
```

Para Zsh:

```bash
echo 'export PATH="$HOME/.local/bin:$PATH"' >> ~/.zshrc
source ~/.zshrc
```

Confirme:

```bash
npm prefix -g
```

O resultado esperado é um caminho equivalente a:

```text
/home/seu-usuario/.local
```

Crie o link:

```bash
cd /caminho/para/ai-context-builder
npm link
```

Valide:

```bash
command -v create-ai-context
create-ai-context --help
```

Não use `sudo npm link` como correção padrão. Isso pode criar arquivos globais pertencentes ao usuário `root` e causar novos erros de permissão.

## macOS

As opções são as mesmas do Linux. Um gerenciador de versões do Node.js é a solução recomendada pelo npm.

Se a instalação atual usar um prefixo protegido, configure um prefixo do usuário:

```bash
npm config set prefix "$HOME/.local"
```

Se você usa Zsh, adicione o diretório ao `PATH`:

```bash
echo 'export PATH="$HOME/.local/bin:$PATH"' >> ~/.zshrc
source ~/.zshrc
```

Se você usa Bash:

```bash
echo 'export PATH="$HOME/.local/bin:$PATH"' >> ~/.bashrc
source ~/.bashrc
```

Depois:

```bash
cd /caminho/para/ai-context-builder
npm link
command -v create-ai-context
create-ai-context --help
```

Se o terminal ainda não encontrar o comando, feche e abra uma nova janela e confira:

```bash
echo "$PATH"
npm prefix -g
```

O caminho `<prefix>/bin` deve aparecer no `PATH`.

## Windows

No Windows, o prefixo global padrão do npm é `%AppData%\npm`, normalmente:

```text
C:\Users\seu-usuario\AppData\Roaming\npm
```

Esse comportamento é diferente de Linux e macOS; não configure `~/.local`.

### PowerShell

Entre na raiz do projeto:

```powershell
cd C:\caminho\para\ai-context-builder
npm link
```

Verifique:

```powershell
npm prefix -g
Get-Command create-ai-context
create-ai-context --help
```

### Prompt de Comando

```bat
cd C:\caminho\para\ai-context-builder
npm link
npm prefix -g
where create-ai-context
create-ai-context --help
```

### Se o comando não for encontrado

1. Execute `npm prefix -g`.
2. Abra **Configurações do sistema avançadas**.
3. Abra **Variáveis de Ambiente**.
4. Edite a variável `Path` do usuário.
5. Adicione o diretório retornado por `npm prefix -g`.
6. Feche e abra um novo PowerShell ou Prompt de Comando.
7. Execute novamente `Get-Command create-ai-context` ou `where create-ai-context`.

Se o prefixo estiver apontando para um diretório protegido por uma configuração personalizada, remova essa configuração e confira o padrão novamente:

```powershell
npm config delete prefix
npm prefix -g
```

## Uso depois da instalação

Aplicar o template no diretório atual:

```bash
create-ai-context
```

Aplicar em outro repositório:

```bash
create-ai-context --target /caminho/para/projeto
```

No PowerShell:

```powershell
create-ai-context --target C:\caminho\para\projeto
```

Ver o plano sem escrever:

```bash
create-ai-context --target /caminho/para/projeto --dry-run
```

Sobrescrever arquivos existentes:

```bash
create-ai-context --target /caminho/para/projeto --force
```

## Uso sem `npm link`

É possível executar diretamente pelo caminho do arquivo.

Linux e macOS:

```bash
node /caminho/para/ai-context-builder/bin/create-ai-context.mjs --help
```

Windows:

```powershell
node C:\caminho\para\ai-context-builder\bin\create-ai-context.mjs --help
```

## Atualização

O link aponta para o repositório local. Depois de atualizar o código com Git, não é necessário executar `npm link` novamente, desde que o nome do pacote e o campo `bin` não tenham mudado.

## Remoção

Em qualquer sistema:

```bash
npm unlink -g ai-context-builder
```

Confirme que o comando não está mais disponível.

Linux e macOS:

```bash
command -v create-ai-context
```

PowerShell:

```powershell
Get-Command create-ai-context
```

Prompt de Comando:

```bat
where create-ai-context
```

## Diagnóstico rápido

### `EACCES: permission denied`

O prefixo global aponta para um diretório no qual o usuário não pode escrever.

Linux e macOS:

- prefira um gerenciador de versões do Node.js; ou
- configure `npm config set prefix "$HOME/.local"` e atualize o `PATH`.

### `create-ai-context: command not found`

O diretório de executáveis do prefixo não está no `PATH`, ou `npm link` não terminou com sucesso.

Verifique:

```bash
npm prefix -g
```

Em Linux e macOS, confirme `<prefix>/bin`. No Windows, confirme o próprio `<prefix>`.

### Alterações no código não aparecem

Verifique para onde o comando aponta.

Linux e macOS:

```bash
command -v create-ai-context
```

PowerShell:

```powershell
Get-Command create-ai-context
```

Se houver uma instalação antiga com o mesmo comando, remova-a e execute `npm link` novamente na raiz deste projeto.

## Referências oficiais

- [npm link](https://docs.npmjs.com/cli/v11/commands/npm-link/)
- [Resolvendo erros `EACCES`](https://docs.npmjs.com/resolving-eacces-permissions-errors-when-installing-packages-globally/)
- [Pastas e prefixos usados pelo npm](https://docs.npmjs.com/cli/v11/configuring-npm/folders/)
- [Instalação do Node.js e npm](https://docs.npmjs.com/downloading-and-installing-node-js-and-npm/)
