# Arquitetura do Controlador de Personagem

## Visão Geral

Este controlador implementa um sistema de movimento de personagem 2D com as seguintes características:
- Movimento horizontal com aceleração e desaceleração
- Gravidade configurável
- Pulo com altura variável
- Coyote Time (tempo para pular após sair do chão)
- Jump Buffer (armazenamento de entrada de pulo)
- Detecção de chão

## Estrutura de Classes

### CharacterSettings
Classe de recurso que contém todas as configurações do personagem:
- MaxSpeed: Velocidade máxima horizontal
- Acceleration: Taxa de aceleração
- Deceleration: Taxa de desaceleração
- Gravity: Força da gravidade
- JumpForce: Força do pulo
- CoyoteTimeDuration: Duração do coyote time
- JumpBufferDuration: Duração do jump buffer

### CharacterController
Classe principal que implementa a lógica de movimento:
- Gerencia o estado de chão (IsGrounded)
- Implementa movimento horizontal com aceleração/desaceleração
- Aplica gravidade
- Controla coyote time e jump buffer
- Integra com as configurações do CharacterSettings

### GroundDetector
Classe auxiliar para detecção de chão:
- Conecta-se aos sinais BodyEntered/BodyExited
- Atualiza o estado IsGrounded no CharacterController

## Como Configurar a Cena no Godot

1. Crie um Node2D chamado "Player"
2. Adicione um CharacterBody2D como filho
3. Adicione um Sprite2D como visual do personagem
4. Adicione um CollisionShape2D para colisão
5. Adicione um Area2D chamado "GroundDetector" como filho do CharacterBody2D
6. Crie uma instância de CharacterSettings e atribua-a ao CharacterController
7. Configure as ações no Input Map:
   - move_left (tecla A)
   - move_right (tecla D)
   - jump (tecla Espaço)

## Funcionalidades Implementadas

### Movimento Horizontal
- O personagem acelera na direção do input
- Desacelera quando não há input e está no chão
- Velocidade máxima configurável

### Gravidade
- Força de gravidade aplicada continuamente
- Configurável através do CharacterSettings

### Pulo
- Pulo com força variável
- Possibilidade de pular após sair do chão (coyote time)
- Armazenamento de entrada de pulo (jump buffer)

### Detecção de Chão
- Usa Area2D para detectar colisões com o chão
- Atualiza estado IsGrounded automaticamente

## Possíveis Problemas e Soluções

### Problema: Personagem não pula após sair do chão
**Solução:** Verifique se o coyote time está configurado corretamente e se o GroundDetector está funcionando.

### Problema: Movimento instável
**Solução:** Ajuste os valores de aceleração/desaceleração para valores mais suaves.

### Problema: Pulo não funciona com jump buffer
**Solução:** Confirme que a entrada de pulo está sendo registrada corretamente e o jump buffer está sendo atualizado.