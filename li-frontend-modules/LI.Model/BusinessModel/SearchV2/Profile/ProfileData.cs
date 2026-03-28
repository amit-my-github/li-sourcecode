using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2.Profile
{
    /// <summary>
    /// Profile data class
    /// </summary>
    public class ProfileData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ProfileData class.
        /// </summary>
        public ProfileData()
        {
            References = new List<ThesaurusTerm>();
            AutoFilters = new List<AutoFilterInformation>();
            PowerFilters = new List<string>();
            OtherTerms = new List<Term>();
            ThesaurusTerms = new List<ThesaurusTerm>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the references.
        /// </summary>
        /// <value>
        /// The references.
        /// </value>
        public ICollection<ThesaurusTerm> References { get; private set; }

        /// <summary>
        /// Gets the automatic filters.
        /// </summary>
        /// <value>
        /// The automatic filters.
        /// </value>
        public ICollection<AutoFilterInformation> AutoFilters { get; private set; }

        /// <summary>
        /// Gets the power filters.
        /// </summary>
        /// <value>
        /// The power filters.
        /// </value>
        public ICollection<string> PowerFilters { get; private set; }

        /// <summary>
        /// Gets the other terms.
        /// </summary>
        /// <value>
        /// The other terms.
        /// </value>
        public ICollection<Term> OtherTerms { get; private set; }

        /// <summary>
        /// Gets the thesaurus terms.
        /// </summary>
        /// <value>
        /// The thesaurus terms.
        /// </value>
        public ICollection<ThesaurusTerm> ThesaurusTerms { get; private set; }

        #endregion
    }
}
