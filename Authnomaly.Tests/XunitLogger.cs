using Microsoft.Extensions.Logging;
using Xunit.Abstractions;

namespace Authnomaly.Tests;

public class XunitLogger : ILogger
{
    private readonly ITestOutputHelper _output;
    private readonly string _categoryName;
    public XunitLogger(ITestOutputHelper output, string categoryName)
    {
        _output = output;
        _categoryName = categoryName;
    }
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        try
        {
            _output.WriteLine($"{DateTime.Now:HH:mm:ss.fff} [{logLevel}] {_categoryName}: {formatter(state, exception)}");
            if(exception is not null)_output.WriteLine(exception.ToString());
        }
        catch (InvalidOperationException)
        {
        }
    }
}

public sealed class XunitLogger<T> : XunitLogger, ILogger<T>
{
    public XunitLogger(ITestOutputHelper output) : base(output, typeof(T).Name)
    {
    }
}
