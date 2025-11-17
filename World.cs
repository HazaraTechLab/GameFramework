using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameFramework
{
    /// <summary>
    /// Represents the 2D world (playfield) in which all <see cref="Creature"/>
    /// and <see cref="WorldObject"/> instances exist.
    /// 
    /// The world keeps track of:
    /// - Its boundaries (MaxX, MaxY)
    /// - All active creatures placed in the world
    /// - All world-objects such as loot, obstacles, or interactive items
    ///
    /// The class is responsible for storing and querying objects,
    /// but does not implement any game logic itself.
    /// 
    /// This is part of the core framework and is used by game engines
    /// to place, update, and manage creatures and objects.
    /// </summary>
    public class World
    {
        /// <summary>
        /// The maximum X-coordinate (width) of the world.
        /// Coordinates range from 0 to MaxX (inclusive or exclusive depending on game rules).
        /// </summary>
        public int MaxX { get; private set; }

        /// <summary>
        /// The maximum Y-coordinate (height) of the world.
        /// Coordinates range from 0 to MaxY.
        /// </summary>
        public int MaxY { get; private set; }

        private readonly List<Creature> creatures = new();
        private readonly List<WorldObject> objects = new();

        /// <summary>
        /// Read-only list of all creatures currently inside the world.
        /// </summary>
        public IReadOnlyCollection<Creature> Creatures =>
            new ReadOnlyCollection<Creature>(creatures);

        /// <summary>
        /// Read-only list of all world-objects currently placed in the world.
        /// </summary>
        public IReadOnlyCollection<WorldObject> Objects =>
            new ReadOnlyCollection<WorldObject>(objects);

        /// <summary>
        /// Creates a new world with the given boundaries.
        /// </summary>
        /// <param name="maxX">Maximum X boundary of the world.</param>
        /// <param name="maxY">Maximum Y boundary of the world.</param>
        public World(int maxX, int maxY)
        {
            MaxX = maxX;
            MaxY = maxY;
        }

        /// <summary>
        /// Adds a creature to the world.
        /// The creature must already have a valid <see cref="Position"/>.
        /// </summary>
        /// <param name="c">Creature to add.</param>
        public void AddCreature(Creature c) => creatures.Add(c);

        /// <summary>
        /// Adds a world-object to the world.
        /// Used for loot, items, obstacles, or environmental objects.
        /// </summary>
        /// <param name="o">World-object to add.</param>
        public void AddObject(WorldObject o) => objects.Add(o);

        /// <summary>
        /// Removes all creatures and objects marked as <see cref="WorldObject.Removable"/>.
        /// This is typically used after a creature dies or an object is looted.
        /// </summary>
        public void RemoveRemovables()
        {
            objects.RemoveAll(o => o.Removable);
            creatures.RemoveAll(c => c.Removable);
        }

        /// <summary>
        /// Returns all objects located at the specified position.
        /// </summary>
        /// <param name="p">The position to search for objects.</param>
        public IEnumerable<WorldObject> ObjectsAt(Position p) =>
            objects.Where(o => o.Position == p);

        /// <summary>
        /// Returns all creatures located at the specified position.
        /// </summary>
        /// <param name="p">The position to search for creatures.</param>
        public IEnumerable<Creature> CreaturesAt(Position p) =>
            creatures.Where(c => c.Position == p);
    }
}
