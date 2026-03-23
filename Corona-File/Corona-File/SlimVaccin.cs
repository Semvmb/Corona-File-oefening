class SlimVaccin : Vaccin
{
    public SlimVaccin(string naamin) : base(naamin)
    {

    }

    int next = 0;
    public override int TryKillCode()
    {
        int tosend = next;
        next = next + 10;

        if (next > 100)
        {
            int r = next % 10;
            next = r + 1;
        }

        return tosend;
    }
}