using System;
using GameFramework;

namespace GameFramework
{
    /// <summary>
    /// Represents a 2D coordinate or position in the game world.
    /// </summary>
    /// <remarks>
    /// This struct is immutable. It supports equality comparison and addition of positions.
    /// </remarks>
    public readonly struct Position
    {
        /// <summary>
        /// Gets the X coordinate.
        /// </summary>
        public int X { get; }

        /// <summary>
        /// Gets the Y coordinate.
        /// </summary>
        public int Y { get; }

        /// <summary>
        /// Initializes a new <see cref="Position"/> with the specified coordinates.
        /// </summary>
        /// <param name="x">The X coordinate.</param>
        /// <param name="y">The Y coordinate.</param>
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Adds two <see cref="Position"/> instances, component-wise.
        /// </summary>
        /// <param name="a">The first position.</param>
        /// <param name="b">The second position.</param>
        /// <returns>A new <see cref="Position"/> representing the sum.</returns>
        public static Position operator +(Position a, Position b) => new Position(a.X + b.X, a.Y + b.Y);

        /// <summary>
        /// Determines whether two <see cref="Position"/> instances are equal.
        /// </summary>
        /// <param name="a">The first position.</param>
        /// <param name="b">The second position.</param>
        /// <returns><c>true</c> if the positions have the same coordinates; otherwise, <c>false</c>.</returns>
        public static bool operator ==(Position a, Position b) => a.X == b.X && a.Y == b.Y;

        /// <summary>
        /// Determines whether two <see cref="Position"/> instances are not equal.
        /// </summary>
        /// <param name="a">The first position.</param>
        /// <param name="b">The second position.</param>
        /// <returns><c>true</c> if the positions have different coordinates; otherwise, <c>false</c>.</returns>
        public static bool operator !=(Position a, Position b) => !(a == b);

        /// <summary>
        /// Determines whether this <see cref="Position"/> is equal to another object.
        /// </summary>
        /// <param name="obj">The object to compare with.</param>
        /// <returns><c>true</c> if <paramref name="obj"/> is a <see cref="Position"/> with the same coordinates; otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj) => obj is Position p && this == p;

        /// <summary>
        /// Returns the hash code for this <see cref="Position"/>.
        /// </summary>
        /// <returns>An integer hash code combining X and Y coordinates.</returns>
        public override int GetHashCode() => HashCode.Combine(X, Y);

        /// <summary>
        /// Returns a string representation of the <see cref="Position"/>.
        /// </summary>
        /// <returns>A string in the format "(X,Y)".</returns>
        public override string ToString() => $"({X},{Y})";
    }
}
