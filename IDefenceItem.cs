using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameFramework;

namespace GameFramework
{
    public interface IDefenceItem
    {
        string Name { get; }
        int ReduceDamage(int incomingDamage);
    }
}
