namespace Esercizi_LINQ.Ex;

public class MainEx
{
    public MainEx()
    {

        Console.WriteLine("Program run");

        List<Gioco> giochi = new List<Gioco>()
        {
            new Gioco { Titolo = "The Legend of Zelda", Tipo = "Avventura" },
            new Gioco { Titolo = "Minecraft", Tipo = "Sandbox" },
            new Gioco { Titolo = "Super Mario Bros.", Tipo = "Piattaforme" },
            new Gioco { Titolo = "FIFA 26", Tipo = "Sport" },
            new Gioco { Titolo = "Forza Horizon 5", Tipo = "Corse" },
            new Gioco { Titolo = "Dark Souls III", Tipo = "Action RPG" }
        };

        var titoli = giochi.Select(gioco => gioco.Titolo);
        var giochiRpg = giochi.Where(gioco => gioco.Tipo == "Action RPG");
        var esitonoGiochiSport = giochi.Any(gioco => gioco.Tipo == "Sport");

        Console.WriteLine(esitonoGiochiSport);

        foreach (var gioco in giochiRpg)
        {
            Console.WriteLine(gioco.ToString());
        }

        var giochiOrdinatiByTipoAsc = giochi.OrderBy(gioco => gioco.Tipo);
        var giochiOrdinatiByTipoDesc = giochi.OrderByDescending(gioco => gioco.Tipo);

        foreach (var gioco in giochiOrdinatiByTipoAsc)
        {
            Console.WriteLine(gioco.ToString());
        }

        List<int> prezzi = new List<int>() { 50, 20, 60, 30 };
        var prezzoMedio = prezzi.Average(x => x);
        Console.WriteLine(prezzoMedio);

        var prezzoMax = prezzi.Max(x => x);
        Console.WriteLine(prezzoMax);

        var prezzoMin = prezzi.Min(x => x);
        Console.WriteLine(prezzoMin);

    }
}