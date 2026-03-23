class Hospitaal : Gebouw
{
    public Hospitaal(string naamin, int xin, int yin) : base(naamin, xin, yin)
    {
    }
    public override string ToString()
    {
        return base.ToString() + "Hier genezen de mensen.";
    }

    public override void PrintGebouw()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write("H");
    }
}