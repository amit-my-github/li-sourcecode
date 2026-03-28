using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Alert option viewmodel class
    /// </summary>
    public class AlertOptionViewModel
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOptionViewModel"/> class.
        /// </summary>
        public AlertOptionViewModel()
        {
            AlertIds = new List<int>();
        }

        #endregion

        #region Properties
       
        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public ICollection<int> AlertIds { get; private set; }

        #endregion
    }
}