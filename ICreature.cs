using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using GameFramework;


    // GameFramework/ICreature.cs
   
    namespace GameFramework
    {
        public interface ICreature
        {
            Guid Id { get; }
            string Name { get; }
            Position Position { get; }
            int HitPoints { get; }
            IReadOnlyCollection<IAttackItem> AttackItems { get; }
            IReadOnlyCollection<IDefenceItem> DefenceItems { get; }

            void Move(Position newPosition);
            void Hit(ICreature target);
            void ReceiveHit(int damage, ICreature? from);
        }
    }


