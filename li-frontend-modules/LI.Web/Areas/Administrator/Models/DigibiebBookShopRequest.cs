using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Models
{
    /// <summary>
    /// Digibieb book shop request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class DigibiebBookshopRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopRequest"/> class.
        /// </summary>
        public DigibiebBookshopRequest()
        {
            NavigationFilters = new List<string>();
        }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [BindAlias("q")]
        public string SearchText { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        [BindAlias("fq")]
        public ICollection<string> NavigationFilters { get; set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [BindAlias("isbn")]
        public string IsbnIssn { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; } 

        /// <summary>
        /// Gets or sets the viewid.
        /// </summary>
        /// <value>
        /// The viewid.
        /// </value>
        public string ViewId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; } 

        /// <summary>
        /// Gets or sets the execution mode.
        /// </summary>
        /// <value>
        /// The execution mode.
        /// </value>
        public string ExecutionMode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public int Days { get; set; }
    }
}