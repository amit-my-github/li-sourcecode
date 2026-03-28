using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template user processor class
    /// </summary>
    public class HomepageTemplateUserProcessor : BusinessBase, IHomepageTemplateUserProcessor
    {
        #region Member variables

        /// <summary>
        /// Appuser repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// Share homepage template individual repository
        /// </summary>
        private readonly IShareHomepageTemplateIndividualRepository _shareHomepageTemplateIndividualRepository;

        /// <summary>
        /// Share homepage template department repository
        /// </summary>
        private readonly IShareHomepageTemplateDepartmentRepository _shareHomepageTemplateDepartmentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateUserProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="shareHomepageTemplateIndividualRepository">The share homepage template individual repository.</param>
        /// <param name="shareHomepageTemplateDepartmentRepository">The share homepage template department repository.</param>
        public HomepageTemplateUserProcessor(string subSiteCode, IAppUserRepository appUserRepository, IShareHomepageTemplateIndividualRepository shareHomepageTemplateIndividualRepository,IShareHomepageTemplateDepartmentRepository shareHomepageTemplateDepartmentRepository)
        {
            _appUserRepository = appUserRepository;
            _shareHomepageTemplateIndividualRepository = shareHomepageTemplateIndividualRepository;
            _shareHomepageTemplateDepartmentRepository = shareHomepageTemplateDepartmentRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user identifier list.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return userid list
        /// </returns>
        public ICollection<int> GetUserIdList(int priority, int homepageTemplateId, int companyId)
        {
            var userIdList = new List<int>();
            switch (priority)
            {
                case 1:
                    _shareHomepageTemplateIndividualRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    userIdList = _shareHomepageTemplateIndividualRepository.GetSharedHomepageTemplateIndividualUserList(homepageTemplateId) as List<int>;
                    break;
                case 2:
                    _shareHomepageTemplateDepartmentRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var departmentList = _shareHomepageTemplateDepartmentRepository.GetShareHomepageTemplateDepartmentList(homepageTemplateId);
                    if (departmentList.HasItem())
                    {
                        var isGeenDeptSelected = false;
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                        foreach (var departmentName in departmentList)
                        {
                            if (string.Equals(departmentName, DepartmentType.NoDepartmentv2.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                isGeenDeptSelected = true;
                            }
                        }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                        userIdList = _shareHomepageTemplateDepartmentRepository.GetDepartmentWiseUserIdList(departmentList, isGeenDeptSelected, companyId) as List<int>;
                    }
                    break;
                case 3:
                    _appUserRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    userIdList = _appUserRepository.GetCompanyWiseUserIdList(companyId) as List<int>;
                    break;
            }
            return userIdList;
        }

        #endregion
    }
}
