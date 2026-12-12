using Model;
using Gameplay;
using UI;
using static System.Console;
namespace DungeonGame;

public class Program
{
    public static void Main()
    {
        Random random = new Random();
    
        ConsoleUI.ShowTitle();
        Player player = CreateCharacter();
        double difficulty = ChooseDifficulty();
        GameStatistics stats = new GameStatistics();

        ConsoleUI.ShowPlayer(player);
        RunDungeon(player, stats, difficulty, random);

        ConsoleUI.ShowStatistics(stats);
        FinishGame(player);
    }

    static Player CreateCharacter()
    {
        Write("Введите имя: ");
        string name = ReadLine();

        HeroClass heroClass = ConsoleUI.ChooseHeroClass();

        switch (heroClass)
        {
            case HeroClass.Warrior:
                return new Player(name, 120, heroClass, 18, 10, 0, 3);
            case HeroClass.Mage:
                return new Player(name, 80, heroClass, 25, 4, 60, 5);
            case HeroClass.Bandit:
                return new Player(name, 100, heroClass, 21, 6, 0, 3);
        }
        return new Player(name, 0, heroClass, 0, 0, 0, 0);
    }

    static double ChooseDifficulty()
    {
        WriteLine("\nВыберите сложность:");
        WriteLine("1 — Лёгкая");
        WriteLine("2 — Обычная");
        WriteLine("3 — Сложная");

        int choice = ConsoleUI.ReadChoices(1, 3);
        if (choice == 1)
        {
            return 0.8;
        }
        if (choice == 3)
        {
            return 1.3;
        }
        return 1.0;
    }

    static void RunDungeon(Player player, GameStatistics stats, double difficulty, Random random)
    {
        int totalRooms = 5;

        for (int i = 1; i <= totalRooms; i++)
        {
            if (!player.IsAlive)
            {
                break;
            }

            Console.WriteLine($"\n================ КОМНАТА {i} ИЗ {totalRooms} ================");
            Player.RoomType room = GenerateRoom(random);
            ProcessRoom(room, player, stats, difficulty, random);
            stats.RegisterRoom();
        }

        if (player.IsAlive)
        {
            WriteLine("\n================ ФИНАЛЬНЫЙ БОСС ================");
            Enemy boss = EnemyFactory.CreateBoss(difficulty);
            StartBattle(player, boss, stats, random);
        }
    }

    static Player.RoomType GenerateRoom(Random random)
    {
        Player.RoomType[] rooms = Enum.GetValues<Player.RoomType>();
        return rooms[random.Next(rooms.Length)];
    }

    static void ProcessRoom(Player.RoomType room, Player player, GameStatistics stats, double difficulty, Random random)
    {
        switch (room)
        {
            case Player.RoomType.Empty:
                WriteLine("Комната пуста. Здесь ничего нет.");
                break;

            case Player.RoomType.Enemy:
                WriteLine("В комнате находится противник!");
                Enemy enemy = EnemyFactory.CreateRandom(random, difficulty);
                StartBattle(player, enemy, stats, random);
                break;

            case Player.RoomType.StrongEnemy:
                WriteLine("В комнате находится сильный противник!");
                Enemy strongEnemy = EnemyFactory.CreateStrong(random, difficulty);
                StartBattle(player, strongEnemy, stats, random);
                break;

            case Player.RoomType.Trap:
                int trapDamage = 15;
                player.TakeDamage(trapDamage);
                stats.RegisterDamageTaken(trapDamage);
                WriteLine($"Вы наступили на ловушку! Получено {trapDamage} урона. HP: {player.Health}/{player.MaxHealth}");
                break;

            case Player.RoomType.Treasure:
                ProcessTreasure(player, random);
                break;

            case Player.RoomType.Rest:
                int healed = player.Heal(20);
                WriteLine($"Вы нашли безопасное место для отдыха. Восстановлено {healed} HP. HP: {player.Health}/{player.MaxHealth}");
                break;

            case Player.RoomType.Merchant:
                ProcessMerchant(player);
                break;
        }
    }

    static void ProcessTreasure(Player player, Random random)
    {
        WriteLine("Вы нашли сундук!");
        int reward = random.Next(1, 4);

        if (reward == 1)
        {
            player.Potions++;
            WriteLine("Внутри оказалось зелье!");
        }
        else if (reward == 2)
        {
            player.AddGold(25);
            WriteLine("Внутри оказалось 25 золота!");
        }
        else
        {
            player.Attack += 2;
            WriteLine("Вы нашли усиление оружия! Атака +2.");
        }
    }

    static void ProcessMerchant(Player player)
    {
        WriteLine($"Вы встретили торговца. Ваше золото: {player.Gold}");
        WriteLine("1 — Купить зелье (15 золота)");
        WriteLine("2 — Купить увеличение атаки +3 (30 золота)");
        WriteLine("3 — Уйти");

        int choice = ConsoleUI.ReadChoices(1, 3);

        if (choice == 1)
        {
            if (player.TrySpendGold(15))
            {
                player.Potions++;
                WriteLine("Вы купили зелье!");
            }
            else
            {
                WriteLine("Недостаточно золота.");
            }
        }
        else if (choice == 2)
        {
            if (player.TrySpendGold(30))
            {
                player.Attack += 3;
                WriteLine("Атака увеличена на +3!");
            }
            else
            {
                WriteLine("Недостаточно золота.");
            }
        }
    }

    static bool StartBattle(Player player, Enemy enemy, GameStatistics stats, Random random)
    {
        player.ResetBattleState();
        ConsoleUI.ShowEnemy(enemy);
        bool fled = false;

        while (player.IsAlive && enemy.IsAlive && !fled)
        {
            fled = PlayerTurn(player, enemy, stats, random);

            if (enemy.IsAlive && !fled)
            {
                EnemyTurn(player, enemy, stats);
            }

            player.EndTurn();
        }

        if (enemy.IsAlive)
        {
            return false;
        }
        return true;
    }

    static bool PlayerTurn(Player player, Enemy enemy, GameStatistics stats, Random random)
    {
        ConsoleUI.ShowBattleStatus(player, enemy);
        ConsoleUI.ShowBattleMenu(player);
        int choice = ConsoleUI.ReadChoices(1, 5);

        if (choice == 1)
        {
            int power = player.GetCurrentAttack();
            if (random.Next(100) < 20)
            {
                power *= 2;
                WriteLine("КРИТИЧЕСКИЙ УДАР!");
            }
            int damage = enemy.TakeHit(power);
            stats.RegisterDamageDealt(damage);
            WriteLine($"Вы наносите {damage} урона.");
        }
        else if (choice == 2)
        {
            if (player.UsePotion())
            {
                stats.RegisterPotion();
                WriteLine($"Вы использовали зелье. HP: {player.Health}/{player.MaxHealth}");
            }
            else
            {
                WriteLine("Невозможно использовать зелье.");
            }
        }
        else if (choice == 3)
        {
            player.IsDefending = true;
            WriteLine("Вы заняли защитную позицию.");
        }
        else if (choice == 4)
        {
            WriteLine("Вы сбежали из боя.");
            return true;
        }
        else if (choice == 5)
        {
            if (player.CanUseAbility())
            {
                int damage = player.UseAbility(enemy);
                stats.RegisterDamageDealt(damage);
                ConsoleUI.ShowAbilityUsed(player, damage);
            }
            else
            {
                WriteLine("Способность пока недоступна.");
            }
        }

        return false;
    }

    static void EnemyTurn(Player player, Enemy enemy, GameStatistics stats)
    {
        int poison = enemy.ProcessPoison();
        if (poison > 0)
        {
            stats.RegisterDamageDealt(poison);
            WriteLine($"Яд: {enemy.Name} теряет {poison} HP.");
            if (!enemy.IsAlive)
            {
                return;
            }
        }

        int damage = player.TakeHit(enemy.Attack);
        stats.RegisterDamageTaken(damage);
        WriteLine($"{enemy.Name} атакует: {damage} урона.");
    }

    static void FinishGame(Player player)
    {
        if (player.IsAlive)
        {
            WriteLine($"\nПОБЕДА! {player.Name} победил Хранителя Тьмы и выбрался из подземелья!");
        }
        else
        {
            WriteLine($"\nПОРАЖЕНИЕ. {player.Name} погиб в подземелье.");
        }
    }
}



