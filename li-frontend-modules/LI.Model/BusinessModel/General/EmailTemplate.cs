using System.Collections.Generic;

namespace LI.Model.BusinessModel.General
{
    /// <summary>
    /// Email template class
    /// </summary>
    public class EmailTemplate
    {
        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string,string> GlobalPlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the template placeholders.
        /// </summary>
        /// <value>
        /// The template placeholders.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Dictionary<string, Dictionary<string, string>> TemplatePlaceholders { get; set; }
    }
}
