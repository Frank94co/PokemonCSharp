using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Interfaces
{
    public interface IBattleParticipant
    {
        string Name { get; }
        PokemonType Type { get; }
        int Level { get; }
        int Attack { get; }
        int Defense { get; }
        int CurrentHealth { get; }
        bool IsFainted { get; }
        Move GetSpecialAttack();
        double GetAttackMultiplier();

        void TakeDamage(int damage);
        void GainExperience(int amount);
    }
}
