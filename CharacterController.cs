using Godot;

/// <summary>
/// Controlador de personagem para jogos de plataforma 2D com Godot 4.
/// Implementa movimento com aceleração, desaceleração, gravidade e mecânicas de pulo avançadas.
/// </summary>
public partial class CharacterController : CharacterBody2D
{
    /// <summary>
    /// Configurações do personagem.
    /// </summary>
    [Export]
    public CharacterSettings Settings { get; set; }
    
    /// <summary>
    /// Velocidade horizontal atual.
    /// </summary>
    private float _velocityX;
    
    /// <summary>
    /// Velocidade vertical atual.
    /// </summary>
    private float _velocityY;
    
    /// <summary>
    /// Timer para coyote time (tempo para pular após sair do chão).
    /// </summary>
    private float _coyoteTime;
    
    /// <summary>
    /// Timer para jump buffer (armazenamento de entrada de pulo).
    /// </summary>
    private float _jumpBuffer;
    
    public override void _Ready()
    {
        if (Settings == null)
        {
            GD.PrintErr("CharacterSettings não foi atribuído ao CharacterController!");
        }
    }
    
    public override void _PhysicsProcess(double delta)
    {
        HandleInput(delta);
        ApplyGravity(delta);
        
        // MoveAndSlide deve ser chamado após atualizar a velocidade
        MoveAndSlide();
        
        // Atualiza os temporizadores após MoveAndSlide()
        UpdateTimers(delta);
    }
    
    /// <summary>
    /// Processa a entrada do jogador.
    /// </summary>
    private void HandleInput(double delta)
    {
        // Movimento horizontal
        float direction = Input.GetAxis("move_left", "move_right");
        
        if (direction != 0)
        {
            // Aceleração quando há input
            _velocityX = Mathf.MoveToward(_velocityX, direction * Settings.MaxSpeed, Settings.Acceleration * (float)delta);
        }
        else
        {
            // Desaceleração quando não há input e está no chão
            if (IsOnFloor())
            {
                _velocityX = Mathf.MoveToward(_velocityX, 0, Settings.Deceleration * (float)delta);
            }
        }
        
        // Pulo
        if (Input.IsActionPressed("jump"))
        {
            // Armazena o input de pulo para jump buffer
            _jumpBuffer = Settings.JumpBufferDuration;
            
            // Pulo imediato se estiver no chão ou dentro do coyote time
            if (IsOnFloor() || _coyoteTime > 0)
            {
                _velocityY = -Settings.JumpForce;
                _coyoteTime = 0f;
            }
        }
        
        // Verifica jump buffer para pular com entrada antecipada
        if (_jumpBuffer > 0 && (IsOnFloor() || _coyoteTime > 0))
        {
            _velocityY = -Settings.JumpForce;
            _coyoteTime = 0f;
            _jumpBuffer = 0f;
        }
    }
    
    /// <summary>
    /// Aplica a força da gravidade.
    /// </summary>
    private void ApplyGravity(double delta)
    {
        if (!IsOnFloor())
        {
            _velocityY += Settings.Gravity * (float)delta;
        }
    }
    
    /// <summary>
    /// Atualiza os temporizadores de coyote time e jump buffer.
    /// </summary>
    private void UpdateTimers(double delta)
    {
        // Coyote time: tempo para pular após sair do chão
        if (IsOnFloor())
        {
            _coyoteTime = Settings.CoyoteTimeDuration;
        }
        else
        {
            _coyoteTime -= (float)delta;
        }
        
        // Jump buffer: armazenamento de entrada de pulo
        if (_jumpBuffer > 0)
        {
            _jumpBuffer -= (float)delta;
        }
    }
}