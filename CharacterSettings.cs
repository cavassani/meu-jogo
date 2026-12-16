using Godot;

/// <summary>
/// Configurações do personagem para controle de movimento em plataforma 2D.
/// </summary>
[GlobalClass]
public partial class CharacterSettings : Resource
{
    /// <summary>
    /// Velocidade máxima horizontal do personagem.
    /// </summary>
    [Export]
    public float MaxSpeed { get; set; } = 220f;
    
    /// <summary>
    /// Taxa de aceleração horizontal.
    /// </summary>
    [Export]
    public float Acceleration { get; set; } = 1200f;
    
    /// <summary>
    /// Taxa de desaceleração horizontal.
    /// </summary>
    [Export]
    public float Deceleration { get; set; } = 1500f;
    
    /// <summary>
    /// Força da gravidade aplicada ao personagem.
    /// </summary>
    [Export]
    public float Gravity { get; set; } = 980f;
    
    /// <summary>
    /// Força do pulo do personagem.
    /// </summary>
    [Export]
    public float JumpForce { get; set; } = 380f;
    
    /// <summary>
    /// Duração do coyote time em segundos (tempo para pular após sair do chão).
    /// </summary>
    [Export]
    public float CoyoteTimeDuration { get; set; } = 0.12f;
    
    /// <summary>
    /// Duração do jump buffer em segundos (armazenamento de entrada de pulo).
    /// </summary>
    [Export]
    public float JumpBufferDuration { get; set; } = 0.12f;
}