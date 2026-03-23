using System.Reflection.Emit;

DomVirus v = new DomVirus();

List<SlimVaccin> vaccins = new List<SlimVaccin>();
for (int i = 0; i < 5; i++)
{
    vaccins.Add(new SlimVaccin(i.ToString()));
}

SlimVaccin theCure = null;
bool cureGevonden = false;

while (v.DoomCountDown > 0 && cureGevonden == false)
{
    foreach (SlimVaccin vaccin in vaccins)
    {
        Console.WriteLine($"Virus {v.Naam} heeft nog {v.DoomCountDown} beurten voordat het de wereld overneemt!");

        if (v.TryVaccin(vaccin) == true)
        {
            theCure = vaccin;
            cureGevonden = true;
            break;
        }

        if(v.DoomCountDown <= 0)
        {
            Console.WriteLine("De wereld is verloren!");
            break;
        }
    }
}

if (cureGevonden == true)
{
    theCure.ToonInfo();
    VaccinatieCentrum.BewaarVaccin(theCure.Oplossing);

    List<VaccinatieCentrum> centra = new List<VaccinatieCentrum>();
    for (int i = 0; i < 5; i++)
    {
        centra.Add(new VaccinatieCentrum());
    }

    List<Vaccin> containerVaccins = new List<Vaccin>();
    foreach (var centrum in centra)
    {
        for (int i = 0; i < 7; i++)
        {

            containerVaccins.Add(centrum.GeefVaccin());
        }
    }


    for (int i = 0; i < containerVaccins.Count; i++)
    {
        Console.Write(i);
        Console.WriteLine($" - {containerVaccins[i].Naam} met oplossing {containerVaccins[i].Oplossing}");
    }

}
else
{
    Console.WriteLine("Gedaan");
}

Dictionary<string, VaccinatieCentrum> centraDB = new Dictionary<string, VaccinatieCentrum>();

while (true)
{
    Console.WriteLine("Wat wil je doen?");
    Console.WriteLine("1. Centra tonen");
    Console.WriteLine("2. Centrum bijmaken");
    Console.WriteLine("3. Centra vaccins laten maken");
    Console.WriteLine("4. Vaccin testen");

    int keuze = Convert.ToInt32(Console.ReadLine());
    switch (keuze)
    {
        case 1:
            foreach (var centrum in centraDB)
            {
                Console.WriteLine(centrum.Key);
            }
            break;
        case 2:
            Console.WriteLine("Waar wil je dit bouwen?");
            string waar = Console.ReadLine();
            if (centraDB.ContainsKey(waar))
                Console.WriteLine("Dat land heeft reeds een centrum");
            else
                centraDB.Add(waar, new VaccinatieCentrum());
            Console.WriteLine("Gebouwd!");
            break;
        case 3:
            Console.WriteLine("Welk land moet vaccins maken?");
            string waarv = Console.ReadLine();
            if (centraDB.ContainsKey(waarv))
            {
                Vaccin gemaaktVaccin = centraDB[waarv].GeefVaccin();
                Console.WriteLine("Vaccin gemaakt");
                //nu moet je iets doen met het gemaaktVaccin
            }

            else
                Console.WriteLine("Dat land heeft geen vaccinatiecntrum");
            break;
        default:
            Console.WriteLine("Onbekend getal");
            break;
    }


    Console.WriteLine("Waar moet centra komen?");
    string stadin = Console.ReadLine();

}

List<Gebouw> enclave = new List<Gebouw>();
enclave.Add(new Hospitaal("Sint Vincentius", 4, 5));
enclave.Add(new Woonst("Tims shack", 1, 1));
enclave.Add(new Generator("batteryshed 1", 1, 2));

foreach (var gebouw in enclave)
{
    gebouw.PrintGebouw();
}

Console.SetCursorPosition(1, 20);