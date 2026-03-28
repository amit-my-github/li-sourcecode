using System;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Advance filter view model class
    /// </summary>
    [Serializable]
    public class AdvanceFilterViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AdvanceFilterViewModel"/> class.
        /// </summary>
        public AdvanceFilterViewModel()
        {
            Filters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        #endregion
    }
}