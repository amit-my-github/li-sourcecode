using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Books Provider Request Class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class BookshopOrderRequest
    {

        #region Properties

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderRequest" /> class.
        /// </summary>
        public BookshopOrderRequest()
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
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; } = string.Empty;

        #endregion

    }
}