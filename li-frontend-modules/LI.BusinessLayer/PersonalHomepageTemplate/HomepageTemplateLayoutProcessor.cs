using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// HomepageTemplate LayoutProcessor class
    /// </summary>
    public class HomepageTemplateLayoutProcessor : BusinessBase, IHomepageTemplateLayoutProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template awareness repository
        /// </summary>
        private readonly IHomepageTemplateWidgetPositionRepository _homepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The homepage widget position repository
        /// </summary>
        private readonly IHomepageWidgetPositionRepository _homepageWidgetPositionRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The user homepageTemplate repository
        /// </summary>
        private readonly IHomepageTemplateRepository _homepageTemplateRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateLayoutProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateWidgetPositionRepository">The homepage template widget position repository.</param>
        /// <param name="homepageWidgetPositionRepository">The homepage widget position repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="homepageTemplateRepository">The homepage template repository.</param>
        public HomepageTemplateLayoutProcessor(string subSiteCode, IHomepageTemplateWidgetPositionRepository homepageTemplateWidgetPositionRepository, IHomepageWidgetPositionRepository homepageWidgetPositionRepository, IUserPreferencesRepository userPreferencesRepository, IHomepageTemplateRepository homepageTemplateRepository)
        {
            _homepageTemplateWidgetPositionRepository = homepageTemplateWidgetPositionRepository;
            _homepageWidgetPositionRepository = homepageWidgetPositionRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _homepageTemplateRepository = homepageTemplateRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Applies the changes for layout.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        public void ApplyChangesForLayout(ICollection<int> userIdList, int homepageTemplateId, int sharingType, int companyId)
        {
            foreach (var user in userIdList)
            {
                _homepageWidgetPositionRepository.DeleteAllWidgetPositionByUserId(user);
                var isThreeColumn = _homepageTemplateRepository.IsThreeColumnLayoutOnPhpByTemplateId(homepageTemplateId);
                _userPreferencesRepository.UpdateIsShowThreeColumnsOnPhp(user, isThreeColumn);
                var templates = _homepageTemplateWidgetPositionRepository.GetHomepageWidgetsPositionByTemplateId(homepageTemplateId);
                if (templates.HasItem())
                {
                    var homepageWidgetsPositions = new List<HomepageWidgetPosition>();
                    foreach (var template in templates)
                    {
                        var widgetTemplate = new HomepageWidgetPosition
                        {
                            Id = template.Id,
                            Widget = template.Widget,
                            RowNumber = template.RowNumber,
                            ColumnNumber = template.ColumnNumber
                        };
                        homepageWidgetsPositions.Add(widgetTemplate);
                    }
                    _homepageWidgetPositionRepository.SaveWidgetsPosition(user, homepageWidgetsPositions);
                }
            }
        }

        #endregion

    }
}
