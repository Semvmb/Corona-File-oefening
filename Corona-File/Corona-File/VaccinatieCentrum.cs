class VaccinatieCentrum
{
    public static int Oplossing { get; set; } = -1;
    private static Vaccin? vaccin;
    public static void BewaarVaccin(int killcodein)
    {
        Oplossing = killcodein;
        vaccin = new Vaccin("werkendMiddel", killcodein);
    }

    public Vaccin? GeefVaccin()
    {
        if (Oplossing == -1) return null;

        return new Vaccin("werkendMiddel", Oplossing);
    }
}