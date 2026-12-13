using System.Net;

namespace PRMuIS.Core;

public class Instrukcije
{
    public List<byte[]> Kljucevi { get; set; } = new();
    public IPEndPoint? Posiljalac { get; set; }
    public IPEndPoint? Primalac { get; set; }
}
