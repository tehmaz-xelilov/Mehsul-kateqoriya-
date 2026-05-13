using System;
using System.Collections.Generic;

namespace Biznes_Model
{
    public class BaseModel
    {
        private int Id;
        private DateTime CreatedDate;

        public int GetId() { return Id; }
        public void SetId(int id) { Id = id; }

        public DateTime GetCreatedDate() { return CreatedDate; }
        public void SetCreatedDate(DateTime date) { CreatedDate = date; }
    }

    public class Mehsul : BaseModel
    {
        private string Ad;
        private double Qiymet;
        private int Say;
        private string KateqoriyaAdi;

        public string GetAd() { return Ad; }
        public void SetAd(string ad) { Ad = ad; }

        public double GetQiymet() { return Qiymet; }
        public void SetQiymet(double qiymet) { Qiymet = qiymet; }

        public int GetSay() { return Say; }
        public void SetSay(int say) { Say = say; }

        public string GetKateqoriyaAdi() { return KateqoriyaAdi; }
        public void SetKateqoriyaAdi(string ad) { KateqoriyaAdi = ad; }

        public string GetInfo()
        {
            return "Ad: " + Ad + " | Qiymet: " + Qiymet + " AZN | Say: " + Say + " | Kateqoriya: " + KateqoriyaAdi;
        }
    }

    public class Kateqoriya : BaseModel
    {
        private string Ad;
        private List<Mehsul> Mehsullar;

        public Kateqoriya()
        {
            Mehsullar = new List<Mehsul>();
        }

        public string GetAd() { return Ad; }
        public void SetAd(string ad) { Ad = ad; }

        public List<Mehsul> GetMehsullar() { return Mehsullar; }

        public void MehsulEkle(Mehsul yeniMehsul)
        {
            Mehsullar.Add(yeniMehsul);
        }

        public int MehsulSayi()
        {
            return Mehsullar.Count;
        }

        public double ToplamDeyer()
        {
            double cemi = 0;
            for (int i = 0; i < Mehsullar.Count; i++)
            {
                cemi = cemi + Mehsullar[i].GetQiymet() * Mehsullar[i].GetSay();
            }
            return cemi;
        }

        public void ButunMehsullariGoster()
        {
            Console.WriteLine("=== " + Ad + " ===");
            if (Mehsullar.Count == 0)
            {
                Console.WriteLine("Mehsul yoxdur");
                return;
            }
            for (int i = 0; i < Mehsullar.Count; i++)
            {
                Console.WriteLine(Mehsullar[i].GetInfo());
            }
        }
    }

    public class DataBase
    {
        private List<Mehsul> mehsullar;
        private List<Kateqoriya> kateqoriyalar;

        public DataBase()
        {
            mehsullar = new List<Mehsul>();
            kateqoriyalar = new List<Kateqoriya>();
        }

        public void MehsulEkle(Mehsul m)
        {
            mehsullar.Add(m);
        }

        public void KateqoriyaEkle(Kateqoriya k)
        {
            kateqoriyalar.Add(k);
        }

        public void ButunKateqoriyalariGoster()
        {
            Console.WriteLine("\n=== BUTUN KATEQORIYALAR ===");
            for (int i = 0; i < kateqoriyalar.Count; i++)
            {
                kateqoriyalar[i].ButunMehsullariGoster();
            }
        }

        public void ToplamHesabat()
        {
            Console.WriteLine("\n=== TOPLAM DEGER HESABATI ===");
            double umumi = 0;
            for (int i = 0; i < kateqoriyalar.Count; i++)
            {
                double deyer = kateqoriyalar[i].ToplamDeyer();
                Console.WriteLine(kateqoriyalar[i].GetAd() + ": " + deyer + " AZN (" + kateqoriyalar[i].MehsulSayi() + " mehsul)");
                umumi = umumi + deyer;
            }
            Console.WriteLine("Umumi deyer: " + umumi + " AZN");
        }

        public void GetAll()
        {
            Console.WriteLine("\n=== BUTUN MEHSULLAR ===");
            for (int i = 0; i < mehsullar.Count; i++)
            {
                Console.WriteLine(mehsullar[i].GetInfo());
            }
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            DataBase db = new DataBase();

            // kateqoriya 1
            Kateqoriya k1 = new Kateqoriya();
            k1.SetId(1);
            k1.SetAd("Ickiler");
            k1.SetCreatedDate(DateTime.Now);
            db.KateqoriyaEkle(k1);

            Mehsul m1 = new Mehsul();
            m1.SetId(101);
            m1.SetAd("Kola");
            m1.SetQiymet(2.5);
            m1.SetSay(10);
            m1.SetKateqoriyaAdi("Ickiler");
            m1.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m1);
            k1.MehsulEkle(m1);

            Mehsul m2 = new Mehsul();
            m2.SetId(102);
            m2.SetAd("Fanta");
            m2.SetQiymet(2.0);
            m2.SetSay(5);
            m2.SetKateqoriyaAdi("Ickiler");
            m2.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m2);
            k1.MehsulEkle(m2);

            Mehsul m3 = new Mehsul();
            m3.SetId(103);
            m3.SetAd("Su");
            m3.SetQiymet(1.0);
            m3.SetSay(20);
            m3.SetKateqoriyaAdi("Ickiler");
            m3.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m3);
            k1.MehsulEkle(m3);

            // kateqoriya 2
            Kateqoriya k2 = new Kateqoriya();
            k2.SetId(2);
            k2.SetAd("Meyveler");
            k2.SetCreatedDate(DateTime.Now);
            db.KateqoriyaEkle(k2);

            Mehsul m4 = new Mehsul();
            m4.SetId(104);
            m4.SetAd("Alma");
            m4.SetQiymet(3.0);
            m4.SetSay(15);
            m4.SetKateqoriyaAdi("Meyveler");
            m4.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m4);
            k2.MehsulEkle(m4);

            Mehsul m5 = new Mehsul();
            m5.SetId(105);
            m5.SetAd("Armud");
            m5.SetQiymet(4.0);
            m5.SetSay(8);
            m5.SetKateqoriyaAdi("Meyveler");
            m5.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m5);
            k2.MehsulEkle(m5);

            // kateqoriya 3
            Kateqoriya k3 = new Kateqoriya();
            k3.SetId(3);
            k3.SetAd("Sud mehsullari");
            k3.SetCreatedDate(DateTime.Now);
            db.KateqoriyaEkle(k3);

            Mehsul m6 = new Mehsul();
            m6.SetId(106);
            m6.SetAd("Sud");
            m6.SetQiymet(2.0);
            m6.SetSay(12);
            m6.SetKateqoriyaAdi("Sud mehsullari");
            m6.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m6);
            k3.MehsulEkle(m6);

            Mehsul m7 = new Mehsul();
            m7.SetId(107);
            m7.SetAd("Qatiq");
            m7.SetQiymet(1.5);
            m7.SetSay(7);
            m7.SetKateqoriyaAdi("Sud mehsullari");
            m7.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m7);
            k3.MehsulEkle(m7);

            Mehsul m8 = new Mehsul();
            m8.SetId(108);
            m8.SetAd("Pendir");
            m8.SetQiymet(6.0);
            m8.SetSay(3);
            m8.SetKateqoriyaAdi("Sud mehsullari");
            m8.SetCreatedDate(DateTime.Now);
            db.MehsulEkle(m8);
            k3.MehsulEkle(m8);

            // hamisini goster
            db.GetAll();
            db.ButunKateqoriyalariGoster();
            db.ToplamHesabat();

            Console.ReadKey();
        }
    }
}