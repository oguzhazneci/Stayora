namespace Stayora.Dtos;

public enum DeletionOutcome { Deleted, NotFound, InUse }

public record DeletionResult(DeletionOutcome Outcome, long UsageCount = 0)
{
    public static readonly DeletionResult Deleted = new(DeletionOutcome.Deleted);
    public static readonly DeletionResult NotFound = new(DeletionOutcome.NotFound);

    public static DeletionResult InUse(long usageCount) => new(DeletionOutcome.InUse, usageCount);
}