using LI.Model.BusinessModel.Digibieb;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// Digibieb publisher books provider request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class DigibiebPublisherBooksProviderRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebPublisherBooksProviderRequest"/> class.
        /// </summary>
        public DigibiebPublisherBooksProviderRequest()
        {
            NavigationFilters = new List<DigibiebNavigationRequest>();
        }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [BindAlias("q")]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        [BindAlias("fq")]
        public ICollection<DigibiebNavigationRequest> NavigationFilters { get; private set; }
        
        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }
    }
}