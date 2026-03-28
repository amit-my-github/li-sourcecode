using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add Awareness on Personal Home Page View Model class.
    /// </summary>
    public class AddAwarenessOnPersonalHomepageViewModel
    {
        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the awareness name.
        /// </summary>
        /// <value>
        /// The awareness name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the awareness.
        /// </summary>
        /// <value>
        /// The type of the awareness.
        /// </value>
        public string AwarenessType { get; set; }
        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        public  List<string> AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets the custom filter information.
        /// </summary>
        /// <value>
        /// The custom filter information.
        /// </value>
        public List<string> CustomFilterInfo { get; set; }
    }
}