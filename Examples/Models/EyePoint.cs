using System;

namespace GraphTab.Models;

public class EyePoint : ICloneable
{
    public EyePoint() { }
    public EyePoint(float x, float y) { X = x; Y = y; }
    public EyePoint(EyePoint p) { X = p.X; Y = p.Y; }

    public float X { get; set; }
    public float Y { get; set; }

    public virtual object Clone() => new EyePoint(X, Y);
}

