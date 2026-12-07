using System.Collections.Generic;

public class BatchOperationResultDTO<T> : IAffectedRowsResult
{
    public List<T> InsertedItems { get; set; } = new List<T>();
    public List<T> UpdatedItems { get; set; } = new List<T>();
    public List<T> DeletedItems { get; set; } = new List<T>();

    public int AffectedRows => (InsertedItems?.Count ?? 0)
                             + (UpdatedItems?.Count ?? 0)
                             + (DeletedItems?.Count ?? 0);

    public bool HasChanges => AffectedRows > 0;
}