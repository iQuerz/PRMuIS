namespace PRMuIS.Apps;

public abstract class AppBase
{
    public abstract string Verb { get; }

    public abstract int Execute(IReadOnlyList<string> args);
}