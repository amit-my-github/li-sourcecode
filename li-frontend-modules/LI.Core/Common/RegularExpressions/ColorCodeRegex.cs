namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Color code regex class 
    /// </summary>
    public static class ColorCodeRegex
    {
        /// <summary>
        /// The HTML input
        /// </summary>
        public const string ColorCode = @"^#(?:[0-9a-fA-F]{3}){1,2}$";
    }
}
