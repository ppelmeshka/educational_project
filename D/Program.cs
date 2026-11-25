using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Console;

namespace HelloWorld
{
    public class Program
    {
        public static void Main()
        {
            Menu();
        }
        

        private static void Menu()
        {
            WriteLine("=========================================");
            WriteLine("          CHARACTER GENERATOR");
            WriteLine("=========================================");

            Write("введите имя: ");
            string name = ReadLine();

            Write("введите рассу: ");
            string rass = ReadLine();

            Write("введите класс: ");
            string clas = ReadLine();

            Write("введите возраст: ");
            int age = int.Parse(ReadLine());

            WriteLine("=========================================");
            WriteLine("          СОЗДАННЫЙ ПЕРСОНАЖ    ");
            WriteLine("=========================================");

            WriteLine($"Имя: {name}, раса: {rass}, класс: {clas} возраст: {age}");

            WriteLine(@"Добавьте характеристики персонажа:
сила;
ловкость;
интеллект.");
            Write("введите силу: ");
            int whelm = int.Parse(ReadLine());

            Write("введите ловкость: ");
            int swift = int.Parse(ReadLine());

            Write("введите Интелект: ");
            int agil = int.Parse(ReadLine());

            int sum = whelm + swift + agil;
            int hil = 100 + (whelm * 10);
            int atak = (whelm * 2) + swift;
            int man = 50 + (agil * 5);

            WriteLine("=========================================");
            WriteLine("          СОЗДАННЫЙ ПЕРСОНАЖ    ");
            WriteLine("=========================================");

            WriteLine($"Имя: {name}, раса: {rass}, класс: {clas} возраст: {age}");
            WriteLine($@"силу: {name}, ловкость: {rass}, Интелект: {clas},
сумма аспектов: {sum}, Здоровье: {man}, Мана: {atak}, Атака: {atak}");
            WriteLine($"броня: {swift * 2}, крит атака: {(swift * 3) + (atak * 21)}");
            Dange(whelm, swift, agil);
        }

        
        
        private static void Dange(int whelm,int swift,int agil)
        {
            WriteLine(@"
=========================================
          ПОДЗЕМЕЛЬЕ    
=========================================");
            for (int i = 0; i < 7; i++)
            {
                WriteLine(@$"
=========================================
          КОМНАТА {i + 1}    
=========================================");
                Fite(whelm, swift, agil);
            }
            
            
            
            
            
            
            
        }


        private static void Fite(int whelm,int swift,int agil)
        {
            int sum = whelm + swift + agil;
            int hil = 100 + (whelm * 10);
            int atak = (whelm * 2) + swift;
            int man = 50 + (agil * 5);
            int gobl_h = 255;
            while (hil != 0 && gobl_h != 0)
            {
                WriteLine(@$"1
2
3
4
5
6");
                
            }
        }
        
        
        
        
        
    }

    
    
    
}







