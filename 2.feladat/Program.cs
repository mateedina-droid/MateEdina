using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Írjon programot, amely a tömb adatai alapján meghatározza a hét legalacsonyabb és
            //legmagasabb hőmérsékletét és az átlaghőmérsékletet is !A program írja ki a minimum - és maximumértéket,
            //és az átlagot a konzolra.
            int[] hom = {12,8,-1,5,14,7, 2};
            int max = 0;
            int min = 0;
            Console.WriteLine($"A heti hőmérsékletek: {string.Join(" ", hom)}");
            for (int i = 0; i < hom.Length; i++)
            {
                max = Math.Max(max, hom[i]);
                min = Math.Min(min, hom[i]);
                
           
            }
            double szam1 = 0;
            foreach (int szam in hom)
            {
                szam1 = szam + szam1;
            }

            double atlag = szam1 / hom.Length;
            Console.WriteLine($"A legalacsonyabb hőmérséklet: {min}");
            Console.WriteLine($"A legmagasabb hőmérséklet: {max}");
            Console.WriteLine($"A átlag hőmérséklet: {Math.Round(atlag,1)}");






            Console.ReadKey();
        }
    }
}
