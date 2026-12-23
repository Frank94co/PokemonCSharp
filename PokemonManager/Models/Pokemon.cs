using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models
{
    public class Pokemon
    {
        public const int MaxLevel = 100;

        private string _name;
        public string Name {
            get => _name;
            private set 
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre del Pokémon no puede estar vacío.", nameof(value));
                }
                _name = value.Trim();
            } 
        }
        public PokemonType Type { get; }
        public int Level { get; private set; }
        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public bool IsShiny { get; }
        public int Experience { get; private set; }
        public bool IsFainted => CurrentHealth == 0;
        public double HealthPercentage => (double)CurrentHealth / MaxHealth * 100;
        public int Power => (MaxHealth + Attack + Defense) * Level;
        public int ExperienceToNextLevel => Level == MaxLevel ? 0 : Level * 100;

        public Pokemon(string name, PokemonType type, int level, int maxHealth, int attack, int defense, bool isShiny)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Nombre no válido.", nameof(name));
            }
            if(!Enum.IsDefined(typeof(PokemonType), type))
            {
                throw new ArgumentException(nameof(type));
            }
            if(level < 1 || level > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level));
            }
            if(maxHealth <= 0 || maxHealth>999)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHealth));
            }
            if(attack <= 0 || attack > 255)
            {
                throw new ArgumentOutOfRangeException(nameof(attack));
            }
            if(defense <= 0 || defense > 255)
            {
                throw new ArgumentOutOfRangeException(nameof(defense));
            }
            _name = name.Trim();
            Type = type;
            Level = level;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Attack = attack;
            Defense = defense;
            IsShiny = isShiny;
            Experience = 0;
        }

        public Pokemon(string name, PokemonType type)
            : this(name, type, 5, 20, 10, 10, false)
        {
        }
        

        public void TakeDamage(int damage)
        {
            if(damage<=0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage));
            }
            CurrentHealth = Math.Max(0, CurrentHealth - damage);
        }

        public void Heal()
        {
            CurrentHealth = MaxHealth;
        }

        public void Heal(int amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
        }

        public void Rename(string newName)
        {
            Name = newName;
        }

        public void GainExperience(int amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            if(Level >= MaxLevel)
            {
                return;
            }
            long totalExperience = (long)Experience + amount;

            while (Level < MaxLevel && totalExperience >= ExperienceToNextLevel)
            {
                totalExperience -= ExperienceToNextLevel;
                LevelUp();
            }
            Experience = Level >= MaxLevel ? 0 : (int)totalExperience;
        }

        private void LevelUp()
        {
            if(Level >= MaxLevel)
            {
                return;
            }
            bool wasFainted = IsFainted;
            Level++;
            MaxHealth += 5;
            Attack += 2;
            Defense += 2;
            if(wasFainted)
            {
                CurrentHealth += 5;
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Nombre: {Name}");
            Console.WriteLine($"Tipo: {Type}");
            Console.WriteLine($"Nivel: {Level}");
            Console.WriteLine($"Salud: {CurrentHealth}/{MaxHealth}");
            Console.WriteLine($"Ataque: {Attack}");
            Console.WriteLine($"Defensa: {Defense}");
            Console.WriteLine($"Variocolor: {(IsShiny ? "Sí" : "No")}");
            Console.WriteLine($"XP: {Experience}/{ExperienceToNextLevel}");
            ShowHealthBar();
        }

        public void ShowHealthBar()
        {
            const int BarLength = 20;

            int filledBars = (int)( (double)CurrentHealth / MaxHealth * BarLength );

            Console.Write($"{Name}: [");

            for (int i = 0; i < BarLength; i++)
            {
                Console.Write(i < filledBars ? '█' : '░');
            }

            Console.WriteLine($"] {CurrentHealth}/{MaxHealth} PS");
        }

        public int GetPower()
        {
            return (MaxHealth + Attack + Defense) * Level;
        }
    }
}
