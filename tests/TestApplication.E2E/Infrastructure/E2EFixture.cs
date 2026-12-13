using System.Diagnostics;
using Npgsql;

namespace TestApplication.E2E.Infrastructure;

public sealed class E2EFixture : IDisposable
{
    private const string DbConnection =
        "Host=localhost;Port=5432;Database=e2e_test;Username=postgres;Password=postgres";

    private readonly Process _apiProcess;
    public WpfDriver Driver { get; }

    public E2EFixture()
    {
        var root = FindRepositoryRoot();
        WaitForDatabase();
        ResetDatabase();

        var apiExe = Path.Combine(root, "src", "TestApplication.Api", "bin", "Debug", "net8.0", "TestApplication.Api.exe");
        if (!File.Exists(apiExe))
            throw new FileNotFoundException($"API executable not found: {apiExe}. Build the solution first.", apiExe);

        _apiProcess = Process.Start(new ProcessStartInfo
        {
            FileName = apiExe,
            WorkingDirectory = Path.GetDirectoryName(apiExe)!,
            UseShellExecute = false,
            CreateNoWindow = true
        }) ?? throw new InvalidOperationException("Could not start API.");

        WaitForApi();
        var wpfExe = Path.Combine(root, "src", "TestApplication.Wpf", "bin", "Debug", "net8.0-windows", "TestApplication.Wpf.exe");
        if (!File.Exists(wpfExe))
            throw new FileNotFoundException($"WPF executable not found: {wpfExe}. Build the solution first.", wpfExe);

        Driver = new WpfDriver(wpfExe);
    }

    private static string FindRepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "TestApplication.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }

    private static void WaitForDatabase()
    {
        var deadline = DateTime.UtcNow.AddSeconds(30);
        Exception? last = null;
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                using var conn = new NpgsqlConnection(DbConnection);
                conn.Open();
                return;
            }
            catch (Exception ex) { last = ex; Thread.Sleep(500); }
        }
        throw new InvalidOperationException("PostgreSQL is not available.", last);
    }

    public static void ResetDatabase()
    {
        using var conn = new NpgsqlConnection(DbConnection);
        conn.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM \"Users\"", conn);
        cmd.ExecuteNonQuery();
    }

    private static void WaitForApi()
    {
        using var http = new HttpClient();
        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                var response = http.GetAsync("http://localhost:5080/api/users").GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode) return;
            }
            catch { }
            Thread.Sleep(300);
        }
        throw new TimeoutException("API did not become ready within 30 seconds.");
    }

    public void Dispose()
    {
        Driver.Dispose();
        try
        {
            if (!_apiProcess.HasExited) _apiProcess.Kill(entireProcessTree: true);
        }
        catch { }
        _apiProcess.Dispose();
    }
}
