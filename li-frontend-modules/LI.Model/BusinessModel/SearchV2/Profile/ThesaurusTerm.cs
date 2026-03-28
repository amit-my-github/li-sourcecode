using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2.Profile
{
    /// <summary>
    /// Thesaurus term class
    /// </summary>
    public class ThesaurusTerm
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ThesaurusTerm class.
        /// </summary>
        public ThesaurusTerm()
        {
            NarrowTerms = new List<ThesaurusTerm>();
            Synonyms = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the term.
        /// </summary>
        /// <value>
        /// The term.
        /// </value>
        public string Term { get; set; }

        /// <summary>
        /// Gets the narrow terms.
        /// </summary>
        /// <value>
        /// The narrow terms.
        /// </value>
        public ICollection<ThesaurusTerm> NarrowTerms { get; private set; }

        /// <summary>
        /// Gets the synonyms.
        /// </summary>
        /// <value>
        /// The synonyms.
        /// </value>
        public ICollection<string> Synonyms { get; private set; }

        #endregion
    }
}
