using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;

namespace TestApplication.E2E.Infrastructure;

public sealed class WpfDriver : IDisposable
{
    private readonly Application _app;
    private readonly UIA3Automation _automation;
    private readonly Window _mainWindow;

    public WpfDriver(string exePath, int startupTimeoutSeconds = 30)
    {
        _app = Application.Launch(exePath);
        _automation = new UIA3Automation();
        _mainWindow = _app.GetMainWindow(_automation, TimeSpan.FromSeconds(startupTimeoutSeconds));
    }

    public WpfElement FindById(string automationId)
    {
        var element = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId(automationId));
        if (element is null)
        {
            foreach (var window in _app.GetAllTopLevelWindows(_automation))
            {
                if (window.Equals(_mainWindow)) continue;
                element = window.FindFirstDescendant(cf => cf.ByAutomationId(automationId));
                if (element is not null) break;
            }
        }
        if (element is null)
            throw new InvalidOperationException($"Element with AutomationId='{automationId}' not found.");
        return new WpfElement(element);
    }

    public WpfElement WaitById(string automationId, int timeoutMs = 5000)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            try { return FindById(automationId); }
            catch (InvalidOperationException) { Thread.Sleep(100); }
        }
        throw new TimeoutException($"Element '{automationId}' did not appear within {timeoutMs} ms.");
    }

    public void Dispose()
    {
        try { _app.Close(); } catch { }
        _automation.Dispose();
    }
}
