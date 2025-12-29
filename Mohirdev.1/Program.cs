using System;

namespace Mohirdev._1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ////1.Kalkulyator:
            ////Foydalanuvchidan ikkita raqam va operatsiyani(+, -, *, /) so'raydigan kalkulyator dasturini yozing va keyin operatsiya natijasini chop eting.
            ////Input = 5;
            ////Input = +;
            ////Input = 5;
            ////Output = 10;


            //Console.Write("input = ");
            //double a = double.Parse(Console.ReadLine());

            //Console.Write("input = ");
            //string amal = Console.ReadLine();

            //Console.Write("input = ");
            //double b = double.Parse(Console.ReadLine());

            //if (amal == "+") Console.WriteLine(a + b);
            //else if (amal == "-") Console.WriteLine(a - b);
            //else if (amal == "*") Console.WriteLine(a * b);
            //else if (amal == "/") Console.WriteLine(a / b);
            //else Console.WriteLine("amal ko'zda tutilmagan!");



            ////2.Raqamlar qatorining yig‘indisini hisoblash:
            ////Foydalanuvchidan N musbat butun sonni so‘ragan, so‘ngra 1 dan N gacha bo‘lgan barcha sonlar yig‘indisini hisoblab, natijani ekranga chiqaradigan dastur tuzing.
            ////Input = 10;
            ////Output = 55;

            //int input = int.Parse(Console.ReadLine());
            //int output = 0;

            //for (int i = 1; i < input; i++) output += i;

            //Console.WriteLine("output = " + output);



            ////3.Paritet tekshiruvi:
            ////Foydalanuvchi kiritgan raqamning juft yoki toq ekanligini aniqlaydigan va shunga mos ravishda xabarni chiqaradigan dastur tuzing.
            ////Input = 3;
            ////Output = “Toq”

            int input = int.Parse(Console.ReadLine());

            if (input % 2 == 0) Console.WriteLine("juft");
            else Console.WriteLine("toq");

        }
    }
}
