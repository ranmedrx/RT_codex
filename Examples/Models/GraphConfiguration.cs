using GraphTab.Models.Enums;

namespace GraphTab.Models;

public class GraphConfiguration
{
    public string Title { get; set; } = string.Empty;
    public GraphGroupInfo Group { get; set; } = new GraphGroupInfo("default", "Default");
    public DataMappingMode MappingMode { get; set; } = DataMappingMode.HorizontalX;
    public PlotPresetType PlotPreset { get; set; } = PlotPresetType.Standart;
}

