using System;

namespace OOPRide
{
    public abstract class PesananTransportasi
    {
        private string namaPenumpang { get; set; }
        private string idPesanan { get; set; }
        private string lokasiTujuan { get; set; }

        public PesananTransportasi(string namaPenumpang, string idPesanan, string lokasiTujuan)
        {
            this.namaPenumpang = namaPenumpang;
            this.idPesanan = idPesanan;
            this.lokasiTujuan = lokasiTujuan;
        }

        public virtual void tampilInfo()
        {
            Console.WriteLine($"Nama: {namaPenumpang} | ID: {idPesanan} | Tujuan: {lokasiTujuan}");
        }

        public abstract double hitungTarif(double jarakKm);
    }

    class LayananMotor : PesananTransportasi
    {
        public double TarifPerKm { get; set; }

        public LayananMotor( string namaPenumpang, string idPesanan, string lokasiTujuan,double tarifPerKm): base(namaPenumpang, idPesanan, lokasiTujuan)
        {
            TarifPerKm = tarifPerKm;
        }

        public override double hitungTarif(double jarakKm)
        {
            return jarakKm * TarifPerKm;
        }
    }

    class LayananMobil : PesananTransportasi
    {
        public double TarifPerKm { get; set; }
        public double BiayaTol { get; set; }

        public LayananMobil(string namaPenumpang,string idPesanan,string lokasiTujuan,double tarifPerKm,double biayaTol): base(namaPenumpang, idPesanan, lokasiTujuan)
        {
            TarifPerKm = tarifPerKm;
            BiayaTol = biayaTol;
        }

        public override double hitungTarif(double jarakKm)
        {
            return (jarakKm * TarifPerKm) + BiayaTol;
        }
    }

    class RiwayatPerjalanan
    {
        public string JenisLayanan { get; set; }
        public double JarakKm { get; set; }
        public DateTime TanggalPesan { get; set; }

        public RiwayatPerjalanan(string jenisLayanan, double jarakKm, DateTime tanggalPesan)
        {
            JenisLayanan = jenisLayanan;
            JarakKm = jarakKm;
            TanggalPesan = tanggalPesan;
        }

        public void CetakRiwayat()
        {
            Console.WriteLine($"1. {JenisLayanan} | {JarakKm} km | {TanggalPesan:dd-MM-yyyy}");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            LayananMobil mobil = new LayananMobil("Budi","TRX01", "Stasiun",5000,15000);

            mobil.tampilInfo();

            double totalTarif = mobil.hitungTarif(10);

            Console.WriteLine($"Total: Rp {totalTarif}");

            RiwayatPerjalanan riwayat = new RiwayatPerjalanan("Mobil",10, new DateTime(2025, 10, 10));
            riwayat.CetakRiwayat();

        }
    }
}