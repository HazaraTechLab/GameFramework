using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameFramework;

namespace GameFramework
{
    public class SimpleDefenceItem : WorldObject, IDefenceItem
    {
        public string Name { get; }
        private readonly int _reduceBy;

        public SimpleDefenceItem(string name, int reduceBy, Position pos)
            : base(pos, removable: true)
        {
            Name = name;
            _reduceBy = reduceBy;
        }

        public int ReduceDamage(int incomingDamage)
        {
            var reduced = incomingDamage - _reduceBy;
            return reduced < 0 ? 0 : reduced;
        }
    }
}
