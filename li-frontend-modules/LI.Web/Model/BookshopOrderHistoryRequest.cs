using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Bookshop Order History Request
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class BookshopOrderHistoryRequest
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderRequest" /> class.
        /// </summary>
        public BookshopOrderHistoryRequest()
        {
            SelectedFilters = new List<string>();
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
        /// Gets or sets the selected filters.
        /// </summary>
        /// <value>
        /// The selected filters.
        /// </value>
        [BindAlias("fq")]
        public ICollection<string> SelectedFilters { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }
        
    }
}