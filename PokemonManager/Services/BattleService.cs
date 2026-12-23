using PokemonManager.Interfaces;
using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Services
{
    public class BattleService
    {
        public double GetEffectiveness(PokemonType attacker, PokemonType defender)
        {
            if(attacker == PokemonType.Normal || defender == PokemonType.Normal)
            {
                return 1.0;
            }
            return (attacker, defender) switch
            {
                (PokemonType.Fire, PokemonType.Grass) => 2.0,
                (PokemonType.Water, PokemonType.Fire) => 2.0,
                (PokemonType.Grass, PokemonType.Water) => 2.0,
                _ => 0.5
            };
        }

        public void ExecuteTurn(IBattleParticipant attacker, IBattleParticipant defender, IBattleStrategy strategy)
        {
            if (attacker.IsFainted || defender.IsFainted)
            {
                return;
            }

            Move move = strategy.ChooseMove(attacker, defender);

            double effectiveness = GetEffectiveness(move.Type, defender.Type);

            double abilityMultiplier = move.Type == attacker.Type ? attacker.GetAttackMultiplier() : 1.0;

            bool isCritical = Random.Shared.Next(100) < 10;

            double criticalMultiplier = isCritical ? 1.5 : 1.0;

            double baseDamage = (double)attacker.Level * attacker.Attack / defender.Defense;

            double finalDamage = baseDamage * (move.Power / 40.0) * effectiveness * abilityMultiplier * criticalMultiplier;

            int damage = Math.Max(1, (int)Math.Floor(finalDamage));

            Console.WriteLine($"{attacker.Name} usó {move.Name}.");

            if (abilityMultiplier > 1)
                Console.WriteLine("¡Habilidad especial activada!");

            if (isCritical)
                Console.WriteLine("¡Golpe crítico!");

            if (effectiveness > 1)
                Console.WriteLine("¡Es supereficaz!");
            else if (effectiveness < 1)
                Console.WriteLine("No es muy eficaz...");

            defender.TakeDamage(damage);

            Console.WriteLine($"Daño: {damage}");

            Console.WriteLine(
                $"{defender.Name}: " +
                $"{defender.CurrentHealth} PS");
        }

        public IBattleParticipant RunBattle(IBattleParticipant first, IBattleParticipant second, IBattleStrategy strategyFirst, IBattleStrategy strategySecond)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);

            if (ReferenceEquals(first, second))
                throw new ArgumentException("Un Pokémon no puede luchar consigo mismo.");

            if (first.IsFainted || second.IsFainted)
                throw new InvalidOperationException("Ambos Pokémon deben estar conscientes.");

            int round = 0;

            while (!first.IsFainted &&!second.IsFainted)
            {
                Console.WriteLine($"\n=== RONDA {++round} ===");

                ExecuteTurn(first, second, strategyFirst);

                if (!second.IsFainted)
                    ExecuteTurn(second, first, strategySecond);
            }

            IBattleParticipant winner = first.IsFainted ? second : first;
            IBattleParticipant loser = first.IsFainted ? first : second;
            int experience = loser.Level * 20;

            winner.GainExperience(experience);

            Console.WriteLine(
                $"\nGanador: {winner.Name}");

            Console.WriteLine(
                $"Recompensa: {experience} XP");

            return winner;
        }
    }
}
