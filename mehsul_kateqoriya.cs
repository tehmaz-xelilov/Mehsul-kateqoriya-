using System;
using System.Collections.Generic;

namespace Biznes_Model
{
    public class BaseModel
    {
        private int id;
        private DateTime yaradilmaTarix;

        public int GetId() { return id; }
        public void SetId(int id) { this.id = id; }

        public DateTime GetYaradilmaTarix() { return yaradilmaTarix; }
        public void SetYaradilmaTarix(DateTime tarix) { yaradilmaTarix = tarix; }
    }

    public class Mehsul : BaseModel
    {
        private string ad;
        private double qiymet;
        private int say;
        private string katAdi;

        public string GetAd() { return ad; }
        public void SetAd(string ad) { this.ad = ad; }

        public double GetQiymet() { return qiymet; }
        public void SetQiymet(double qiymet) { this.qiymet = qiymet; }

        public int GetSay() { return say; }
        public void SetSay(int say) { this.say = say; }

        public string GetKatAdi() { return katAdi; }
        public void SetKatAdi(string ad) { katAdi = ad; }

        public string GetInfo()
        {
            return "Ad: " + ad + "   Qiymet: " + qiymet + " AZN   Say: " + say + "   Kateqoriya: " + katAdi;
        }
    }

    public class Kateqoriya : BaseModel
    {
        private string ad;
        private List<Mehsul> mehsullar;

        public Kateqoriya()
        {
            mehsullar = new List<Mehsul>();
        }

        public string GetAd() { return ad; }
        public void SetAd(string ad) { this.ad = ad; }

        public List<Mehsul> GetMehsullar() { return mehsullar; }

        public void MehsulElaveEt(Mehsul yeni)
        {
            mehsullar.Add(yeni);
        }

        public int MehsulSay()
        {
            return mehsullar.Count;
        }

        public double ToplamDeyer()
        {
            double cemi = 0;
            for (int i = 0; i < mehsullar.Count; i++)
            {
                cemi = cemi + mehsullar[i].GetQiymet() * mehsullar[i].GetSay();
            }
            return cemi;
        }

        public void ButunMehsullariGoster()
        {
            Console.WriteLine( ad );
            if (mehsullar.Count == 0)
            {
                Console.WriteLine("Mehsul yoxdur");
                return;
            }
            for (int i = 0; i < mehsullar.Count; i++)
            {
                Console.WriteLine(mehsullar[i].GetInfo());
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

        public void MehsulElaveEt(Mehsul m)
        {
            mehsullar.Add(m);
        }

        public void KateqoriyaElaveEt(Kateqoriya k)
        {
            kateqoriyalar.Add(k);
        }

        public void ButunKateqoriyalariGoster()
        {
            Console.WriteLine("\n BUTUN KATEQORIYALAR");
            for (int i = 0; i < kateqoriyalar.Count; i++)
            {
                kateqoriyalar[i].ButunMehsullariGoster();
            }
        }

        public void ToplamHesabat()
        {
            Console.WriteLine("\n TOPLAM DEGER HESABATI");
            double umumi = 0;
            for (int i = 0; i < kateqoriyalar.Count; i++)
            {
                double deyer = kateqoriyalar[i].ToplamDeyer();
                Console.WriteLine(kateqoriyalar[i].GetAd() + ": " + deyer + " AZN (" + kateqoriyalar[i].MehsulSay() + " mehsul)");
                umumi = umumi + deyer;
            }
            Console.WriteLine("Umumi deyer: " + umumi + " AZN");
        }

        public void GetAll()
        {
            Console.WriteLine("\n BUTUN MEHSULLAR");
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

            Kateqoriya k1 = new Kateqoriya();
            k1.SetId(1);
            k1.SetAd("Ickiler");
            k1.SetYaradilmaTarix(DateTime.Now);
            db.KateqoriyaElaveEt(k1);

            Mehsul m1 = new Mehsul();
            m1.SetId(101);
            m1.SetAd("Kola");
            m1.SetQiymet(2.5);
            m1.SetSay(10);
            m1.SetKatAdi("Ickiler");
            m1.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m1);
            k1.MehsulElaveEt(m1);

            Mehsul m2 = new Mehsul();
            m2.SetId(102);
            m2.SetAd("Fanta");
            m2.SetQiymet(2.0);
            m2.SetSay(5);
            m2.SetKatAdi("Ickiler");
            m2.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m2);
            k1.MehsulElaveEt(m2);

            Mehsul m3 = new Mehsul();
            m3.SetId(103);
            m3.SetAd("Su");
            m3.SetQiymet(1.0);
            m3.SetSay(20);
            m3.SetKatAdi("Ickiler");
            m3.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m3);
            k1.MehsulElaveEt(m3);

            Kateqoriya k2 = new Kateqoriya();
            k2.SetId(2);
            k2.SetAd("Meyveler");
            k2.SetYaradilmaTarix(DateTime.Now);
            db.KateqoriyaElaveEt(k2);

            Mehsul m4 = new Mehsul();
            m4.SetId(104);
            m4.SetAd("Alma");
            m4.SetQiymet(3.0);
            m4.SetSay(15);
            m4.SetKatAdi("Meyveler");
            m4.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m4);
            k2.MehsulElaveEt(m4);

            Mehsul m5 = new Mehsul();
            m5.SetId(105);
            m5.SetAd("Armud");
            m5.SetQiymet(4.0);
            m5.SetSay(8);
            m5.SetKatAdi("Meyveler");
            m5.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m5);
            k2.MehsulElaveEt(m5);

            Kateqoriya k3 = new Kateqoriya();
            k3.SetId(3);
            k3.SetAd("Sud mehsullari");
            k3.SetYaradilmaTarix(DateTime.Now);
            db.KateqoriyaElaveEt(k3);

            Mehsul m6 = new Mehsul();
            m6.SetId(106);
            m6.SetAd("Sud");
            m6.SetQiymet(2.0);
            m6.SetSay(12);
            m6.SetKatAdi("Sud mehsullari");
            m6.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m6);
            k3.MehsulElaveEt(m6);

            Mehsul m7 = new Mehsul();
            m7.SetId(107);
            m7.SetAd("Qatiq");
            m7.SetQiymet(1.5);
            m7.SetSay(7);
            m7.SetKatAdi("Sud mehsullari");
            m7.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m7);
            k3.MehsulElaveEt(m7);

            Mehsul m8 = new Mehsul();
            m8.SetId(108);
            m8.SetAd("Pendir");
            m8.SetQiymet(6.0);
            m8.SetSay(3);
            m8.SetKatAdi("Sud mehsullari");
            m8.SetYaradilmaTarix(DateTime.Now);
            db.MehsulElaveEt(m8);
            k3.MehsulElaveEt(m8);

            db.GetAll();
            db.ButunKateqoriyalariGoster();
            db.ToplamHesabat();

            Console.ReadKey();
        }
    }
}