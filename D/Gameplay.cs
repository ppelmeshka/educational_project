namespace Gameplay;
using Model;

public static class EnemyFactory
{

    public static Enemy CreateRandom(Random random, double difficulty)
    {
        int tip = random.Next(3);
        Enemy enemy;
        switch (tip)
        {
            case 0:
                enemy = new Enemy("Гоблин",50,8,2,10,15);
                break;
            case 1:
                enemy = new Enemy("Скелет",75,12,1,18,25);
                break;

            default:
                enemy = new Enemy("Орк",90,16,5,30,40);
                break;
        }

        enemy.ApplyDifficulty(difficulty);
        return enemy;
    } 
    
    public static Enemy CreateStrong(Random random, double difficulty)
        {
            Enemy enemy;
            enemy = CreateRandom(random, difficulty * 1.5);
            enemy.Name = $"Сильный {enemy.Name}";
            enemy.ExperienceReward = (int)(enemy.ExperienceReward * 1.5);
            enemy.GoldReward = (int)(enemy.GoldReward * 1.5);
            return enemy;
        }

    public static Enemy CreateBoss(double difficulty)
    {
        Enemy enemy = new Enemy("Хранитель подземелья",150,20,8,50,100);
        enemy.ApplyDifficulty(difficulty);
        return enemy;
    } 

}


















