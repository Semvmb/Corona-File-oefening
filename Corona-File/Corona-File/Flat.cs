class Flat : Woonst
{
    public Flat(int xin, int yin) : base("Flat", xin, yin)
    {
    }
    public override string ToString()
    {
        return base.ToString() + " Voor veel mensen";
    }

    public override void PrintGebouw()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write("W");
    }
}