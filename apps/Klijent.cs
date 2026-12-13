namespace PRMuIS.Apps;

public class Klijent : AppBase
{
    public override string Verb => "klijent";

    public override int Execute(IReadOnlyList<string> args)
    {
        // ovde ide kod za kljienta koji pokrece celu pricu, nakon povezivanja salje zahtev nadzoru koji dalje orkestrira sve
        return 0;
    }
}