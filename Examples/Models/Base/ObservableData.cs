using CommunityToolkit.Mvvm.ComponentModel;
using System.Runtime.CompilerServices;

namespace GraphTab.Models;

public abstract class ObservableData : ObservableObject
{
    protected bool SetProperty<T>(T value, ref T storage, [CallerMemberName] string? propertyName = null)
        => base.SetProperty(ref storage, value, propertyName);
}

