namespace GraphTab.Models;

public class ProgressReport
{
    public int Percentage { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsIndeterminate { get; set; }
}

