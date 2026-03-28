using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Concept class
    /// </summary>
    public class Concept
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Concept"/> class.
        /// </summary>
        public Concept()
        {
            Positions = new List<Position>();
            NarrowTerms = new List<Concept>();
            Synonyms = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the term.
        /// </summary>
        /// <value>
        /// The term.
        /// </value>
        public string Term { get; set; }

        /// <summary>
        /// Gets or sets the occur.
        /// </summary>
        /// <value>
        /// The occur.
        /// </value>
        public string Occur { get; set; }

        /// <summary>
        /// Gets or sets the narrow terms.
        /// </summary>
        /// <value>
        /// The narrow terms.
        /// </value>
        public ICollection<Concept> NarrowTerms { get; private set; }

        /// <summary>
        /// Gets or sets the positions.
        /// </summary>
        /// <value>
        /// The positions.
        /// </value>
        public ICollection<Position> Positions { get; private set; }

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
