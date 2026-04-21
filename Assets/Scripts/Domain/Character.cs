namespace Domain
{
    public class Character
    {
        public string Name { get; private set; }
        public int MaxHP { get; private set; }
        public int CurrentHP { get; private set; }
        public int AttackPower { get; private set; }
        public int Defense { get; private set; }
        public bool IsDefending { get; private set; }

        public bool IsAlive => CurrentHP > 0;

        public Character(string name, int maxHP, int attackPower, int defense)
        {
            Name = name;
            MaxHP = maxHP;
            CurrentHP = maxHP;
            AttackPower = attackPower;
            Defense = defense;
        }

        public int TakeDamage(int rawDamage)
        {
            int reduction = IsDefending ? Defense * 2 : Defense;
            int damage = System.Math.Max(1, rawDamage - reduction);
            CurrentHP = System.Math.Max(0, CurrentHP - damage);
            return damage;
        }

        public void SetDefending(bool defending)
        {
            IsDefending = defending;
        }

        public void ResetTurn()
        {
            IsDefending = false;
        }
    }
}
