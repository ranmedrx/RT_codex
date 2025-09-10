using System;

namespace GraphTab.Models;

public class EyeData : EyePoint, ICloneable
{
    public EyeData() { }
    public EyeData(EyePoint point, bool isBlinking = false, EyeStates eyeStates = 0) : base(point) { IsBlinking = isBlinking; EyeState = eyeStates; }
    public EyeData(EyeData eyeData) : base(eyeData) { IsBlinking = eyeData.IsBlinking; EyeState = eyeData.EyeState; }
    public EyeData(float x, float y, bool isBlinking = false, EyeStates eyeState = 0) : base(x, y) { IsBlinking = isBlinking; EyeState = eyeState; }

    public bool IsBlinking { get; set; }
    public EyeStates EyeState { get; set; }

    public override object Clone() => new EyeData(X, Y, IsBlinking, EyeState);

    public bool ShouldSerializeIsBlinking() => IsBlinking;
}

