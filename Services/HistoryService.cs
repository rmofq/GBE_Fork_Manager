using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Services;

public static class HistoryService
{
    public static List<OperationHistory> Load() => new();
    public static void Save(List<OperationHistory> items) { }
    public static void Add(OperationHistory item) { }
    public static void Clear() { }
}
