using System.Collections.Generic;
using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Alphabet view model class
    /// </summary>
    public class AlphabetViewModel
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public List<SourceItem> Sources { get; set; }   
    }
}