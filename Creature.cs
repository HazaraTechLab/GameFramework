using System.Collections.ObjectModel;



/*PerformTurn er Template Method.

Den definerer rækkefølgen af trin:

BeforeTurn(world) – kan override af subklasse, standard gør ingenting.

TakeAction(world) – abstrakt, skal implementeres af subklasse.

AfterTurn(world) – kan override af subklasse, standard gør ingenting.

Dette er klassisk Template Method, fordi flowet er fastlagt i basisklassen, men detaljerne (hvad en creature gør) bestemmes af subklassen.
*/
namespace GameFramework
{
    /// <summary>
    /// Represents a creature that exists in the <see cref="World"/>.
    ///
    /// A creature:
    /// - Has a name and hitpoints
    /// - Holds attack and defence items
    /// - Can move around using <see cref="Position"/>
    /// - Can attack other creatures
    /// - Can receive damage and eventually die
    ///
    /// This class uses several design patterns required by the framework:
    ///
    /// **Template Method Pattern**
    /// The turn flow is defined in <see cref="PerformTurn"/>:
    ///   1. <see cref="BeforeTurn(World)"/>
    ///   2. <see cref="TakeAction(World)"/>  (abstract, must be implemented)
    ///   3. <see cref="AfterTurn(World)"/>
    ///
    /// **Strategy Pattern**
    /// Damage calculation is delegated to an <see cref="IDamageStrategy"/>
    /// which can be replaced at runtime.
    ///
    /// **Observer Pattern**
    /// The <see cref="OnHit"/> event notifies observers whenever this creature
    /// receives damage.
    ///
    /// A creature also inherits from <see cref="WorldObject"/>, meaning it has
    /// a position in the world and can eventually be removed when dead.
    /// </summary>
    public abstract class Creature : WorldObject, ICreature
    {
        /// <summary>
        /// A unique identifier for the creature.
        /// Useful for debugging or tracking creatures in the world.
        /// </summary>
        public Guid Id { get; } = Guid.NewGuid();

        /// <summary>
        /// The creature's display name.
        /// </summary>
        public string Name { get; protected set; }

        /// <summary>
        /// The creature's current hitpoints.
        /// When this reaches zero or below, the creature dies.
        /// </summary>
        public int HitPoints { get; protected set; }

        protected readonly List<IAttackItem> attackItems = new();
        protected readonly List<IDefenceItem> defenceItems = new();

        /// <summary>
        /// Read-only collection of all attack items currently held by this creature.
        /// These items contribute damage during attacks.
        /// </summary>
        public IReadOnlyCollection<IAttackItem> AttackItems =>
            new ReadOnlyCollection<IAttackItem>(attackItems);

        /// <summary>
        /// Read-only collection of all defence items currently held by this creature.
        /// These items reduce incoming damage.
        /// </summary>
        public IReadOnlyCollection<IDefenceItem> DefenceItems =>
            new ReadOnlyCollection<IDefenceItem>(defenceItems);

        /// <summary>
        /// Strategy object used to calculate outgoing damage.
        /// Can be replaced at runtime.
        /// </summary>
        public IDamageStrategy DamageStrategy { get; set; }

        /// <summary>
        /// Observer event triggered whenever the creature receives damage.
        /// Arguments: (this creature, damage applied, attacker).
        /// Allows external systems (UI, logs, AI) to react to damage events.
        /// </summary>
        public event Action<Creature, int, ICreature?>? OnHit;

        /// <summary>
        /// Creates a new creature with the given name, position, hitpoints and damage strategy.
        /// </summary>
        protected Creature(string name, Position pos, int hp, IDamageStrategy damageStrategy)
            : base(pos)
        {
            Name = name;
            HitPoints = hp;
            DamageStrategy = damageStrategy;
        }

        /// <summary>
        /// Template Method controlling the turn flow for this creature.
        /// Subclasses define their own behavior in <see cref="TakeAction"/>.
        /// </summary>
        public void PerformTurn(World world)
        {
            BeforeTurn(world);
            TakeAction(world);
            AfterTurn(world);
        }

        /// <summary>
        /// Executes logic before the main action of the turn.
        /// Default implementation does nothing, subclasses may override.
        /// </summary>
        protected virtual void BeforeTurn(World world) { }

        /// <summary>
        /// Performs the creature's main action during a turn.
        /// Must be implemented by all subclasses.
        /// </summary>
        protected abstract void TakeAction(World world);

        /// <summary>
        /// Executes logic after the main action of the turn.
        /// Default implementation does nothing, subclasses may override.
        /// </summary>
        protected virtual void AfterTurn(World world) { }

        /// <summary>
        /// Moves the creature to a new position in the world.
        /// </summary>
        public void Move(Position newPosition) => Position = newPosition;

        /// <summary>
        /// Performs an attack against another creature using the current damage strategy.
        /// </summary>
        /// <param name="target">The creature being attacked.</param>
        public virtual void Hit(ICreature target)
        {
            if (target is Creature c)
            {
                int dmg = DamageStrategy.CalculateDamage(this, c);
                c.ReceiveHit(dmg, this);
                MyLogger.Instance.LogInfo($"{Name} hits {c.Name} for {dmg} damage.");
            }
        }

        /// <summary>
        /// Called when this creature receives damage.
        /// Damage is reduced by all defence items before being applied.
        /// Triggers the <see cref="OnHit"/> observer event.
        /// </summary>
        /// <param name="damage">Incoming damage before reduction.</param>
        /// <param name="from">The creature that caused the damage.</param>
        public virtual void ReceiveHit(int damage, ICreature? from)
        {
            int reduced = damage;

            foreach (var def in defenceItems)
                reduced = def.ReduceDamage(reduced);

            HitPoints -= reduced;

            OnHit?.Invoke(this, reduced, from);
            MyLogger.Instance.LogInfo($"{Name} received {reduced} damage. HP now {HitPoints}.");

            if (HitPoints <= 0)
                Die();
        }

        /// <summary>
        /// Handles creature death.
        /// Marks the creature as removable. Logged via <see cref="MyLogger"/>.
        /// Subclasses can override this for custom death behavior.
        /// </summary>
        protected virtual void Die()
        {
            MyLogger.Instance.LogInfo($"{Name} died.");
            Removable = true;
        }

        /// <summary>
        /// Picks up a world object.
        /// Attack and defence items are added to the creature's inventory.
        /// Non-item objects are ignored.
        /// </summary>
        public void Loot(WorldObject obj)
        {
            if (obj is IAttackItem a)
                attackItems.Add(a);

            if (obj is IDefenceItem d)
                defenceItems.Add(d);
        }
    }
}
