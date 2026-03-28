namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Text analysis regex class
    /// </summary>
    public static class TextAnalysisRegex
    {
        /// <summary>
        /// The multiple spaces
        /// </summary>
        public const string MultipleSpaces = @"\s+";

        /// <summary>
        /// All special characters
        /// </summary>
        public const string AllSpecialCharacters = @"^[^\p{L}0-9]+$";

        /// <summary>
        /// The special character at boundary
        /// </summary>
        public const string SpecialCharacterAtBoundary = @"(^[^\p{L}0-9]{1}|[^\p{L}0-9]{1}$)";

        /// <summary>
        /// Regex to match string has any digit or special symbol as character.
        /// </summary>
        public const string DigitOrSpecialCharacters = @"[^\p{L}\s]+";

        /// <summary>
        /// Regex to match that string has roman numbers.
        /// </summary>
        public const string RomanNumbers = @"\b(?=[MDCLXVI])M*(C[MD]|D?C{0,3})(X[CL]|L?X{0,3})(I[XV]|V?I{0,3})\b";

        /// <summary>
        /// The numbers and letters only
        /// </summary>
        public const string NumbersAndLettersOnly = @"^[a-zA-Z0-9]*$";

        /// <summary>
        /// The special characters for excel
        /// </summary>
        public const string SpecialCharactersForExcel = @"[\[/\?\]\*]";

    }
}
