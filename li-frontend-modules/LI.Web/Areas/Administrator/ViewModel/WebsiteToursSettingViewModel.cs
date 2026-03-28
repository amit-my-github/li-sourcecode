using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Website Tours Setting ViewModel
    /// </summary>
    public class WebsiteToursSettingViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteToursSettingViewModel"/> class.
        /// </summary>
        public WebsiteToursSettingViewModel()
        {
            GetWebsiteTourCategories = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Code))]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Description))]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is new feature.
        /// </summary>
        /// <value>
        /// True if this instance is new feature; otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminWebsiteTourIsNewFeature))]
        public bool IsNewFeature { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic trigger.
        /// </summary>
        /// <value>
        /// True if automatic trigger; otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name =  nameof(TextResources.AdminWebsiteTourAutoTrigger))]
        public bool AutoTrigger { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        /// True if this instance is enabled; otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminWebsiteTourIsEnabled))]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.StartDate))]
        public DateTime StartDate { get; set; }
        
        /// <summary>
        /// Gets or sets the category identifier.
        /// </summary>
        /// <value>
        /// The category identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Category))]
        public string Category { get; set; }
         
        /// <summary>
        /// Gets or sets the get all categories.
        /// </summary>
        /// <value>
        /// The get all categories.
        /// </value>
        public ICollection<SelectListItem> GetWebsiteTourCategories { get; private set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.WebsiteTourSorting))]
        [RegularExpression(NumericRegex.Digit, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.WebsiteTourSortingMessage))]
        public int SortingPriority { get; set; }

        #endregion
    }
}