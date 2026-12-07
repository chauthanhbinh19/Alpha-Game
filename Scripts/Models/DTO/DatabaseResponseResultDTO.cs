using System;
using System.Collections;

public enum DatabaseAction
{
    None = 0,
    Create = 1,
    Update = 2,
    Delete = 3,
    Mixed = 4,
    Failed = 5
}

public interface IAffectedRowsResult
{
    int AffectedRows { get; }
}

public class DatabaseResponseResultDTO<T>
{
    public T Data { get; set; }

    public DatabaseAction Action { get; set; }

    public DatabaseOperationType OperationType
    {
        get
        {
            switch (Action)
            {
                case DatabaseAction.Create:
                    return DatabaseOperationType.Inserted;
                case DatabaseAction.Update:
                    return DatabaseOperationType.Updated;
                case DatabaseAction.Delete:
                    return DatabaseOperationType.Deleted;
                case DatabaseAction.Mixed:
                    return DatabaseOperationType.Mixed;
                case DatabaseAction.Failed:
                    return DatabaseOperationType.Failed;
                default:
                    return DatabaseOperationType.None;
            }
        }
        set
        {
            switch (value)
            {
                case DatabaseOperationType.Inserted:
                    Action = DatabaseAction.Create;
                    break;
                case DatabaseOperationType.Updated:
                    Action = DatabaseAction.Update;
                    break;
                case DatabaseOperationType.Deleted:
                    Action = DatabaseAction.Delete;
                    break;
                case DatabaseOperationType.Mixed:
                    Action = DatabaseAction.Mixed;
                    break;
                case DatabaseOperationType.Failed:
                    Action = DatabaseAction.Failed;
                    break;
                default:
                    Action = DatabaseAction.None;
                    break;
            }
        }
    }

    public int AffectedRows { get; set; }

    public bool IsSuccess => Action == DatabaseAction.Create
                          || Action == DatabaseAction.Update
                          || Action == DatabaseAction.Delete
                          || Action == DatabaseAction.Mixed;

    public bool IsChangePower { get; set; }

    public string Message { get; set; }

    public string ErrorCode { get; set; }

    public static DatabaseResponseResultDTO<T> Success(
        T data,
        string message = MessageConstants.INSERTED_SUCCESSFULLY,
        bool isChangePower = false,
        int? affectedRows = null)
    {
        return Create(data, DatabaseAction.Create, message, isChangePower, affectedRows);
    }

    public static DatabaseResponseResultDTO<T> Inserted(
        T data,
        string message = MessageConstants.INSERTED_SUCCESSFULLY,
        bool isChangePower = false,
        int? affectedRows = null)
    {
        return Success(data, message, isChangePower, affectedRows);
    }

    public static DatabaseResponseResultDTO<T> Updated(
        T data,
        string message = MessageConstants.UPDATED_SUCCESSFULLY,
        bool isChangePower = false,
        int? affectedRows = null)
    {
        return Create(data, DatabaseAction.Update, message, isChangePower, affectedRows);
    }

    public static DatabaseResponseResultDTO<T> Deleted(
        T data,
        string message = null,
        bool isChangePower = false,
        int? affectedRows = null)
    {
        return Create(data, DatabaseAction.Delete, message, isChangePower, affectedRows);
    }

    public static DatabaseResponseResultDTO<T> Mixed(
        T data,
        string message = MessageConstants.MIXED_SUCCESSFULLY,
        bool isChangePower = false,
        int? affectedRows = null)
    {
        return Create(data, DatabaseAction.Mixed, message, isChangePower, affectedRows);
    }

    public static DatabaseResponseResultDTO<T> Failure(
        string errorMessage = MessageConstants.FAILED_TO_EXECUTE_ACTION,
        bool isChangePower = false,
        string errorCode = null)
    {
        return new DatabaseResponseResultDTO<T>
        {
            Action = DatabaseAction.Failed,
            AffectedRows = 0,
            IsChangePower = isChangePower,
            Message = errorMessage,
            ErrorCode = errorCode
        };
    }

    public DatabaseResponseResultDTO<TResult> WithData<TResult>(TResult data)
    {
        return new DatabaseResponseResultDTO<TResult>
        {
            Data = data,
            Action = Action,
            AffectedRows = AffectedRows,
            IsChangePower = IsChangePower,
            Message = Message,
            ErrorCode = ErrorCode
        };
    }

    private static DatabaseResponseResultDTO<T> Create(
        T data,
        DatabaseAction action,
        string message,
        bool isChangePower,
        int? affectedRows)
    {
        return new DatabaseResponseResultDTO<T>
        {
            Data = data,
            Action = action,
            AffectedRows = affectedRows ?? GetAffectedRows(data),
            IsChangePower = isChangePower,
            Message = message
        };
    }

    private static int GetAffectedRows(T data)
    {
        if (data is null)
        {
            return 0;
        }

        if (data is IAffectedRowsResult result)
        {
            return Math.Max(0, result.AffectedRows);
        }

        if (data is bool succeeded)
        {
            return succeeded ? 1 : 0;
        }

        if (data is ICollection collection)
        {
            return collection.Count;
        }

        return 1;
    }
}
