class WaterkrachtCentrale : Generator
{
    public WaterkrachtCentrale(int xin, int yin) : base("WaterkrachtCentrale", xin, yin)
    { }
    public override string ToString()
    {
        return base.ToString() + "Met behulp van water";
    }

    public override void PrintGebouw()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write("G");
    }
}