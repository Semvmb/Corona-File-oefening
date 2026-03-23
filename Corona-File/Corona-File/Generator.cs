class Generator : Gebouw
{
    private string v;
    private int xin;
    private int yin;

    public Generator(int xin, int yin) : base("Generator", xin, yin)
    {
    }

    public Generator(string v, int xin, int yin) : base(v, xin, yin)
    {

    }
    public override string ToString()
    {
        return base.ToString() + "Dit gebouw maakt elektriciteit.";
    }
    public override void PrintGebouw()
    {
        Console.SetCursorPosition(X, Y);
        Console.Write("g");
    }
}