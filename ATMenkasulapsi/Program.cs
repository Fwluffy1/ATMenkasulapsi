class Rekening
{
    private string noRekening;

    private int saldo;

    public string NoRekening
    {
        set
        {
            NoRekening = value;
        }
    }

    public int Saldo
    {
        get { return saldo; }
        set
        {
            if (value < 0) Console.WriteLine("Saldo tidak boleh negatif!");
            else Saldo = value;
        }
    }

    public Rekening(string no_rekening)
    {
        NoRekening = no_rekening;
    }

    public void DisplayInfo()
    {
        Console.WriteLine("Menampilkan Info...");
        Console.WriteLine($"Saldo saat ini: {Saldo}");
    }


}

