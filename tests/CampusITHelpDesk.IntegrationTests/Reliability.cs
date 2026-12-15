namespace CampusITHelpDesk.IntegrationTests;

public static class Reliability
{
    // Each xUnit row creates its own fixture, accounts and SQLite file.
    public static TheoryData<int> Runs => new() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

    // Both contexts have already loaded and changed the same original revision.
    // Queue both continuations before releasing either store to write.
    internal static async Task<(T First, T Second)> SaveTogetherAsync<T>(
        Func<Task<T>> first, Func<Task<T>> second)
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<T> SaveAsync(Func<Task<T>> save)
        {
            await gate.Task;
            return await save();
        }

        var left = SaveAsync(first);
        var right = SaveAsync(second);
        gate.SetResult();
        var outcomes = await Task.WhenAll(left, right);
        return (outcomes[0], outcomes[1]);
    }
}
