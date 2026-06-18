namespace TechCosmos.Core.Runtime
{
    /// <summary>通用操作结果状态。</summary>
    public enum OperationStatus
    {
        Success,
        Failed,
        Cancelled,
        Pending
    }

    /// <summary>
    /// 无泛型依赖的操作结果包装，供各框架统一返回成功/失败/取消语义。
    /// </summary>
    public readonly struct OperationResult
    {
        public OperationStatus Status { get; }
        public string Reason { get; }

        public bool IsSuccess => Status == OperationStatus.Success;
        public bool IsCancelled => Status == OperationStatus.Cancelled;

        public OperationResult(OperationStatus status, string reason = null)
        {
            Status = status;
            Reason = reason;
        }

        public static OperationResult Success() => new OperationResult(OperationStatus.Success);

        public static OperationResult Failed(string reason = null)
            => new OperationResult(OperationStatus.Failed, reason);

        public static OperationResult Cancelled(string reason = null)
            => new OperationResult(OperationStatus.Cancelled, reason);

        public static OperationResult Pending() => new OperationResult(OperationStatus.Pending);
    }
}
