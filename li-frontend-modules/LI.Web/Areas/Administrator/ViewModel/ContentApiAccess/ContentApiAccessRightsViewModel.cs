using System.Collections.Generic;
using LI.Model.BusinessModel.Company;
using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel.ContentApiAccess
{
    /// <summary>
    /// Access right view model class
    /// </summary>
    public class ContentApiAccessRightsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContentApiAccessRightsViewModel"/> class.
        /// </summary>
        public ContentApiAccessRightsViewModel()
        {
            Publishers = new List<ContentApiPublisherAccess>();
            WhitelistIpAddress = new List<string>();   
        }

        #region Properties

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }
        
        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<ContentApiPublisherAccess> Publishers { get; private set; }
        
        /// <summary>
        /// Gets or sets the whitelist ip address.
        /// </summary>
        /// <value>
        /// The whitelist ip address.
        /// </value>
        public ICollection<string> WhitelistIpAddress { get; private set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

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