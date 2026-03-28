using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Fallback setting view model class
    /// </summary>
    public class FallbackSettingViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<PublisherViewModel> Publishers { get; set; }

        /// <summary>
        /// Gets or sets the type of the presentation.
        /// </summary>
        /// <value>
        /// The type of the presentation.
        /// </value>
        public string PresentationType { get; set; }

        /// <summary>
        /// Gets or sets the types of the presentation.
        /// </summary>
        /// <value>
        /// The types of the presentation.
        /// </value>
        public ICollection<SelectListItem> PresentationTypes { get; set; }

        /// <summary>
        /// Gets or sets the companies data.
        /// </summary>
        /// <value>
        /// The companies data.
        /// </value>
        public ICollection<CompanyData> CompaniesData { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion
    }
}