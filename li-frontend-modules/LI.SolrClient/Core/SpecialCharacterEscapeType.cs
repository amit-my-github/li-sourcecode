namespace LI.SolrClient.Core
{
    /// <summary>
    /// Special character escaping type enum
    /// </summary>
    public enum SpecialCharacterEscapeType
    {
        /// <summary>
        /// All characters
        /// </summary>
        AllCharacters,

        /// <summary>
        /// All characters without minus
        /// </summary>
        AllCharactersWithoutMinus,

        /// <summary>
        /// The boolean query
        /// </summary>
        BooleanQuery,

        /// <summary>
        /// The boolean querys with space
        /// </summary>
        BooleanQueryWithSpace,

        /// <summary>
        /// All characters with space
        /// </summary>
        AllCharactersWithSpace
    }
}
