namespace TestApplication.E2E.Infrastructure;

public static class Wait
{
    public static bool Until(Func<bool> condition, int timeoutMs = 5000, int pollMs = 200)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            try { if (condition()) return true; }
            catch {}
            Thread.Sleep(pollMs);
        }
        return false;
    }
}