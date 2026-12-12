namespace Model;

public class Enemy
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int ExperienceReward { get; set; }
    public int GoldReward { get; set; }
    public int PoisonTurns { get; set; }
    public int PoisonDamage { get; set; }

    public Enemy(string name, int health, int attack, int defense, int experienceReward, int goldReward)
    {
        Name = name;
        MaxHealth = health;
        Health = health;
        Attack = attack;
        Defense = defense;
        ExperienceReward = experienceReward;
        GoldReward = goldReward;

    }
    

    public bool IsAlive => Health > 0;

    public int TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            return 0;
        }
        else
        {
            return Health;
        }
    }

    public int TakeHit(int attackPower)
    {
        attackPower -= Defense;
        if (attackPower < 1)
        {
            return TakeDamage(1);
        }
        else
        {
            return TakeDamage(attackPower);

        }
    }

    public void ApplyDifficulty(double multiplier)
    {
        MaxHealth = (int)(MaxHealth * multiplier);
        Health = MaxHealth;
        Attack = (int)(Attack * multiplier);
    }

    public void ApplyPoison(int damagePerTurn, int turns)
    {
        PoisonDamage = damagePerTurn;
        PoisonTurns = turns;
    }

    public int ProcessPoison()
    {
        if (PoisonTurns > 0)
        {
            PoisonTurns -= 1;
            TakeDamage(PoisonDamage);
            return PoisonDamage;
        }
        else
        {
            return 0;
        }
    }
    
    
}

public class Player
{
    public string Name { get; set; }
    public HeroClass Class { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Mana { get; set; }
    public int MaxMana { get; set; }
    public int Potions { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; }
    public int Ex { get; set; }
    public bool  IsDefending { get; set; }
    public int AbilityCooldown { get; set; }
    public int RageTurns { get; set; }
    public string Ability { get; set; }

    public Player(string name, int health, HeroClass heroClass, int attack, int defense, int mana, int potions)
    {
        Name = name;
        Class = heroClass;
        Attack = attack;
        Defense = defense;
        MaxHealth = health;
        MaxMana = mana;
        Potions = potions;
        Gold = 0;
        Level = 1;
        Ex = 0;
        Class = heroClass;
        switch (Class)
        { 
            case HeroClass.Warrior:
                Ability = "Rage";
                break;
            case HeroClass.Mage:
                Ability = "MagekAttak";
                break;
            case HeroClass.Bandit:
                Ability = "PotionsAttak";
                break;
        }
    }
    //основа, так сказать база
    
    public bool IsAlive => Health > 0;
    
    public int TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
        {
            return 0;
        }
        else{ return Health; }
    }

    public int TakeHit(int attackPower)
    {
        attackPower -= Defense;
        if (IsDefending)
        {
            attackPower /= 2;
            IsDefending  = false;
        }
        if (attackPower < 1)
        {
            return TakeDamage(1);
        }
        else
        {
            return TakeDamage(attackPower);
        }
    }

    public int Heal(int amountHeal)
    { 
// H дельта выхода из макс хп
        int H = MaxHealth - amountHeal - Health;
        if (H < 0) { amountHeal -= H; }
        Health += amountHeal;
        return amountHeal;
    }

    public bool UsePotion()
    {
        if (Potions > 0 && Health > 0)
        {
            Potions -= 1;
            Heal(30);
            return true;
        }
        else{return false;}
    }

    public void AddGold(int amountGold)
    {
        Gold += amountGold;
    }

    public bool TrySpendGold(int price)
    {
        if (Gold >= price)
        {
            Gold -= price;
            return true;
        }
        else
        {
            return false;
        }
    }
    
    
    
    //фишечки
    public int GetCurrentAttack()
    {
        if (RageTurns > 0)
        {
            return RageTurns * 3 /2;
        }
        else
        {
            return RageTurns;
        }
    }

    public bool CanUseAbility()
    {
        if (AbilityCooldown > 0 || (Class == HeroClass.Mage && Mana < 20))
        {
            return false;
        }
        else
        {
            return  true;
        }
    }

    public int UseAbility(Enemy enemy)
    {
        int dmg = 0;
        switch(Class) 
        {
            case HeroClass.Warrior:
                RageTurns = 3;
                AbilityCooldown = 5;
                dmg = enemy.TakeHit(GetCurrentAttack());
                break;
            case HeroClass.Mage:
                Mana -= 20;
                AbilityCooldown = 3;
                dmg = enemy.TakeDamage(Attack * 2);
                break;
            case HeroClass.Bandit:
                AbilityCooldown = 4;
                dmg = enemy.TakeHit(Attack);
                enemy.ApplyPoison(6, 3);
                break;
        }

        return dmg;
    }

    public void EndTurn()
    {
        AbilityCooldown--;
        RageTurns--;
        Mana += 5;
        Mana = Math.Min(Mana, MaxMana);
    }

    public void ResetBattleState()
    {
        (AbilityCooldown, RageTurns, IsDefending) = (0, 0, false);
    }

    public void AddExperience(int amount)
    {
        if (Ex >= Level * 100)
        {
            LevelUp();
        }
    }

    public void LevelUp()
    {
        Level++;
        switch (Class)
        {
            case HeroClass.Warrior:
                MaxHealth += 20;
                Attack += 2;
                Defense += 1;
                break;
            case HeroClass.Mage:
                MaxHealth += 10;
                Attack += 3;
                MaxMana += 15;
                break;
            case HeroClass.Bandit:
                MaxHealth += 15;
                Attack += 3;
                break;
        }
        Health = MaxHealth;
        Mana =  MaxMana;
                
        
    }
    
    public enum RoomType { Empty, Enemy, StrongEnemy, Trap, Treasure, Rest, Merchant }
    
}

public enum HeroClass {Warrior, Mage, Bandit}















