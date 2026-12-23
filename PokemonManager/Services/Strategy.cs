using PokemonManager.Interfaces;
using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Services
{
    public sealed class AggressiveStrategy: IBattleStrategy
    {
        public Move ChooseMove( IBattleParticipant attacker, IBattleParticipant defender)
        {
            return attacker.GetSpecialAttack();
        }
    }

    public sealed class ConservativeStrategy
        : IBattleStrategy
    {
        public Move ChooseMove(IBattleParticipant attacker, IBattleParticipant defender)
        {
            return new Move("Placaje", PokemonType.Normal, 35);
        }
    }

    public sealed class AdaptiveStrategy
        : IBattleStrategy
    {
        public Move ChooseMove(IBattleParticipant attacker, IBattleParticipant defender)
        {
            Move special = attacker.GetSpecialAttack();

            bool isSuperEffective = (special.Type, defender.Type) switch
                {
                    (PokemonType.Fire, PokemonType.Grass) => true,

                    (PokemonType.Water, PokemonType.Fire) => true,

                    (PokemonType.Grass, PokemonType.Water) => true,

                    _ => false
                };

            if (isSuperEffective || attacker.GetAttackMultiplier() > 1)
            {
                return special;
            }

            return new Move("Placaje", PokemonType.Normal, 35);
        }
    }
}
