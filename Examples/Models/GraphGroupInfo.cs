namespace GraphTab.Models;

/// <summary>
/// Идентификатор группы графиков: программный GroupId и отображаемое GroupName.
/// Используется для синхронизации и фильтрации сообщений.
/// </summary>
public record GraphGroupInfo(string GroupId, string GroupName);
