# ai-context-builder

Template mínimo para gerar uma estrutura modular de contexto para agentes de IA em outros repositórios Git.

O projeto cria um `AGENTS.md` na raiz e documentos especializados em `.agents/`. Esses arquivos orientam o agente sobre quais instruções carregar para cada tarefa, sem impor linguagem, framework, banco de dados ou estilo arquitetural.

## O que é o `cleanTemplate`

`cleanTemplate` é o único template incluído neste MVP. Ele fornece:

- um `AGENTS.md` curto, usado como roteador;
- uma política de carregamento de contexto;
- um mapa editável de features e caminhos;
- instruções separadas por tipo de tarefa;
- instruções separadas por domínio geral.

O conteúdo é deliberadamente neutro. Depois da geração, cada repositório deve adaptar os arquivos à sua estrutura, aos seus comandos e às suas convenções reais.

## Template .NET Clean Architecture

O repositório também inclui
[`templates/dotnet-clean-architecture`](templates/dotnet-clean-architecture),
um template nativo do `dotnet new` com Clean Architecture, CQRS simples, EF
Core, Dapper, paginação, testes, Docker e CI.

```bash
cd templates/dotnet-clean-architecture
dotnet new install .
dotnet new clean-cqrs-api -n MinhaEmpresa.MinhaApi
```

Use o `dotnet new` para esse template, pois ele substitui corretamente nomes de
solução, projetos e namespaces.

## Por que usar contexto modular

Um único documento grande tende a misturar regras que não se aplicam a todas as tarefas. A estrutura modular permite:

- carregar somente o contexto relevante;
- reduzir instruções conflitantes;
- manter regras próximas ao assunto que elas governam;
- atualizar uma área sem reescrever todo o contexto;
- deixar explícito quando o agente deve ou não ler cada documento.

## Requisitos

- Node.js 18 ou mais recente.
- Nenhuma dependência externa.

## Instalação local

Este pacote ainda não está publicado no npm. Para disponibilizar o comando globalmente a partir deste repositório, execute:

```bash
cd /caminho/para/ai-context-builder
npm link
```

O `npm link` registra globalmente o comando `create-ai-context`, apontando para esta cópia local. Ele não publica nem envia o pacote para o npm.

Antes de executar, você pode verificar onde o npm criará o link:

```bash
npm prefix -g
```

### Linux e macOS: erro `EACCES`

Se o prefixo estiver em um diretório protegido, como `/usr/local`, `npm link` pode falhar com `EACCES`. Não é necessário usar `sudo`. Configure um prefixo pertencente ao seu usuário:

```bash
npm config set prefix "$HOME/.local"
```

Adicione `~/.local/bin` ao `PATH`.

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

Depois, volte à raiz deste projeto e execute:

```bash
npm link
```

O npm recomenda como solução principal instalar Node.js por meio de um gerenciador de versões, pois ele normalmente mantém instalações globais dentro do diretório do usuário.

### Windows

No PowerShell ou Prompt de Comando, entre na raiz do projeto:

```powershell
cd C:\caminho\para\ai-context-builder
npm link
```

No Windows, o prefixo global padrão do npm é `%AppData%\npm`. Esse diretório deve estar no `PATH`. Verifique com:

```powershell
npm prefix -g
Get-Command create-ai-context
```

Se o comando não for encontrado, adicione o caminho retornado por `npm prefix -g` à variável de ambiente `Path` do usuário e abra um novo terminal.

Confirme a instalação:

```bash
create-ai-context --help
```

Depois disso, o comando pode ser executado de qualquer diretório. Alterações locais em `bin/create-ai-context.mjs` entram em vigor sem reinstalação.

Consulte [docs/InstallationGuide.md](docs/InstallationGuide.md) para instruções detalhadas de Linux, macOS e Windows, diagnóstico de permissões e remoção.

Para remover o link global:

```bash
npm unlink -g ai-context-builder
```

## Uso global

Entre no repositório que receberá os arquivos e execute:

```bash
cd /caminho/para/meu-projeto
create-ai-context
```

Sem `--target`, a CLI usa o diretório atual.

Também é possível indicar outro repositório:

```bash
create-ai-context --target /caminho/para/meu-projeto
```

## Uso direto com Node.js

Se não quiser usar `npm link`, execute o arquivo pelo caminho completo:

```bash
node /caminho/para/ai-context-builder/bin/create-ai-context.mjs
```

Exiba a ajuda:

```bash
create-ai-context --help
```

Gere os arquivos no diretório atual:

```bash
create-ai-context
```

### Escolher o repositório alvo

Use `--target` com um caminho relativo ou absoluto:

```bash
create-ai-context --target ../meu-projeto
```

Se `--target` não for informado, a CLI usa o diretório atual.

### Escolher o template

Use `--template` para selecionar um diretório dentro de `templates/`:

```bash
create-ai-context --template cleanTemplate
```

O padrão é `cleanTemplate`. A CLI valida o nome e lista os templates disponíveis quando ele não existe.

### Visualizar sem escrever

Use `--dry-run` para inspecionar o plano:

```bash
create-ai-context --target ../meu-projeto --dry-run
```

Nenhum arquivo ou diretório é criado nesse modo.

### Sobrescrever arquivos existentes

Por padrão, arquivos existentes são preservados e marcados como `skipped`. Use `--force` para substituí-los:

```bash
create-ai-context --target ../meu-projeto --force
```

Revise alterações locais antes de usar `--force`, pois o conteúdo existente será sobrescrito.

## Como escrever bons arquivos `.agents/*.md`

Cada documento deve responder claramente:

- quando ele deve ser lido;
- quando ele não deve ser lido;
- quais caminhos ele afeta;
- quais regras concretas devem ser seguidas;
- como validar a tarefa antes de concluí-la.

Prefira nomes, caminhos e comandos confirmados no próprio repositório. Regras devem ser verificáveis e específicas, como “execute o comando documentado em `scripts/`” ou “mantenha a interface pública compatível”, em vez de frases vagas como “escreva código de qualidade”.

Consulte [docs/WritingGuide.md](docs/WritingGuide.md) para orientações detalhadas e [docs/Examples.md](docs/Examples.md) para exemplos.

## Como evitar documentos genéricos demais

Não repita boas práticas universais em todos os arquivos. Um documento útil registra decisões locais que mudam a forma de executar uma tarefa.

Antes de adicionar uma regra, confirme:

1. Ela afeta decisões reais do agente?
2. O escopo está claro?
3. Existe um caminho, comando, interface ou exemplo verificável?
4. A regra pertence a este documento, e não a outro mais específico?
5. O texto informa como validar o resultado?

Remova regras obsoletas e não use os exemplos do template como evidência da estrutura real do projeto.

## Evolução manual em cada projeto

Depois de aplicar o template:

1. Preencha `.agents/FeatureLocations.md` com features e caminhos existentes.
2. Remova documentos de domínio que não sejam úteis.
3. Adicione regras confirmadas pela base de código.
4. Substitua caminhos genéricos por caminhos reais.
5. Registre comandos reais de build, teste, lint e validação.
6. Crie novos documentos apenas quando houver um contexto distinto e recorrente.
7. Mantenha o `AGENTS.md` como roteador curto; detalhes devem permanecer nos arquivos especializados.

## Licença

MIT. Consulte [LICENSE](LICENSE).
