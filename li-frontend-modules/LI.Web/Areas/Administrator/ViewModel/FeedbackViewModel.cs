using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Feedback view model.
    /// </summary>
    public class FeedbackViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackViewModel"/> class.
        /// </summary>
        public FeedbackViewModel()
        {
            Companies = new List<SelectListItem>();
            FeedbackType = new List<SelectListItem>();
            FeedbackSort = new List<SelectListItem>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Customer))]
        public ICollection<SelectListItem> Companies { get; }

        /// <summary>
        /// Gets or sets the type of the feedback.
        /// </summary>
        /// <value>
        /// The type of the feedback.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.FeedbackType))]
        public ICollection<SelectListItem> FeedbackType { get; }

        /// <summary>
        /// Gets or sets the feedback sort.
        /// </summary>
        /// <value>
        /// The feedback sort.
        /// </value>
        public ICollection<SelectListItem> FeedbackSort { get; }

       #endregion
    }
}