using System.Collections.Generic;

namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Term result class
    /// </summary>
    public class TermResult
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TermResult"/> class.
        /// </summary>
        public TermResult()
        {
            Terms = new List<Term>();
        }

        #endregion

        #region Properties


        /// <summary>
        /// Gets the terms.
        /// </summary>
        /// <value>
        /// The terms.
        /// </value>
        public ICollection<Term> Terms { get; private set; }

        #endregion

    }
}
