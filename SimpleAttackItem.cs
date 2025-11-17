using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameFramework;

namespace GameFramework
{
    public class SimpleAttackItem : WorldObject, IAttackItem
    {
        public string Name { get; }
        public int Damage { get; }
        public int Range { get; }

        public SimpleAttackItem(string name, int damage, int range, Position pos)
            : base(pos, removable: true)
        {
            Name = name;
            Damage = damage;
            Range = range;
        }
    }
}
