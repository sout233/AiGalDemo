using Godot;
using System;

public partial class DialogPanel : Godot.Panel
{
    public Vector2 _originalSize;

    public Vector2 _originalPos;
    
    public override void _Ready()
    {
        _originalSize = Size;
        _originalPos = Position;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public void Smaller()
    {
        var tween = GetTree().CreateTween();
        tween.SetParallel();
        tween.TweenProperty(this, "size", new Vector2(Size.X, MainManager.LineEdit.Size.Y), 1.0)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "position", MainManager.LineEdit.Position, 1.0f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
    }

    public void Reset()
    {
        var tween = GetTree().CreateTween();
        tween.SetParallel();
        tween.TweenProperty(this, "size", _originalSize, 1.0)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "position", _originalPos, 1.0f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);
    }
}