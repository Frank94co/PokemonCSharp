using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Services
{
    public class BattleService
    {
        public double GetEffectiveness(PokemonType attackerType, PokemonType defenderType)
        {
            return (attackerType, defenderType) switch
            {
                (PokemonType.Fire, PokemonType.Grass) => 2.0,
                (PokemonType.Grass, PokemonType.Water) => 2.0,
                (PokemonType.Water, PokemonType.Fire) => 2.0,
                _ => 0.5
            };
        }

        public (int Damage, bool IsCritical) CalculateDamage( Pokemon attacker, Pokemon defender)
        {
            double baseDamage = (double)attacker.Level * attacker.Attack / defender.Defense;

            double effectiveness = GetEffectiveness( attacker.Type, defender.Type);

            bool isCritical = Random.Shared.Next(100) < 10;

            double multiplier = isCritical ? 1.5 : 1.0;

            int damage = Math.Max( 1,
                (int)Math.Floor( baseDamage * effectiveness * multiplier )
            );

            return (damage, isCritical);
        }

        public void ExecuteTurn( Pokemon attacker, Pokemon defender)
        {
            if (attacker.IsFainted|| defender.IsFainted)
            {
                return;
            }

            var result = CalculateDamage( attacker, defender );

            double effectiveness = GetEffectiveness( attacker.Type, defender.Type );

            Console.WriteLine( $"{attacker.Name} ataca a {defender.Name}." );

            if (result.IsCritical)
                Console.WriteLine("¡Golpe crítico!");

            if (effectiveness > 1)
                Console.WriteLine("¡Es supereficaz!");
            else if (effectiveness < 1)
                Console.WriteLine("No es muy eficaz...");

            defender.TakeDamage(result.Damage);

            Console.WriteLine( $"Daño: {result.Damage}" );

            defender.ShowHealthBar();

            if (defender.IsFainted)
            {
                Console.WriteLine( $"¡{defender.Name} se ha debilitado!" );
            }
        }

        public Pokemon RunBattle(Pokemon first, Pokemon second)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);

            if (ReferenceEquals(first, second))
                throw new ArgumentException("Un Pokémon no puede combatir consigo mismo.");

            if (first.IsFainted || second.IsFainted)
                throw new InvalidOperationException("Ambos Pokémon deben estar conscientes.");

            int round = 0;

            while (!first.IsFainted && !second.IsFainted)
            {
                round++;

                Console.WriteLine($"\n=== RONDA {round} ===");

                ExecuteTurn(first, second);

                if (second.IsFainted)
                    break;

                ExecuteTurn(second, first);
            }

            Pokemon winner = first.IsFainted ? second : first;

            Pokemon loser = first.IsFainted ? first : second;

            int earnedExperience = loser.Level * 20;
            int previousLevel = winner.Level;

            winner.GainExperience(earnedExperience);

            Console.WriteLine($"\nGanador: {winner.Name}");

            Console.WriteLine($"Recompensa: {earnedExperience} XP");

            if (winner.Level > previousLevel)
            {
                Console.WriteLine(
                    $"¡{winner.Name} ha subido " +
                    $"al nivel {winner.Level}!");
            }

            return winner;
        }
    }
}
