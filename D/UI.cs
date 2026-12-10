namespace UI;
using Model;
using gameStatics;

using static System.Console;

public static class ConsoleUI
{
    public static void EventTitle(string ivent)
    {
        switch (ivent)
        {
            case "startGame":
                ivent = "Подземелье и драконы";
                break;
            case "Person":
                ivent = "Создание персонажа";
                break;
            case "Dange":
                ivent = "Подземелье";
                break;
                
        }
        int padLeft = (WindowWidth - ivent.Length) / 2;
        WriteLine("=========================================");
        WriteLine(ivent.PadLeft(ivent.Length + padLeft));
        WriteLine("=========================================");
    }

    public static void ShowTitle()
    {
        EventTitle("startGame");
        WriteLine(@"Выбор действия:
1. 
2
3
4
");
        ReadChoices(1, 4);
    }

    public static int ReadChoices(int min, int max)
    {
        int choice;
        do
        {
            int.TryParse(ReadLine(), out choice);
            if (choice < min || choice > max)
            {
                WriteLine("Ошибка, выбирай из списка");
            }
        } 
        while (choice < min || choice > max);
        return choice;
    }

    public static string ChooseHeroClass()
    {
        WriteLine(@"Выбор класса:
1. Воин
2. Маг
3. Разбойник");
        string class_p;
        switch (ReadChoices(1, 3))
        {
         case 1:
             class_p = "Warrior";
             break;
         case 2:
             class_p = "Mage";
             break;
         case 3:
             class_p = "Bandit";
             break;
         
        }
        return class_p;
    }

    public static void ShowPlayer(Player player)
    {
        WriteLine($@"Характеристики ващего персонажа:
Имя: {player.Name}, 
Класс: {player.Class}, 
Уровень: {player.Level},
Опыт: {(player.Ex / (player.Level * 100))}, 
Текущие здоровье: {player.Health}, 
Ваша атака: {player.Attack},
Броня: {player.Defense}, 
Количество зелий: {player.Potions}, 
Количество золата: {player.Gold}");
        if (player.Class == "Mage")
        {
            WriteLine($"Текущая мана{player.Mana}");
        }

    }

    public static void ShowEnemy(Enemy enemy)
    {
        WriteLine($@"Ваш противнк:
Имя: {enemy.Name},  
Текущие/максимальное здоровье: {enemy.Health}/{enemy.MaxHealth}, 
Aтака: {enemy.Attack},
Броня: {enemy.Defense}");
    }

    public static void ShowBattleStatus(Player player, Enemy enemy)
    {
        WriteLine($"{player.Name}:{player.Health}/{player.MaxHealth},{player.Attack},{player.Defense}");
        if (player.Class == "Mage")
        {
            WriteLine($"{player.Mana}/{player.MaxMana}");
        }
        WriteLine($"{enemy.Name}:{enemy.Health}/{enemy.MaxHealth},{enemy.Attack},{enemy.Defense}");
    }

    public static void GetAbilityName(HeroClass heroClass)
    {
        
    }

    public static void ShowBattleMenu(Player player)
    {
        WriteLine($@"Выбор действия:
1 — Атака,
 2 — Зелье,
 3 — Защита,
 4 — Побег,
 5 — {player.Ability} {player.IsDefending}");
    }

    public static void ShowAbilityUsed(Player player, int damage)
    {
        WriteLine("attak in ",damage);
    }

    public static void ShowReward(Player player, Enemy enemy, bool levelUp)
    {
        WriteLine($"Получено{enemy.GoldReward},{enemy.ExperienceReward}");
    }

    public static void ShowStatistics(gameStatistics stats)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("         СТАТИСТИКА ПРИКЛЮЧЕНИЯ         ");
        Console.WriteLine("========================================");
        Console.WriteLine($"Пройдено комнат:      {stats.RoomsPassed}");
        Console.WriteLine($"Побеждено врагов:     {stats.EnemiesDefeated}");
        Console.WriteLine($"Использовано зелий:   {stats.PotionsUsed}");
        Console.WriteLine($"Нанесено урона:       {stats.DamageDealt}");
        Console.WriteLine($"Получено урона:       {stats.DamageTaken}");
        Console.WriteLine("========================================");
    }
    
}