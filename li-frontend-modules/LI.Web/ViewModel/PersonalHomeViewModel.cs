using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Personal home view model class
    /// </summary>
    public class PersonalHomeViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PersonalHomeViewModel"/> class.
        /// </summary>
        public PersonalHomeViewModel()
        {
            HomepageWidgetsPosition = new List<HomepageWidgetPosition>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the user preferred.
        /// </summary>
        /// <value>
        /// The content of the user preferred.
        /// </value>
        public UserPreferenceResponse UserPreferredContent { get; set; }

        /// <summary>
        /// Gets or sets the homepage widgets position.
        /// </summary>
        /// <value>
        /// The homepage widgets position.
        /// </value>
        public ICollection<HomepageWidgetPosition> HomepageWidgetsPosition { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch main page tour.
        /// </summary>
        /// <value>
        /// <c>true</c> if automatic launch main page tour; otherwise, <c>false</c>.
        /// </value>
        public bool AutoLaunchMainPageTour { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch personal homepage tour.
        /// </summary>
        /// <value>
        /// True if automatic launch personal homepage tour otherwise false.
        /// </value>
        public bool AutoLaunchPersonalHomepageTour { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch search tour.
        /// </summary>
        /// <value>
        /// <c>true</c> if automatic launch search tour; otherwise, <c>false</c>.
        /// </value>
        public bool AutoLaunchSearchTour { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch information panel tour.
        /// </summary>
        /// <value>
        /// <c>true</c> if automatic launch information panel tour; otherwise, <c>false</c>.
        /// </value>
        public bool AutoLaunchInfoPanelTour { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch academic bookshop basic tour.
        /// </summary>
        /// <value>
        /// <c>true</c> if automatic launch academic bookshop basic tour; otherwise, <c>false</c>.
        /// </value>
        public bool AutoLaunchAcademicBookshopBasicTour { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch justi bot tour.
        /// </summary>
        /// <value>
        /// True, if automatic launch justi bot tour; otherwise, false.
        /// </value>
        public bool AutoLaunchJustiBotTour { get; set; }

        #endregion
    }
}