using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models
{
    public class Pokemon
    {
        public string Name { get; set; }
        public PokemonType Type { get; set; }
        public int Level { get; set; }
        public int MaxHealth { get; set; }
        public int CurrentHealth { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public bool IsShiny { get; set; }

        public Pokemon(string name, PokemonType type, int level, int maxHealth, int attack, int defense, bool isShiny)
        {
            Name = name;
            Type = type;
            Level = level;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Attack = attack;
            Defense = defense;
            IsShiny = isShiny;
        }

        public Pokemon(string name, PokemonType type)
            : this(name, type, 5, 20, 10, 10, false)
        {
        }
        
        public bool IsFainted()
        {
            return CurrentHealth <= 0;
        }

        public void TakeDamage(int damage)
        {
            if(damage<=0)
            {
                return;
            }
            CurrentHealth = Math.Max(0, CurrentHealth - damage);
        }

        public void Heal()
        {
            CurrentHealth = MaxHealth;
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
