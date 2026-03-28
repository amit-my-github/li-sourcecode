using LI.Model.BusinessModel.Language;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Email template view model class.
    /// </summary>
    public class EmailTemplateViewModel
    {
        #region Constructor and Finalizer 

        /// <summary>
        /// Initializes a new instance of the <see cref="TextContentViewModel" /> class.
        /// </summary>
        public EmailTemplateViewModel()
        {
            Languages = new List<LanguageDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Description))]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Subject))]
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Content))]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public ICollection<LanguageDetail> Languages { get; }

        /// <summary>
        /// Gets or sets the language identifier.
        /// </summary>
        /// <value>
        /// The language identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Language))]
        public string CultureCode { get; set; }

        #endregion

    }
}