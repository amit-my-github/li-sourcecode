using System.Collections.Generic;
using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Source navigation view model class
    /// </summary>
    public class SourceNavigationViewModel
    {

        /// <summary>
        /// Gets or sets the alphabets.
        /// </summary>
        /// <value>
        /// The alphabets.
        /// </value>
        public List<AlphabetViewModel> Alphabets { get; set; }
        
        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public List<SourceItem> Sources { get; set; }

    }
}