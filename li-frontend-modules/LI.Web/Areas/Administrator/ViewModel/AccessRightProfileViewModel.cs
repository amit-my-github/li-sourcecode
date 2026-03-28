using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access right profile view model
    /// </summary>
    public class AccessRightProfileViewModel
    {
        /// <summary>
        /// Gets or sets the profile identifier.
        /// </summary>
        /// <value>
        /// The profile identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the profile.
        /// </summary>
        /// <value>
        /// The name of the profile.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminAccessRightProfileName))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the profiles.
        /// </summary>
        /// <value>
        /// The profiles.
        /// </value>
        public ICollection<SelectListItem> Profiles { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether message status true or not.
        /// </summary>
        /// <value>
        /// true instance indicate whether any message is showing to user or not.
        /// </value>
        public bool MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the access right profile detail view model.
        /// </summary>
        /// <value>
        /// The access right profile detail view model.
        /// </value>
        public ICollection<AccessRightProfileDetailViewModel> AccessRightProfileDetailViewModel { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }


        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

    }
}