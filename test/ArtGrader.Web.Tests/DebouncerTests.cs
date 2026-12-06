using ArtGrader.Web.Services;
using Microsoft.Extensions.Time.Testing;

namespace ArtGrader.Web.Tests;

public class DebouncerTests
{
    [Fact]
    public async Task Only_the_last_of_several_quick_edits_is_saved()
    {
        // The test moves the time itself, so a slow build machine cannot make it fail.
        var clock = new FakeTimeProvider();
        var saved = new List<int>();
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var debouncer = new Debouncer(TimeSpan.FromMinutes(1), clock);

        for (var i = 1; i <= 3; i++)
        {
            var value = i;
            debouncer.Schedule(() =>
            {
                lock (saved)
                {
                    saved.Add(value);
                }
                done.TrySetResult();
                return Task.CompletedTask;
            });
            clock.Advance(TimeSpan.FromSeconds(30));
        }
        Assert.Empty(saved);

        clock.Advance(TimeSpan.FromMinutes(1));
        await done.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        Assert.Equal([3], saved);
        Assert.False(debouncer.IsPending);
    }

    [Fact]
    public async Task Disposing_saves_a_pending_edit_at_once()
    {
        var saved = 0;
        var debouncer = new Debouncer(TimeSpan.FromMinutes(1));
        debouncer.Schedule(() =>
        {
            saved++;
            return Task.CompletedTask;
        });

        await debouncer.DisposeAsync();
        await debouncer.FlushAsync();

        Assert.Equal(1, saved);
    }
}
