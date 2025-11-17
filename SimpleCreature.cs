using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameFramework;




using System.Linq;

namespace GameFramework
{
    public class SimpleCreature : Creature
    {
        public SimpleCreature(string name, Position pos, int hp, IDamageStrategy damageStrategy)
            : base(name, pos, hp, damageStrategy)
        {
        }

        protected override void TakeAction(World world)
        {
            // Find første anden creature på samme position og slå den
            var others = world.CreaturesAt(Position).Where(c => c != this).ToList();
            if (others.Any())
            {
                Hit(others.First());
            }
            else
            {
                // No-op or optionally move / loot / idle
                MyLogger.Instance.LogInfo($"{Name} found no target at {Position}.");
            }
        }
    }
}
