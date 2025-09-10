using System;

namespace GraphTab.Models;

public class EyesData : ICloneable
{
    public static bool IncludeBitmapInJson { get; set; } = false;
    public EyesData() { }

    public EyesData(EyesData eyesData)
    {
        DateTime = eyesData.DateTime;
        Left = eyesData.Left;
        Right = eyesData.Right;
        Target = eyesData.Target;
        State = eyesData.State;
        Bitmap = eyesData.Bitmap;
    }

    public DateTime DateTime { get; set; }

    public EyeData Left { get; set; } = new();
    public EyeData Right { get; set; } = new();

    public EyeData this[int eye]
    {
        get => eye == 0 ? Left : Right;
        set { if (eye == 1) Right = value; else Left = value; }
    }

    public EyeData this[EyeSide eye]
    {
        get => eye == EyeSide.Left ? Left : Right;
        set { if (eye == EyeSide.Right) Right = value; else Left = value; }
    }

    public EyeData GetEyeData(int eye) => eye == 0 ? Left : Right;
    public EyeData GetEyeData(EyeSide eye) => eye == EyeSide.Left ? Left : Right;

    public void SetEyeData(int eye, EyeData eyeData) { if (eye == 0) Left = eyeData; else Right = eyeData; }

    public byte[]? Bitmap { get; set; }

    public TargetData? Target { get; set; }

    public float? State { get; set; }

    public long Ticks() => DateTime.Ticks;
    public double Milliseconds() => (double)Ticks() / TimeSpan.TicksPerMillisecond;

    public virtual object Clone()
    {
        return new EyesData
        {
            DateTime = DateTime,
            Bitmap = Bitmap, // shallow copy
            Left = (EyeData)Left.Clone(),
            Right = (EyeData)Right.Clone(),
            Target = (TargetData?)Target?.Clone(),
            State = State
        };
    }

    public bool ShouldSerializeTarget() => Target != null;
    public bool ShouldSerializeBitmap() => IncludeBitmapInJson;
    public bool ShouldSerializeState() => State != null;
}
