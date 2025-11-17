using System;

namespace GameFramework
{
    /// <summary>
    /// Represents an attack-capable item that a creature can use to deal damage
    /// to other creatures in the world.
    ///
    /// Attack items define:
    /// - The name of the weapon (e.g., "Sword", "Bow", "Fireball")
    /// - The amount of damage the weapon adds when used
    /// - The effective attack range of the weapon
    ///
    /// This interface is used by the <see cref="Creature"/> class to calculate
    /// total damage during an attack, often combined with an <see cref="IDamageStrategy"/>.
    /// 
    /// Attack items typically exist in the world as <see cref="WorldObject"/> implementations,
    /// and can be looted by creatures.
    /// </summary>
    public interface IAttackItem
    {
        /// <summary>
        /// Gets the name of the attack item.
        /// Used for logging, debugging, and identifying the weapon type.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the additional damage this attack item contributes
        /// when used during an attack.
        /// Damage is usually summed together with other attack items
        /// or processed through a damage strategy.
        /// </summary>
        int Damage { get; }

        /// <summary>
        /// Gets the maximum attack range of the weapon.
        /// A range of:
        /// - 1 means melee (adjacent or same tile)
        /// - >1 means ranged (e.g., bow, magic)
        /// 
        /// The range can optionally be used by the combat logic to determine
        /// whether a target is reachable.
        /// </summary>
        int Range { get; }
    }
}
