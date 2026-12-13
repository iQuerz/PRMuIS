namespace PRMuIS.Apps;

public class Cvor : AppBase
{
    public override string Verb => "cvor";

    public override int Execute(IReadOnlyList<string> args)
    {
        // cvor je samo budala koja dobrovoljno ucestvuje u ovoj papazjaniji. nit ima koristi nit kontrole...
        return 0;
    }
}