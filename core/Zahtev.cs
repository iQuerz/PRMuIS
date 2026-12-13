using System.Net;

namespace PRMuIS.Core;

public class Zahtev
{
    public IPEndPoint? Destinacija { get; set; }
    public int BrojSlojeva { get; set; }
    public int BrojPoruka { get; set; }
}