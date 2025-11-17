using System.Xml.Linq;
using GameFramework;

// GameFramework/GameConfig.cs
namespace GameFramework
{
    /// <summary>
    /// Defines difficulty levels for the game.
    /// </summary>
    public enum Difficulty { Beginner, Normal, Expert }

    /// <summary>
    /// Represents the configuration settings for the game framework.
    ///
    /// This class supports loading configuration values from an XML file.
    /// It is used to configure:
    /// - The world size (<see cref="MaxX"/>, <see cref="MaxY"/>)
    /// - Game difficulty (<see cref="DifficultyLevel"/>)
    ///
    /// The configuration file must contain at least the elements:
    /// <code>
    /// <Config>
    ///     <MaxX>20</MaxX>
    ///     <MaxY>20</MaxY>
    ///     <Difficulty>Normal</Difficulty>
    /// </Config>
    /// </code>
    ///
    /// These values are read using <see cref="LoadFromXml"/>.
    /// </summary>
    public class GameConfig
    {
        /// <summary>
        /// Maximum X-coordinate (world width). Default is 20.
        /// </summary>
        public int MaxX { get; set; } = 20;

        /// <summary>
        /// Maximum Y-coordinate (world height). Default is 20.
        /// </summary>
        public int MaxY { get; set; } = 20;

        /// <summary>
        /// The difficulty level of the game. Default is <see cref="Difficulty.Normal"/>.
        /// </summary>
        public Difficulty DifficultyLevel { get; set; } = Difficulty.Normal;

        /// <summary>
        /// Loads a <see cref="GameConfig"/> instance from an XML file.
        ///
        /// Expected structure:
        /// <code>
        /// <Config>
        ///     <MaxX>...</MaxX>
        ///     <MaxY>...</MaxY>
        ///     <Difficulty>Beginner|Normal|Expert</Difficulty>
        /// </Config>
        /// </code>
        ///
        /// Missing or invalid values fallback to defaults.
        /// </summary>
        /// <param name="path">The path to the XML configuration file.</param>
        /// <returns>A fully constructed <see cref="GameConfig"/> based on XML input.</returns>
        /// <exception cref="Exception">If the XML file is invalid or root element is missing.</exception>
        public static GameConfig LoadFromXml(string path)
        {
            var cfg = new GameConfig();
            var doc = XDocument.Load(path);
            var root = doc.Root ?? throw new Exception("Invalid config file");

            var maxX = root.Element("MaxX")?.Value;
            var maxY = root.Element("MaxY")?.Value;
            var diff = root.Element("Difficulty")?.Value;

            if (int.TryParse(maxX, out var x)) cfg.MaxX = x;
            if (int.TryParse(maxY, out var y)) cfg.MaxY = y;
            if (Enum.TryParse<Difficulty>(diff, true, out var d)) cfg.DifficultyLevel = d;

            return cfg;
        }
    }
}
