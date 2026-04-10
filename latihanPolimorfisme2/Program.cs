BankTransfer banktransfer = new BankTransfer();
EWallet ewallet = new EWallet();
KartuKredit kartukredit = new KartuKredit();

Console.WriteLine("---- Metode Pembayaran ----");
Console.WriteLine("1. Bank Transfer");
Console.WriteLine("2. E-Wallet");
Console.WriteLine("3. kartu Kredit");
Console.Write("Pilihan Anda (1/2/3): ");
string pilihan = Console.ReadLine();

switch (pilihan)
{
    case "1":
        banktransfer = new BankTransfer();
        banktransfer.bayar(500000);
        break;
    case "2":
        ewallet = new EWallet();
        ewallet.bayar(250000);
        break;
    case "3":
        kartukredit = new KartuKredit();
        kartukredit.bayar(1000000);
        break;
    default:
        Console.WriteLine("Pilihan tidak valid.");
        break;
}

class metodepembayaran
{
    public virtual void bayar(int jumlah)
    {
        Console.WriteLine($"Segera Melakukan Pembayaran Sebesar Rp {jumlah} ");
    }

}
class BankTransfer : metodepembayaran
{
    public override void bayar(int jumlah)
    {
        Console.WriteLine($"Silahkan transfer sejumlah Rp {jumlah} Ke nomor rekening 76830965");
    }
}
class EWallet : metodepembayaran
{
    public override void bayar(int jumlah)
    {
        Console.WriteLine($"Saldo terpotong sejumlah Rp {jumlah}");
    }
}
class KartuKredit : metodepembayaran
{
    public override void bayar(int jumlah)
    {
        Console.WriteLine($"Silahkan Bayar Sebesar Rp {jumlah} berhasil dilakukan");
    }
}