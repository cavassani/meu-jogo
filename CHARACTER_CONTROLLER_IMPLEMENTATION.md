# Implementação do Controlador de Personagem para Godot 4

## Arquitetura Proposta

A implementação segue uma arquitetura modular e eficiente com as seguintes classes:

### 1. CharacterSettings (Resource)
- Armazena todas as configurações do personagem
- Permite ajuste dinâmico durante o desenvolvimento
- Utiliza `[GlobalClass]` para fácil acesso no editor

### 2. CharacterController (CharacterBody2D)
- Classe principal com lógica de movimento
- Usa `IsOnFloor()` para detecção confiável de chão
- Implementa coyote time e jump buffer
- Integra com `MoveAndSlide()` para física correta

## Hierarquia de Nodes no Godot

```
Player (Node2D)
├── CharacterBody2D (CharacterController)
│   ├── Sprite2D (Visual)
│   ├── CollisionShape2D (Colisão)
│   └── Area2D (Opcional para detecção de chão, mas não necessário)
```

## Uso Correto de APIs Godot

### CharacterBody2D
- Herda de `CharacterBody2D` para movimento com física
- Usa `IsOnFloor()` para detecção confiável de chão
- Utiliza `MoveAndSlide()` para movimento físico correto

### MoveAndSlide
- Função principal para movimento com colisão
- Trata automaticamente das interações físicas
- Não precisa ser chamada manualmente em cada frame

## Mecânicas Implementadas

### Movimento Horizontal
- Aceleração com `MoveToward()` quando há input
- Desaceleração com `MoveToward()` quando não há input e está no chão
- Velocidade máxima configurável

### Gravidade
- Força aplicada continuamente quando não está no chão
- Configurável através de `CharacterSettings`

### Pulo Variável
- Força de pulo configurável
- Coyote time: permite pular após sair do chão
- Jump buffer: armazena entrada de pulo para uso imediato

## Temporizadores

### Coyote Time
- Tempo durante o qual o personagem pode pular após sair do chão
- Reseta quando entra em contato com o chão
- Permite pulos mais intuitivos e tolerantes a pequenos erros de timing

### Jump Buffer
- Armazena entrada de pulo por um curto período
- Permite pular mesmo que tenha saído do chão recentemente
- Melhora a experiência do jogador

## Implementação de Pulo Variável

O pulo é implementado com força fixa, mas pode ser estendido para:
- Pulo com força variável baseada no tempo pressionado (não implementado aqui)
- Duplo pulo (não implementado aqui)

## Armadilhas Comuns e Soluções

### 1. Detecção de Chão Ineficiente
**Problema:** Usar Area2D para detecção de chão pode causar problemas de performance.
**Solução:** Usar `IsOnFloor()` da API do Godot que é otimizada.

### 2. Movimento Instável
**Problema:** Valores de aceleração muito altos podem causar movimento instável.
**Solução:** Testar valores com `delta` para manter consistência entre frames.

### 3. Pulo Não Funciona Corretamente
**Problema:** Coyote time e jump buffer mal configurados.
**Solução:** Ajustar os valores de duração para uma experiência agradável.

## Configuração no Godot

1. Criar Node2D "Player"
2. Adicionar CharacterBody2D como filho
3. Adicionar Sprite2D e CollisionShape2D
4. Criar instância de CharacterSettings
5. Atribuir ao CharacterController
6. Configurar Input Map:
   - move_left (tecla A)
   - move_right (tecla D)
   - jump (tecla Espaço)

## Testes Recomendados

1. Verificar movimento horizontal com aceleração/desaceleração
2. Testar pulo com coyote time
3. Validar jump buffer
4. Confirmar detecção de chão com `IsOnFloor()`
5. Ajustar valores para experiência agradável