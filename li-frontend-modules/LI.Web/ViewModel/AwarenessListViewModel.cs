using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
	/// <summary>
	/// Awareness ListView model class
	/// </summary>
	public class AwarenessListViewModel
    {
        /// <summary>
        /// Gets or sets the awareness request.
        /// </summary>
        /// <value>
        /// The awareness request.
        /// </value>
        public AwarenessListRequest AwarenessRequest { get; set; }
        
        /// <summary>
        /// Gets or sets the awareness list.
        /// </summary>
        /// <value>
        /// The awareness list.
        /// </value>
        public AwarenessListResponse AwarenessList { get; set; }

        /// <summary>
        /// Gets or sets the subscribe unsubscribe alert view model.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe alert view model.
        /// </value>
        public SubscribeUnsubscribeAlertViewModel SubscribeUnsubscribeAlertViewModel { get; set; }
        
        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public List<AwarenessNavigationItem> NavigationFilters { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch alert page tour.
        /// </summary>
        /// <value>
        /// True if automatic launch alert page tour otherwise false.
        /// </value>
        public bool AutoLaunchAlertPageTour { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is triggered manually.
        /// </summary>
        /// <value>
        /// True, if this instance is triggered manually; otherwise false.
        /// </value>
        public bool IsTriggeredManually { get; set; }

        /// <summary>
        /// Gets or sets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public string NpsUsageType { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether NPS data is stored or not.
		/// </summary>
		/// <value>
		/// True, if NPS data is stored; otherwise false.
		/// </value>
		public bool IsNpsStored { get; set; }

	}
}