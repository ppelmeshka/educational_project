namespace Gameplay;
using Model;

public static Enemy CreateRandom(Random random, double difficulty)
{
    int tip = random.Next(3);
    Enemy enemy;
    switch (tip)
    {
        case 0:
            enemy = new Enemy(
                name:"Гоблин",
                health: 50,
                attack: 8,
                experienceReward: 10,
                goldReward: 15
            );
            break;
        case 1:
            enemy = new Enemy(
                name: "Скелет",
                health: 75,
                attack: 12,
                experienceReward: 18,
                goldReward: 25
            );
            break;

        default:
            enemy = new Enemy(
                name: "Орк",
                health: 120,
                attack: 18,
                experienceReward: 30,
                goldReward: 40
            );
            break;
    }
    enemy.ApplyDifficulty(difficulty);
    return enemy;
}



















