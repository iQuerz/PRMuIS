namespace PRMuIS.Apps;

public class Server : AppBase
{
    public override string Verb => "server";

    public override int Execute(IReadOnlyList<string> args)
    {
        // ovde ide kod za server koji ce da prihvati poruku, sifruje opet sve i vrati nazad
        return 0;
    }
}