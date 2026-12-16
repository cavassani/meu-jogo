
# Regras do projeto

## Projeto
Jogo de plataforma 2D com estética pixel art.
Engine: Godot 4 .NET.
Linguagem principal: C#.

## Arquitetura
- Priorizar código modular e reutilizável.
- Evitar classes excessivamente grandes.
- Separar lógica, dados e apresentação.
- Utilizar composição de Nodes quando apropriado.
- Utilizar Resources para configurações reutilizáveis.
- Evitar dependências desnecessárias.

## C# e Godot
- Utilizar APIs compatíveis com a versão do Godot.
- Respeitar os padrões de nomenclatura C#.
- Utilizar sinais do Godot quando apropriado.
- Evitar lógica pesada dentro de _Process.
- Utilizar _PhysicsProcess para lógica física.
- Não criar sistemas sem explicar sua finalidade.

## Desenvolvimento
- Antes de modificar arquivos, analisar a arquitetura existente.
- Não substituir arquivos inteiros sem necessidade.
- Explicar as alterações realizadas.
- Identificar possíveis efeitos colaterais.
- Compilar o projeto após alterações relevantes.
- Não remover funcionalidades existentes sem autorização.

## Pixel Art
- Preservar a consistência de resolução.
- Evitar escalonamento com interpolação linear.
- Priorizar filtragem nearest-neighbor.
- Manter separação entre sprites, animações e lógica.

## Documentação
- Registrar decisões arquiteturais.
- Manter GAME_DESIGN.md atualizado.
- Registrar sistemas implementados.
- Não inventar funcionalidades que não foram aprovadas.
