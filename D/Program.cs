using Model;
using Gameplay;
using UI;
using GameStatistics;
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
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();

        HeroClass heroClass = ConsoleUI.ChooseHeroClass();

        switch (heroClass)
        {
            case HeroClass.Warrior:
                return new Player(name, heroClass, 120, 18, 10, 0, 3);
            case HeroClass.Mage:
                return new Player(name, heroClass, 80, 25, 4, 60, 5);
            default:
                return new Player(name, heroClass, 100, 21, 6, 0, 3);
        }
    }

    static double ChooseDifficulty()
    {
        Console.WriteLine("\nВыберите сложность:");
        Console.WriteLine("1 — Лёгкая");
        Console.WriteLine("2 — Обычная");
        Console.WriteLine("3 — Сложная");

        int choice = ConsoleUI.ReadChoice(1, 3);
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
            if (!player.IsAlive())
            {
                break;
            }

            Console.WriteLine($"\n================ КОМНАТА {i} ИЗ {totalRooms} ================");
            RoomType room = GenerateRoom(random);
            ProcessRoom(room, player, stats, difficulty, random);
            stats.RegisterRoom();
        }

        if (player.IsAlive())
        {
            Console.WriteLine("\n================ ФИНАЛЬНЫЙ БОСС ================");
            Enemy boss = EnemyGenerator.CreateBoss(difficulty);
            StartBattle(player, boss, stats, random);
        }
    }

    static RoomType GenerateRoom(Random random)
    {
        RoomType[] rooms = Enum.GetValues<RoomType>();
        return rooms[random.Next(rooms.Length)];
    }

    static void ProcessRoom(RoomType room, Player player, GameStatistics stats, double difficulty, Random random)
    {
        switch (room)
        {
            case RoomType.Empty:
                Console.WriteLine("Комната пуста. Здесь ничего нет.");
                break;

            case RoomType.Enemy:
                Console.WriteLine("В комнате находится противник!");
                Enemy enemy = EnemyGenerator.CreateRandom(random, difficulty);
                StartBattle(player, enemy, stats, random);
                break;

            case RoomType.StrongEnemy:
                Console.WriteLine("В комнате находится сильный противник!");
                Enemy strongEnemy = EnemyGenerator.CreateStrong(random, difficulty);
                StartBattle(player, strongEnemy, stats, random);
                break;

            case RoomType.Trap:
                int trapDamage = 15;
                player.TakeDamage(trapDamage);
                stats.RegisterDamageTaken(trapDamage);
                Console.WriteLine($"Вы наступили на ловушку! Получено {trapDamage} урона. HP: {player.Health}/{player.MaxHealth}");
                break;

            case RoomType.Treasure:
                ProcessTreasure(player, random);
                break;

            case RoomType.Rest:
                int healed = player.Heal(20);
                Console.WriteLine($"Вы нашли безопасное место для отдыха. Восстановлено {healed} HP. HP: {player.Health}/{player.MaxHealth}");
                break;

            case RoomType.Merchant:
                ProcessMerchant(player);
                break;
        }
    }

    static void ProcessTreasure(Player player, Random random)
    {
        Console.WriteLine("Вы нашли сундук!");
        int reward = random.Next(1, 4);

        if (reward == 1)
        {
            player.Potions++;
            Console.WriteLine("Внутри оказалось зелье!");
        }
        else if (reward == 2)
        {
            player.AddGold(25);
            Console.WriteLine("Внутри оказалось 25 золота!");
        }
        else
        {
            player.Attack += 2;
            Console.WriteLine("Вы нашли усиление оружия! Атака +2.");
        }
    }

    static void ProcessMerchant(Player player)
    {
        Console.WriteLine($"Вы встретили торговца. Ваше золото: {player.Gold}");
        Console.WriteLine("1 — Купить зелье (15 золота)");
        Console.WriteLine("2 — Купить увеличение атаки +3 (30 золота)");
        Console.WriteLine("3 — Уйти");

        int choice = ConsoleUI.ReadChoice(1, 3);

        if (choice == 1)
        {
            if (player.TrySpendGold(15))
            {
                player.Potions++;
                Console.WriteLine("Вы купили зелье!");
            }
            else
            {
                Console.WriteLine("Недостаточно золота.");
            }
        }
        else if (choice == 2)
        {
            if (player.TrySpendGold(30))
            {
                player.Attack += 3;
                Console.WriteLine("Атака увеличена на +3!");
            }
            else
            {
                Console.WriteLine("Недостаточно золота.");
            }
        }
    }

    static bool StartBattle(Player player, Enemy enemy, GameStatistics stats, Random random)
    {
        player.ResetBattleState();
        ConsoleUI.ShowEnemy(enemy);
        bool fled = false;

        while (player.IsAlive() && enemy.IsAlive() && !fled)
        {
            fled = PlayerTurn(player, enemy, stats, random);

            if (enemy.IsAlive() && !fled)
            {
                EnemyTurn(player, enemy, stats);
            }

            player.EndTurn();
        }

        if (enemy.IsAlive())
        {
            return false;
        }

        stats.RegisterKill();
        player.AddGold(enemy.GoldReward);
        bool levelUp = player.AddExperience(enemy.ExperienceReward);
        ConsoleUI.ShowReward(player, enemy, levelUp);
        return true;
    }

    static bool PlayerTurn(Player player, Enemy enemy, GameStatistics stats, Random random)
    {
        ConsoleUI.ShowBattleStatus(player, enemy);
        ConsoleUI.ShowBattleMenu(player);
        int choice = ConsoleUI.ReadChoice(1, 5);

        if (choice == 1)
        {
            int power = player.GetCurrentAttack();
            if (random.Next(100) < 20)
            {
                power *= 2;
                Console.WriteLine("КРИТИЧЕСКИЙ УДАР!");
            }
            int damage = enemy.TakeHit(power);
            stats.RegisterDamageDealt(damage);
            Console.WriteLine($"Вы наносите {damage} урона.");
        }
        else if (choice == 2)
        {
            if (player.UsePotion())
            {
                stats.RegisterPotion();
                Console.WriteLine($"Вы использовали зелье. HP: {player.Health}/{player.MaxHealth}");
            }
            else
            {
                Console.WriteLine("Невозможно использовать зелье.");
            }
        }
        else if (choice == 3)
        {
            player.IsDefending = true;
            Console.WriteLine("Вы заняли защитную позицию.");
        }
        else if (choice == 4)
        {
            Console.WriteLine("Вы сбежали из боя.");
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
                Console.WriteLine("Способность пока недоступна.");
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
            Console.WriteLine($"Яд: {enemy.Name} теряет {poison} HP.");
            if (!enemy.IsAlive())
            {
                return;
            }
        }

        int damage = player.TakeHit(enemy.Attack);
        stats.RegisterDamageTaken(damage);
        Console.WriteLine($"{enemy.Name} атакует: {damage} урона.");
    }

    static void FinishGame(Player player)
    {
        if (player.IsAlive())
        {
            Console.WriteLine($"\nПОБЕДА! {player.Name} победил Хранителя Тьмы и выбрался из подземелья!");
        }
        else
        {
            Console.WriteLine($"\nПОРАЖЕНИЕ. {player.Name} погиб в подземелье.");
        }
    }
}



