class Vaccin
{
    public string Naam { get; private set; }
    public int Oplossing = -1;
    public Vaccin(string naamin)
    {
        Naam = naamin;
        Oplossing = r.Next(0, 99);
    }
    public Vaccin(string naamin, int oploss)
    {
        Naam = naamin;
        Oplossing = oploss;
    }

    static Random r = new Random();
    public virtual int TryKillCode()
    {
        if(Oplossing != -1)
        {
            return r.Next(1, 100);
        }

        return Oplossing;
    }
    public void ToonInfo()
    {
        Console.WriteLine($"{Naam}, Oplossing is: {Oplossing}");
    }
}