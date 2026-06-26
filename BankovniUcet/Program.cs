public class Účet
{
    public string majitel;
    public string heslo;
    public double zůstatek;
    public Účet(string majitel, string heslo)
    {
        this.majitel = majitel;
        this.heslo = heslo;
        this.zůstatek = 0.0;
    }
    public string vraťZůstatek(string heslo)
    {
        if (this.heslo == heslo)
            return $"Aktuální zůstatek: {this.zůstatek}";
        else
            return "Neplatné heslo";
    }
    public string Vlož(string heslo, double vklad)
    {
        if (this.heslo == heslo)
        {
            this.zůstatek += vklad;
            return "Vklad se uskutečnil";
        }
        else
        {
            return "Vklad se neuskutečnil.";
        }
    }
    public string Vyber(string heslo, double výběr)
    {
        if (this.heslo == heslo && this.zůstatek > výběr)
        {
            this.zůstatek -= výběr;
            return "Výběr se uskutečnil.";
        }
        else
        {
            return "Výběr se neuskutečnil.";
        }
    }
}

class Banka
{
    public static int číselník = 1000000;
    public Dictionary<int, Účet> banka;
    public Banka()
    {
        this.banka = new Dictionary<int, Účet>();
    }
    public void ZaložÚčet(string jméno, string heslo)
    {
        this.banka.Add(++Banka.číselník, new Účet(jméno, heslo));
        Console.WriteLine($"Založen účet s číslem {Banka.číselník}");
    }
    public void VypišZůstatek(int číslo)
    {
        Console.Write("Zadej heslo: ");
        string heslo = Console.ReadLine();
        if (this.banka.ContainsKey(číslo))
        {
            Console.WriteLine(banka[číslo].vraťZůstatek(heslo));
        }
    }
    public void ProveďVklad(int číslo, int vklad)
    {
        Console.Write("Zadej heslo: ");
        string heslo = Console.ReadLine();

        if (this.banka.ContainsKey(číslo))
        {
            Console.WriteLine(banka[číslo].Vlož(heslo, vklad));
        }
    }
    public void ProveďVýběr(int číslo, int výběr)
    {
        Console.Write("Zadej heslo: ");
        string heslo = Console.ReadLine();
        if (this.banka.ContainsKey(číslo))
        {
            Console.WriteLine(banka[číslo].Vyber(heslo, výběr));
        }
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Banka csob = new Banka();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1 - založení účtu");
            Console.WriteLine("2 - vklad");
            Console.WriteLine("3 - výběr");
            Console.WriteLine("4 - zobrazení zůstatku");
            Console.WriteLine("5 - ukončení aplikace");
            Console.WriteLine();
            int akce;
            Console.Write("Zadej akci: ");
            while (!int.TryParse(Console.ReadLine(), out akce)) { }
            if (akce == 1)
            {
                Console.Write("Zadej jméno: ");
                string jméno = Console.ReadLine();
                Console.Write("Zadej heslo: ");
                string heslo = Console.ReadLine();
                csob.ZaložÚčet(jméno, heslo);
            }
            else if (akce == 2)
            {
                Console.Write("Zadej číslo účtu: ");
                int číslo = int.Parse(Console.ReadLine());
                Console.Write("Zadej částku: ");
                int částka = int.Parse(Console.ReadLine());
                csob.ProveďVklad(číslo, částka);
            }
            else if (akce == 3)
            {
                Console.Write("Zadej číslo účtu: ");
                int číslo = int.Parse(Console.ReadLine());
                Console.Write("Zadej částku: ");
                int částka = int.Parse(Console.ReadLine());
                csob.ProveďVýběr(číslo, částka);
            }
            else if (akce == 4)
            {
                Console.Write("Zadej číslo účtu: ");
                int číslo = int.Parse(Console.ReadLine());
                csob.VypišZůstatek(číslo);
            }
            else
                break;
            Console.ReadLine();
        }
    }
}
