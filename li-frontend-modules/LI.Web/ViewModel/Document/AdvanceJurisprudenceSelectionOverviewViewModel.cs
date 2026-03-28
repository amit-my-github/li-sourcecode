using LI.Web.Model.Document;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Advance jurisprudence selection overview view model class
    /// </summary>
    public class AdvanceJurisprudenceSelectionOverviewViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AdvanceJurisprudenceSelectionOverviewViewModel"/> class.
        /// </summary>
        public AdvanceJurisprudenceSelectionOverviewViewModel()
        {
            LegalGrounds = new List<AdvanceJurisprudenceSelection>();
            Facts = new List<AdvanceJurisprudenceSelection>();
            Other = new List<AdvanceJurisprudenceSelection>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the legal grounds.
        /// </summary>
        /// <value>
        /// The legal grounds.
        /// </value>
        public ICollection<AdvanceJurisprudenceSelection> LegalGrounds { get; private set; }

        /// <summary>
        /// Gets or sets the facts.
        /// </summary>
        /// <value>
        /// The facts.
        /// </value>
        public ICollection<AdvanceJurisprudenceSelection> Facts { get; private set; }

        /// <summary>
        /// Gets or sets the other.
        /// </summary>
        /// <value>
        /// The other.
        /// </value>
        public ICollection<AdvanceJurisprudenceSelection> Other { get; private set; }

        #endregion
    }
}