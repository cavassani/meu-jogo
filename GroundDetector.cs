using Godot;

public partial class GroundDetector : Area2D
{
    public override void _Ready()
    {
        // Connect signals
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }
    
    private void OnBodyEntered(Node2D body)
    {
        if (body is CharacterBody2D)
        {
            // Apenas notifica que entrou em contato com algo
            // A detecção de chão é feita diretamente no CharacterController
        }
    }
    
    private void OnBodyExited(Node2D body)
    {
        if (body is CharacterBody2D)
        {
            // Apenas notifica que saiu do contato com algo
            // A detecção de chão é feita diretamente no CharacterController
        }
    }
}