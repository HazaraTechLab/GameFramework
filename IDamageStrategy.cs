using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameFramework; 


namespace GameFramework
{
    // GameFramework/IDamageStrategy.cs
    
        public interface IDamageStrategy
        {
            int CalculateDamage(ICreature attacker, ICreature target);
        }
    

}
