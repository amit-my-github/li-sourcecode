using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library Catalog Topic View Model class
    /// </summary>
    public class LibraryCatalogTopicViewModel
    {
        #region Properties       
        
        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(LibraryCatalog.Topic)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Topic))]
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}