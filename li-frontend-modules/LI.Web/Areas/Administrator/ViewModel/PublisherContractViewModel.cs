using LI.Core.Database.Tables;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Publisher contract view model class
    /// </summary>
    public class PublisherContractViewModel
    {

        /// <summary>
        /// Gets or sets the publishers contracts.
        /// </summary>
        /// <value>
        /// The publishers contracts.
        /// </value>
        public ICollection<LI.Model.BusinessModel.Publisher.PublisherContract> PublishersContracts { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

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

        /// <summary>
        /// Gets or sets the sub site informations.
        /// </summary>
        /// <value>
        /// The sub site informations.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteInformation { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [InputValidation]
        [MaximumLength(PublisherContract.Remarks)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Comments))]
        public string Remark { get; set; }
        
    }
}