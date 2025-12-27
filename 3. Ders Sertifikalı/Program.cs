using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace _3.Ders_Sertifikalı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Karar Yapıları  IF

            //Console.Write("Lütfen Şifreyi Girin: ");
            //string password = Console.ReadLine();
            //{   if (password == "abcd")

            //    Console.WriteLine("Şifre Doğru");

            //else
            //    Console.WriteLine("Şifre Hatalı");
            // }


            //string capital, country;
            //Console.Write("Başkenti Giriniz: ");
            //capital = Console.ReadLine();

            //Console.Write("Ülkeyi Giriniz: ");
            //country = Console.ReadLine();

            //if (capital == "ankara"  &  country =="türkiye")
            //    Console.WriteLine("Bilgiler Doğru");
            //else
            //    Console.WriteLine("Hatalı Bilgiler");


            //int number1;
            //Console.Write("Sayıyı girin: ");
            //number1= int.Parse(Console.ReadLine());
            //if (number1 ==5)
            //    Console.WriteLine("Sayı doğru");
            //else
            //    Console.WriteLine("Hatalı");


            //double exam1, exam2, exam3, avarage, totalexampoint;
            //string result;

            //Console.Write("1.Sınav Sonucunu Girin:");
            //exam1 = double.Parse(Console.ReadLine());
            //Console.Write("2.Sınav Sonucunu Girin:");
            //exam2 = double.Parse(Console.ReadLine());
            //Console.Write("3.Sınav Sonucunu Girin:");
            //exam3 = double.Parse(Console.ReadLine());
            //totalexampoint= exam2 + exam3 + exam1;
            //avarage = totalexampoint/3;
            //Console.WriteLine("Ortalamanız: " + avarage);

            //if (avarage>0 & avarage< 50)
            //    Console.WriteLine("Kaldınız");
            //else if (avarage>=50 & avarage< 60)
            //    Console.WriteLine("1 Aldınız");
            //else if (avarage>=60 & avarage<75)
            //    Console.WriteLine("2 Aldınız");
            //else if (avarage>=75 & avarage<85)
            //    Console.WriteLine("3 aldınız");
            //else if (avarage>=85 & avarage<95)
            //    Console.WriteLine("4 aldınız");
            //else if (avarage>=95 & avarage<=100)
            //    Console.WriteLine("5 aldınız tebrikler...");
            //else
            //    Console.WriteLine("Hatalı Tuşladınız");


            //string city;
            //Console.Write("Lütfen şehir girişi yapınız:");
            //city = Console.ReadLine();

            //if (city == "ankara" | city == "Batman" | city == "Bitlis" | city == "antalya")
            //    Console.WriteLine("Şehir Mevcut");
            //else
            //{
            //    Console.WriteLine("Şehir Mevcut Değil");
            //}


            //string username;
            //Console.WriteLine("Lütfen kullanıcı adı girin");
            //username = Console.ReadLine();
            //if (username == "admin")
            //    Console.WriteLine("hoşgeldiniz");
            //else
            //    Console.WriteLine("Hatalı kullanıcı adı");
            #endregion

            #region Mod İşlemleri

            //int number1 = 57;
            //double result = number1 % 5;
            //Console.WriteLine(result);

            //Console.Write("Lütfen sayı giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());

            //Console.Write("2. sayıyı girin: ");
            //int number2 = int.Parse(Console.ReadLine());

            //double islem = number1 % number2;
            //Console.WriteLine("Birinci Sayının İkinci Sayıya Bölümünden kalan:  "+ islem);

            //if (islem % 2 == 0)
            //    Console.WriteLine("Kalan Sayı çifttir");
            //else
            //    Console.WriteLine("Kalan Sayı tektir");

            //char team;

            //while (true)
            //{
            //    Console.Write("3 Büyükten tuttuğunuz takımın ilk harfini girin:");
            //    team = char.Parse(Console.ReadLine());
            //    if (team =='G'| team =='g')
            //    {
            //        Console.WriteLine("Yaşasın Galatasaray");
            //        break;
            //    }
            //    else if (team =='F' | team == 'f')
            //    {
            //        Console.WriteLine("Yaşasın Fenerbahçe");
            //        break;
            //    }
            //    else if (team == 'b'|  team == 'B')
            //    {
            //        Console.WriteLine("Yaşasın Beşiktaş");
            //        break;
            //    }
            //    else
            //        Console.WriteLine("3 büyükten birini girmediniz");

            #endregion

            #region switchcase

            //Console.Write("Lütfen ay girişi yapınız: ");
            //int monthnmber1 = int.Parse(Console.ReadLine());
            //switch (monthnmber1)
            //{
            //    case 1: Console.Write("Ocak"); break;
            //    case 2: Console.Write("Şubat"); break;
            //    case 3: Console.Write("Mart"); break;
            //    case 4: Console.Write("Nisan"); break;
            //    case 5: Console.Write("Mayıs"); break;
            //    case 6: Console.Write("Haziran"); break;
            //    case 7: Console.Write("Temmuz"); break;
            //    case 8: Console.Write("Ağustos"); break;
            //    case 9: Console.Write("Eylül"); break;
            //    case 10: Console.Write("Ekim"); break;
            //    case 11: Console.Write("Kasım"); break;
            //    case 12: Console.Write("Aralık"); break;
            //    default: Console.WriteLine("hatalı veri girişi"); break;


            //Console.WriteLine("Lütfen Karakter Adını Girin: ");
            //string isim = Console.ReadLine().ToLower().Trim();

            //switch (isim) 
            //{
            //    case "ayaka":
            //    case "Ayaka":
            //        Console.WriteLine("Kamisato Ayaka"); break;
            //    case "arlechinno": Console.WriteLine("Fatui Arlechinno"); break;
            //    default: Console.WriteLine("böyle bişi yok"); break;
            }
            #endregion

        }
    }
