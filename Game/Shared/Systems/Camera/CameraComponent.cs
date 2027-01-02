using Godot;
using Game.Temperance.EntityComponentSystem;

namespace Game.Shared.Systems.Camera;

[GlobalClass][Tool]
public partial class CameraComponent : Component
{
    [Export]
    public Camera3D? Camera;

    /// <summary>
    /// Camera is rotated face down on the Y axis so we get a top-down view
    /// </summary>
    [Export]
    public Quaternion CameraRotation
    {
        get;
        set
        {
            field = value;
            Camera?.Quaternion = value;
        }
    } = new(-0.707107f, 0f, 0f, 0.707107f);

    /// <summary>
    /// Camera size controls 
    /// </summary>
    [Export]
    public float CameraSize
    {
        get;
        set
        {
            field = value;
            Camera?.Size = value;
        }
    } = 20f;

    [Export]
    public float CameraHeight
    {
        get;
        set
        {
            field = value;
            Camera?.GlobalPosition = new Vector3(Camera.GlobalPosition.X, value, Camera.GlobalPosition.Z);
        }
    } = 20f;

    /// <summary>
    /// Normalized vector that represents the angle where the mouse is from the center of the screen
    /// This can be used to set the rotation the entity is facing
    /// </summary>
    [SynchronizedField(Min = -1f, Max = 1f, Precision = 0.01f)]
    public Vector2 InputAngle;
    
    /// <summary>
    /// A percentage that represents the mouse coordinates on the screen
    /// 0% = left/top
    /// 100% = right/bottom
    /// </summary>
    [SynchronizedField(Min = 0f, Max = 1f, Precision = 0.01f)]
    public Vector2 InputPosition;
    
    public override void _Ready()
    {
        base._Ready();

        // Adds the camera to the editor tree scene
        if (Camera == null)
        {
            Camera = new Camera3D();
            AddChild(Camera);
            Camera.Owner = GetTree().EditedSceneRoot;
        }

        Camera.Projection = Camera3D.ProjectionType.Orthogonal;
    }
}