using System;

namespace GraphTab.Models;

public class TargetData : EyePoint, ICloneable
{
    public TargetData() { }
    public TargetData(TargetData t) : base(t) { }
    public TargetData(EyePoint a) : base(a) { }
    public TargetData(float x, float y) : base(x, y) { }

    public bool Focus { get; set; }

    public float? Parameter { get; set; }

    public new object Clone() => new TargetData(X, Y) { Focus = Focus, Parameter = Parameter };
}

