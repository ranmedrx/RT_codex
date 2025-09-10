using System;
using System.Collections.Generic;

namespace GraphTab.Models;

public class OriginalData : ObservableData, ICloneable
{
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    protected IList<EyesData> m_eyesList = new List<EyesData>();
    public IList<EyesData> EyesList
    {
        get => m_eyesList;
        set => SetProperty(value, ref m_eyesList);
    }

    public object Clone()
    {
        var clone = new OriginalData
        {
            CreateTime = CreateTime
        };
        var list = new List<EyesData>(EyesList.Count);
        foreach (var e in EyesList)
            list.Add((EyesData)e.Clone());
        clone.EyesList = list;
        return clone;
    }
}

