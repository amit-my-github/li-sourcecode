using System.Collections.Generic;

namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Publisher name class
    /// </summary>
    public static class PublisherName
    {
        /// <summary>
        /// The sdu
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        public const string Sdu = "SDU";

        /// <summary>
        /// The bju
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public const string Bju = "BJU";

        /// <summary>
        /// The diversen publisher
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Diversen")]
        public const string Diversen = "Diversen";

        /// <summary>
        /// Possible publisher name values used for Kluwer documents
        /// </summary>
        private static readonly ICollection<string> KluwerPublisherNames = new List<string>() { "Kluwer", "Wolters Kluwer" };

        /// <summary>
        /// The Praktizijnsbibliotheek
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Praktizijnsbibliotheek")]
        public const string Praktizijnsbibliotheek = "Praktizijnsbibliotheek";

        #region Methods

        /// <summary>
        /// Gets possible publisher name values used for Kluwer documents
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<string> GetKluwerPublisherNames()
        {
            return KluwerPublisherNames;
        }

       #endregion

    }
}