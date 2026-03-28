using LI.Core.Extensions;

namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// Catalog search option
    /// </summary>
    public static class SearchByOption
    {
        #region Constants

        /// <summary>
        /// The generic (Default)
        /// </summary>
        public const string Generic = "GENERIC";

        /// <summary>
        /// The book code
        /// </summary>
        public const string BookCode = "BOOK_CODE";

        /// <summary>
        /// The borrower
        /// </summary>
        public const string Borrower = "BORROWER";

        /// <summary>
        /// The title
        /// </summary>
        public const string Title = "TITLE";

        #endregion

        #region Methods

        /// <summary>
        /// Returns true if requested search by option is valid.
        /// </summary>
        /// <param name="option">The option.</param>
        /// <returns>
        ///   <c>true</c> if the specified option is valid; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValid(string option) 
        {
            return new string[]{ Generic, BookCode, Borrower, Title }.ContainsWithoutCase(option);
        }

        #endregion
    }
}