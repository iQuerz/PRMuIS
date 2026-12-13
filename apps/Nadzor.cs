namespace PRMuIS.Apps;

public class Nadzor : AppBase
{
    public override string Verb => "nadzor";

    public override int Execute(IReadOnlyList<string> args)
    {
        // ovde ide kod za nadzorni server koji ce da drzi TCP konekciju sa svim ostalim apps i da salje instrukcije na osnovu zahteva
        return 0;
    }
}