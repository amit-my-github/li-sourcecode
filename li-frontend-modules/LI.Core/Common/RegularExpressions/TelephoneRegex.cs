namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Telephone regex class.
    /// </summary>
    public static class TelephoneRegex
    {
        /// <summary>
        /// The telephone
        /// Allow format((+94) 30 3232323, +94303232323, 94303232323)
        /// </summary>
        public const string Telephone = @"^(\(?\+?[0-9]*\)?)?[0-9\- \(\)]*$";
    }
}
