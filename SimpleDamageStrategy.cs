using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameFramework;


/// <summary>
/// Simple damage calculation strategy:
/// Base damage (1) plus the sum of all attack item damages.
/// Defence is applied later via IDefenceItem objects on the target.
/// </summary>


namespace GameFramework
{
    
        public class SimpleDamageStrategy : IDamageStrategy
        {
            public int CalculateDamage(ICreature attacker, ICreature target)
            {
                // simple: sum attack items' damage
                int total = 1; // base damage
                foreach (var it in attacker.AttackItems)
                {
                    total += it.Damage;
                }
                return total;
            }
        }
    

}
