namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Crab configuration parameters
    /// </summary>
    public static class CrabConfigurationParameter
    {
        #region Constants

        /// <summary>
        /// The internal content request timeout
        /// </summary>
        public const int RequestTimeout = 120000;

        /// <summary>
        /// The crab URL unsafe characters
        /// </summary>
        private static readonly string[] CrabUrlUnsafeCharacters = { "/", "&", "?", "\\", " " };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the crab URL unsafe characters.
        /// </summary>
        /// <returns>
        /// Returns crab URL unsafe characters.
        /// </returns>
        public static string[] GetCrabUrlUnsafeCharacters()
        {
            return CrabUrlUnsafeCharacters;
        }

        #endregion
    }
}
