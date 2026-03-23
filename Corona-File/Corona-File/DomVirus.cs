class DomVirus : Virus
{
    static Random r = new Random();
    public new bool TryVaccin(Vaccin vacin)
    {
        bool result = base.TryVaccin(vacin);
        if (r.Next(0, 2) == 0)
        {
            DoomCountDown += 2;
        }
        
        return result;
    }
}