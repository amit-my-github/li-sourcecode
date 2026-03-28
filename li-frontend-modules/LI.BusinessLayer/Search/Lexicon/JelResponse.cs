using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Jel response class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JelResponse"/> class.
        /// </summary>
        public JelResponse()
        {
            AccessCodes = new List<string>();
            Sources = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<string> AccessCodes { get; private set; }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        #endregion

    }
}