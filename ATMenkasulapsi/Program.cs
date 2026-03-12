using System;

public class RekeningBank
{
    private double _saldo;
    private string _noRekening;

    public RekeningBank(string noRekening)
    {
        _noRekening = noRekening;
        _saldo = 0;
    }

    public double Saldo
    {
        get { return _saldo; }
        set
        {
            if (value >= 0)
            {
                _saldo = value;
            }
        }
    }

    public string NoRekening
    {
        get { return _noRekening; }
    }

    public void SetorUang(double jumlah)
    {
        if (jumlah > 0)
        {
            _saldo += jumlah;
        }
    }

    public void TarikUang(double jumlah)
    {
        if (jumlah > 0 && jumlah <= _saldo)
        {
            _saldo -= jumlah;
        }
        else
        {
            Console.WriteLine("Saldo tidak cukup!");
        }
    }

    public void DisplayInfo()
    {
        Console.WriteLine("No Rekening: " + _noRekening);
        Console.WriteLine("Saldo: " + _saldo);
    }
}