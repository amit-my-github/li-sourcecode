using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Custom filter change owner viewmodel
    /// </summary>
    public class CustomFilterChangeOwnerViewModel
    {
        /// <summary>
        /// Gets or sets the custom filter owner details.
        /// </summary>
        /// <value>
        /// The custom filter owner details.
        /// </value>
        public ICollection<CustomFilterOwnerDetail> CustomFilterOwnerDetails { get; set; } 
    }
}