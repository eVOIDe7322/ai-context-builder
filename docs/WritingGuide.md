# Guia para escrever arquivos `.agents/*.md`

Este guia descreve como transformar o template neutro em contexto útil para um repositório real.

## Princípio central

Um arquivo de contexto deve mudar decisões concretas do agente. Se o texto apenas repete recomendações universais, ele aumenta o volume de contexto sem reduzir incerteza.

Escreva regras baseadas em evidências do repositório:

- caminhos que existem;
- comandos que podem ser executados;
- interfaces e limites visíveis no código;
- convenções repetidas em exemplos representativos;
- decisões documentadas e ainda válidas.

## Escolha do arquivo

Use arquivos de tarefa para instruções sobre como trabalhar:

- implementação;
- revisão;
- testes;
- depuração;
- refatoração;
- decisões arquiteturais.

Use arquivos de domínio para instruções sobre onde e sob quais restrições trabalhar:

- arquitetura compartilhada;
- infraestrutura;
- backend;
- frontend;
- documentação.

Quando uma regra se aplicar somente a uma feature, considere criar um arquivo específico e adicioná-lo ao roteamento do `AGENTS.md`. Não coloque detalhes locais em um documento global.

## Estrutura obrigatória

### `Read when`

Defina sinais objetivos para carregar o arquivo. Cite tipos de mudança, áreas afetadas ou decisões que exigem esse contexto.

Evite:

```md
- Read this file when it is useful.
```

Prefira:

```md
- Changing the public request or response contract.
- Modifying files under `verified/path/`.
```

### `Do not read when`

Delimite tarefas semelhantes que não precisam deste contexto. Isso evita carregar documentos por associação vaga.

Exemplo:

```md
- Documentation-only changes that do not alter executable examples.
- Internal refactoring with no contract change.
```

### `Affected paths`

Liste caminhos reais e relativos à raiz. Use o menor padrão que represente corretamente o escopo.

Evite manter `src/...` depois de adaptar o template. Substitua por caminhos confirmados, por exemplo:

```md
- `app/features/orders/...`
- `test/orders/...`
```

Se o projeto não possuir um caminho aplicável, remova a entrada em vez de inventá-la.

### `Rules`

Escreva regras atômicas, verificáveis e orientadas a decisões.

Uma boa regra indica pelo menos um destes elementos:

- o padrão existente que deve ser seguido;
- o limite que não deve ser atravessado;
- o contrato que deve ser preservado;
- a fonte de verdade que deve ser consultada;
- a condição que exige atualização adicional.

Evite termos sem critério observável, como “limpo”, “robusto”, “adequado” ou “melhor”, salvo quando o documento explica como verificar essas propriedades.

### `Validation`

Liste verificações proporcionais à mudança. Prefira comandos reais e resultados observáveis.

Exemplo:

```md
- Run the repository's verified unit test command.
- Confirm the changed public example produces the documented output.
```

Não declare um comando antes de confirmar que ele existe e é suportado pelo projeto.

### `Grounding rules`

Mantenha as regras de grounding do template. Elas impedem que exemplos e placeholders sejam tratados como estrutura real.

Adicione regras locais quando houver uma fonte de verdade clara, mas não remova a obrigação de verificar nomes, caminhos e comandos.

## Nível de detalhe

O documento deve ser curto o suficiente para ser lido sob demanda e completo o suficiente para evitar redescobrir a mesma decisão.

Inclua:

- exceções recorrentes;
- compatibilidade obrigatória;
- ordem de operações importante;
- arquivos que precisam mudar juntos;
- validações específicas;
- exemplos reais curtos.

Não inclua:

- explicações introdutórias longas;
- tutoriais da tecnologia usada;
- cópias extensas de código;
- regras que já são impostas automaticamente por ferramentas;
- preferências pessoais sem adoção consistente no projeto;
- inventários que podem ser obtidos com uma busca simples e mudam com frequência.

## Evite conflitos

Cada regra deve ter um proprietário claro. Quando duas áreas precisam da mesma instrução:

1. Coloque a regra no arquivo de maior escopo realmente aplicável.
2. Nos arquivos específicos, referencie a regra sem duplicar seu texto.
3. Se houver exceção, documente a condição exata e a prioridade.
4. Atualize o roteamento no `AGENTS.md` se um novo arquivo for necessário.

## Processo recomendado

1. Inspecione a estrutura e os comandos do repositório.
2. Preencha `.agents/FeatureLocations.md`.
3. Remova domínios sem uso.
4. Substitua todos os caminhos genéricos.
5. Adicione somente regras confirmadas por código ou documentação válida.
6. Teste o roteamento com tarefas reais.
7. Revise os documentos quando caminhos, comandos ou contratos mudarem.

## Checklist de revisão

Antes de aceitar um arquivo `.agents/*.md`, confirme:

- O gatilho de leitura é objetivo.
- O arquivo também informa quando não deve ser lido.
- Todos os caminhos existem.
- As regras afetam decisões concretas.
- As validações podem ser executadas ou observadas.
- Não há tecnologia ou estrutura presumida sem evidência.
- O conteúdo não duplica outro documento.
- Placeholders do template foram removidos ou estão claramente marcados.
