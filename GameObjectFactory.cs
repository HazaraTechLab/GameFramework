using GameFramework;
using System;

namespace GameFramework
{
    /// <summary>
    /// A factory class for creating game objects like weapons and defensive items.
    /// </summary>
    public static class GameObjectFactory
    {
        /// <summary>
        /// Creates a <see cref="SimpleAttackItem"/> representing a sword.
        /// </summary>
        /// <param name="pos">The position where the sword should be placed in the game world.</param>
        /// <returns>A new <see cref="SimpleAttackItem"/> representing a sword with fixed damage and range.</returns>
        public static SimpleAttackItem CreateSword(Position pos)
            => new SimpleAttackItem("Sword", damage: 5, range: 1, pos);

        /// <summary>
        /// Creates a <see cref="SimpleAttackItem"/> representing a bow.
        /// </summary>
        /// <param name="pos">The position where the bow should be placed in the game world.</param>
        /// <returns>A new <see cref="SimpleAttackItem"/> representing a bow with fixed damage and range.</returns>
        public static SimpleAttackItem CreateBow(Position pos)
            => new SimpleAttackItem("Bow", damage: 3, range: 3, pos);

        /// <summary>
        /// Creates a <see cref="SimpleDefenceItem"/> representing a shield.
        /// </summary>
        /// <param name="pos">The position where the shield should be placed in the game world.</param>
        /// <returns>A new <see cref="SimpleDefenceItem"/> representing a shield with fixed damage reduction.</returns>
        public static SimpleDefenceItem CreateShield(Position pos)
            => new SimpleDefenceItem("Shield", reduceBy: 2, pos);
    }
}
