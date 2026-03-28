using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Open access book view model class
    /// </summary>
    public class AddOpenAccessBookViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenAccessBookViewModel"/> class.
        /// </summary>
        public AddOpenAccessBookViewModel()
        {
            AccessTypeList = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [Mandatory]
        [MaximumLength(OpenAccessBook.Isbn)]
        [RegularExpression(NumericRegex.IsbnNumber, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.OpenAccessBookIsbnValidationMessage))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Isbn))]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the type of the access.
        /// </summary>
        /// <value>
        /// The type of the access.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AccessType))]
        public string AccessType { get; set; }

        /// <summary>
        /// Gets the access type list.
        /// </summary>
        /// <value>
        /// The access type list.
        /// </value>
        public ICollection<SelectListItem> AccessTypeList { get; private set; }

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