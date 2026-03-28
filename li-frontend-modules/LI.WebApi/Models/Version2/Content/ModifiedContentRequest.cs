using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace LI.WebApi.Models.Version2.Content
{

    /// <summary>
    /// Modified content request class
    /// </summary>
    /// <seealso cref="IValidatableObject" />
    public class ModifiedContentRequest :  ContentRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        [SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> Fq { get; set; }
        
        #endregion
        
    }
}