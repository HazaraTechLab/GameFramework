using System;

namespace GameFramework
{
    /// <summary>
    /// Base class for all objects that exist inside the <see cref="World"/>.
    /// 
    /// A <see cref="WorldObject"/> has:
    /// - A unique identifier (<see cref="Id"/>)
    /// - A position in the 2D world (<see cref="Position"/>)
    /// - A flag indicating whether it should be removed from the world (<see cref="Removable"/>)
    ///
    /// Examples of world-objects include:
    /// - Lootable items (weapons, defence items)
    /// - Obstacles (walls, rocks)
    /// - Environmental elements (chests, potions, traps)
    ///
    /// This class does not implement any game logic; it simply defines the
    /// minimal shared data required for all objects placed in the world.
    /// </summary>
    public abstract class WorldObject
    {
        /// <summary>
        /// A globally unique identifier for the object.
        /// Useful for debugging, logging, or tracking objects in the world.
        /// </summary>
        public Guid Id { get; } = Guid.NewGuid();

        /// <summary>
        /// The object's position within the 2D world grid.
        /// Can be changed by subclasses, but not from outside the class hierarchy.
        /// </summary>
        public Position Position { get; protected set; }

        /// <summary>
        /// Indicates whether this object should be removed from the world.
        /// 
        /// For example:
        /// - Lootable objects become removable once looted.
        /// - Dead creatures set this flag to true.
        /// </summary>
        public bool Removable { get; protected set; }

        /// <summary>
        /// Creates a new world-object at the given position.
        /// </summary>
        /// <param name="pos">The object's initial position.</param>
        /// <param name="removable">Whether the object can be removed from the world.</param>
        protected WorldObject(Position pos, bool removable = false)
        {
            Position = pos;
            Removable = removable;
        }
    }
}
