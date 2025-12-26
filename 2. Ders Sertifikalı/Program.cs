using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.Ders_Sertifikalı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Variables
            // int str char double decimal float bool var 
            // Double ondalıklı işlemler için kulllanır.


            #region DOuble Değişkenler

            //double number1 = 4.86;
            //Console.WriteLine(number1);

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //double appleprice, orangeprice, strawberryprice, potatoprice , tomatoprice;

            //appleprice = 14.85;
            //orangeprice = 20.95;
            //strawberryprice = 45;
            //potatoprice = 9.74;
            //tomatoprice = 6.88;

            //Console.WriteLine("Elma birim fiyatı: " + appleprice + " TL");
            //Console.WriteLine("Portakal birim fiyatı: " + orangeprice + " TL");
            //Console.WriteLine("Çilek birim fiyatı: " + strawberryprice + " TL");
            //Console.WriteLine("Patates birim fiyatı: " + potatoprice + " TL");
            //Console.WriteLine("Domates birim fiyatı: " + tomatoprice + " TL");

            //Console.WriteLine();


            //double applegram, orangegram , strawberrygram , potatogram , tomatogram ;

            //applegram = 1.245;
            //orangegram = 2.650;
            //strawberrygram = 0.750;
            //potatogram = 4.859;
            //tomatogram = 3.745;

            //double appletotalprice = appleprice * applegram;
            //double orangetotalprice = orangeprice * orangegram;
            //double strawberrytotalprice = strawberryprice * strawberrygram;
            //double potatototalprice = potatogram * potatoprice;
            //double tomatototalprice = tomatoprice * tomatogram;

            //Console.WriteLine("Alınan Ürün: Elma - " + "Birim Fiyat: " + appleprice + " - Gramaj: " + applegram + " - Toplam Tutar: " + appletotalprice);

            //Console.WriteLine("Alınan Ürün: Portakal - " + "Birim Fiyat: " + orangeprice + " - Gramaj: " + orangegram + " - Toplam Tutar: " + orangetotalprice);

            //Console.WriteLine("Alınan Ürün: Çilek - " + "Birim Fiyat: " + strawberryprice + " - Gramaj: " + strawberrygram + " - Toplam Tutar: " + strawberrytotalprice);

            //Console.WriteLine("Alınan Ürün: Patates - " + "Birim Fiyat: " + potatoprice + " - Gramaj: " + potatogram + " - Toplam Tutar: " + potatototalprice);

            //Console.WriteLine("Alınan Ürün: Domates - " + "Birim Fiyat: " + tomatoprice + " - Gramaj: " + tomatogram + " - Toplam Tutar: " + tomatototalprice);

            //Console.WriteLine();

            //double shoppingtotalprice = appletotalprice + orangetotalprice + strawberrytotalprice + potatototalprice + tomatototalprice;

            //Console.WriteLine("Alınan ürünlerin toplam ödeme tutarı: "+ shoppingtotalprice);

            #endregion


            #region Char Değişkenler

            //ABCDEFGH
            //DEFGHJKL
            // toplantı saat 20.00'de

            //char symbol;
            //symbol = 'a';

            //Console.WriteLine(symbol);

            #endregion


            #region Klavyeden Veri Girişleri Stirng Değişkenler


            //Console.WriteLine("***** Csharp Hava Yolları Yolcu Bilgisi");
            //Console.WriteLine();

            //string passengerName , passengerSurname, passengerDistrict, passengercity , passengerAge , passengerIdentityNumber;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();
            //Console.Write("Yolcu Soyismi: ");
            //passengerSurname = Console.ReadLine();
            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();
            //Console.Write("Yolcu Şehiri: ");
            //passengercity = Console.ReadLine();
            //Console.Write("Yolcu yaşı: ");
            //passengerAge = Console.ReadLine();
            //Console.Write("Yolcu TC Kimlik Numarasının Son 4 Hanesi: ");
            //passengerIdentityNumber = Console.ReadLine();

            //Console.WriteLine("------------------------------------");
            //Console.WriteLine("Yolcu Tc Kimlik son 4 hanesi "+passengerIdentityNumber +" Yolcu ad soyad: "+  passengerName+ " " + passengerSurname + " Yolcunun geldiği İL/İLÇE " +passengercity + " " + passengerDistrict  );


            #endregion


            #region Klavyeden Tam Sayı Girişleri Ve Dönüşümler

            //ABC12D

            //int shoePrice, computerPrice, chairPrice, tvPrice;

            //shoePrice = 1000;
            //computerPrice = 9000;
            //chairPrice = 3000;
            //tvPrice = 6000;

            //int shoeCount, computerCount , chairCount , tvCount ;

            //Console.Write("Aldığınız Ayakkabı sayısını giriniz: ");
            //shoeCount = Int16.Parse(Console.ReadLine());

            //Console.Write("Aldığınız Bilgisayar sayısını giriniz: ");
            //computerCount = Int16.Parse(Console.ReadLine());

            //Console.Write("Aldığınız sandalye sayısını giriniz: ");
            //chairCount= Int16.Parse(Console.ReadLine());

            //Console.Write("Aldığınız tv sayısını giriniz: ");
            //tvCount = Int16.Parse(Console.ReadLine());
            //Console.WriteLine();
            //int totalPrice = shoePrice * shoeCount + computerPrice * computerCount + chairPrice * chairCount+ tvPrice * tvCount;

            //Console.WriteLine("TOPLAM ALIŞVERİŞ TUTARII: " + totalPrice);

            #endregion

            #region Klavyeden Ondalıklı Sayı işlemleri

            //double exam1, exam2, exam3, result;

            //Console.Write("Lütfen 1.Sınav notunu girin: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.Sınav notunu girin: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3.Sınav notunu girin: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 +  exam2 + exam3)/ 3;
            //Console.WriteLine();
            //Console.WriteLine("NOT ORTAALAMANIZ: "+ result);

            #endregion

            #region Klavyeden Karakter Girişleri

            //char gender;
            //Console.Write("Lütfen cinsiyetinizi seçin (erkek e) (kız k): ");
            //gender = char.Parse (Console.ReadLine());

            //if (gender == 'e')
            //{
            //    Console.WriteLine("Cinsiyetiniz Erkek");
            //}
            //else if (gender == 'k')
            //{
            //    Console.WriteLine("Cinsiyetiniz kız");
            //}
            //else
            //{
            //    Console.WriteLine("Hatalı Giriş Yaptınız.");
            //}

            #endregion
            Console.Read();
        }
    }
}
