using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Comprehensive search request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class ComprehensiveSearchRequest
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [BindAlias("q")]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the title search text.
        /// </summary>
        /// <value>
        /// The title search text.
        /// </value>
        [BindAlias("q.title")]
        public string TitleSearchText { get; set; }
        
        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        [BindAlias("q.author")]
        public string AuthorSearchText { get; set; }

        /// <summary>
        /// Gets or sets the date filter option.
        /// </summary>
        /// <value>
        /// The date filter option.
        /// </value>
        [BindAlias("q.dtf")]
        public string DateFilterOption { get; set; }

        /// <summary>
        /// Gets or sets the date filter start value.
        /// </summary>
        /// <value>
        /// The date filter start value.
        /// </value>
        [BindAlias("q.sdate")]
        public string DateFilterStartValue { get; set; }

        /// <summary>
        /// Gets or sets the date filter end value.
        /// </summary>
        /// <value>
        /// The date filter end value.
        /// </value>
        [BindAlias("q.edate")]
        public string DateFilterEndValue { get; set; }
        
        /// <summary>
        /// Gets or sets the custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter identifier.
        /// </value>
        public int? CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        [BindAlias("q.bool")]
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is redirect to personal filter.
        /// </summary>
        /// <value>
        /// True, if this instance is redirect to personal filter; otherwise, False.
        /// </value>
        public bool IsRedirectToPersonalFilter { get; set; }

    }
}