namespace PRMuIS.Core;

public class Poruka
{
    public string Sadrzaj { get; set; } = string.Empty;
    public int Duzina { get; set; }
    public int Checksum { get; set; }
}