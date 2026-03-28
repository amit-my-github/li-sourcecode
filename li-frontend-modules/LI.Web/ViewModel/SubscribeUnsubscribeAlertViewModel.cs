using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Subscribe/Unsubscribe Alert View Model Class
    /// </summary>
    public class SubscribeUnsubscribeAlertViewModel
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the name of selected alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AlertName))]
        public string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the state of subcription.
        /// </summary>
        /// <value>
        /// The state of subcription.
        /// </value>
        public bool? IsSubscribe { get; set; }


        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }
    }
}