using LI.Core.Security;
using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert data class
    /// </summary>
    public class AlertData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AlertData"/> class.
        /// </summary>
        public AlertData()
        {
            Filters = new List<string>();
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the total email sent.
        /// </summary>
        /// <value>
        /// The total email sent.
        /// </value>
        public int TotalEmailSent { get; set; }

        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        public ICollection<string> Filters { get; set; }

        /// <summary>
        /// Gets or sets the shared.
        /// </summary>
        /// <value>
        /// The shared.
        /// </value>
        public int Shared { get; set; }
        
        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the last send date.
        /// </summary>
        /// <value>
        /// The last send date.
        /// </value>
        public DateTime? LastSendDate { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash => DataValidator.GetHash(Id.ToString(System.Globalization.CultureInfo.InvariantCulture));

        /// <summary>
        /// Gets or sets a value indicating whether is shared library alert.
        /// </summary>
        /// <value>
        /// True, if is shared library alert; otherwise, false.
        /// </value>
        public bool IsSharedLibraryAlert { get; set; }

    }
}
