Rekening rekening = new Rekening("27092009");
bool ulang = true;
int jumlah;
string pilihan;

while (ulang)
{
    Console.WriteLine("===== Menu ATM =====");
    Console.WriteLine("1. Display Info");
    Console.WriteLine("2. Setor Tunai");
    Console.WriteLine("3. Tarik Tunai");
    Console.WriteLine("4. Keluar");
    Console.Write("Input Pilihan: ");

    pilihan = Console.ReadLine();

    switch (pilihan)
    {
        case "1":
            rekening.DisplayInfo();
            break;

        case "2":
            Console.Write("Masukkan jumlah uang: Rp ");
            jumlah = int.Parse(Console.ReadLine());
            rekening.SetorUang(jumlah);
            break;

        case "3":
            Console.Write("Masukkan jumlah uang: Rp ");
            jumlah = int.Parse(Console.ReadLine());
            rekening.TarikUang(jumlah);
            break;

        case "4":
            Console.WriteLine("Terimakasih sudah menggunakan layanan kami!");
            ulang = false;
            break;

        default:
            Console.WriteLine("Pilihan tidak valid!");
            break;
    }
}

class Rekening
{
    private string _noRekening;
    private int _saldo;

    public string NoRekening
    {
        get { return _noRekening; }
    }

    public int Saldo
    {
        get { return _saldo; }

        set
        {
            if (value >= 0)
            {
                _saldo = value;
            }
            else
            {
                Console.WriteLine("Saldo tidak boleh negatif!");
            }
        }
    }

    public Rekening(string noRekening)
    {
        _noRekening = noRekening;
        Saldo = 10000;
    }

    public void DisplayInfo()
    {
        Console.WriteLine("===== INFO REKENING =====");
        Console.WriteLine($"No Rekening : {NoRekening}");
        Console.WriteLine($"Saldo       : Rp {Saldo}");
    }

    public void SetorUang(int jumlah)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah uang harus lebih dari 0!");
        }
        else
        {
            Saldo += jumlah;
            Console.WriteLine("Berhasil setor uang!");
            Console.WriteLine($"Saldo sekarang: Rp {Saldo}");
        }
    }

    public void TarikUang(int jumlah)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah uang harus lebih dari 0!");
        }
        else if (jumlah > Saldo)
        {
            Console.WriteLine("Saldo tidak cukup!");
        }
        else
        {
            Saldo -= jumlah;
            Console.WriteLine("Berhasil tarik uang!");
            Console.WriteLine($"Saldo sekarang: Rp {Saldo}");
        }
    }
}
