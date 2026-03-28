using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Add RSS Feed View Model class.
    /// </summary>
    public class AddRssFeedOnPersonalHomepageTemplateViewModel
    {
        /// <summary>
        /// Gets or sets the feed URL.
        /// </summary>
        /// <value>
        /// The feed URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [Mandatory]
        [MaximumLength(500)]
        [Display(ResourceType = typeof(TextResources), Name = "AddRssFeedLabelFeedUrl")]
        public string FeedUrl { get; set; }

        /// <summary>
        /// Gets or sets the maximum feed.
        /// </summary>
        /// <value>
        /// The maximum feed.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = "AddRssFeedLabelMaxFeed")]
        public int MaxFeed { get; set; }

        /// <summary>
        /// Gets or sets the RSS feed count.
        /// </summary>
        /// <value>
        /// The RSS feed count.
        /// </value>
        public List<int> RssFeedCount { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public ActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the feed count.
        /// </summary>
        /// <value>
        /// The feed count.
        /// </value>
        public int? FeedCount { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [MaximumLength(PersonalHomepageRssFeed.Name)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }
    }
}