using PRMuIS.Apps;

AppBase[] apps =
[
    new Nadzor(),
    new Cvor(),
    new Server(),
    new Klijent(),
];

if (args is [var verb, .. var rest] &&
    apps.FirstOrDefault(a => a.Verb.Equals(verb, StringComparison.OrdinalIgnoreCase)) is { } app)
{
    return app.Execute(rest);
}

Console.Error.WriteLine($"Greska u parsiranju komande, probaj: prmuis <{string.Join('|', apps.Select(a => a.Verb))}> [argumenti...]");
return 1;