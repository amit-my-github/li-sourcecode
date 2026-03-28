using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Sso saml management class
    /// </summary>
    public class SsoSamlManagement : BusinessBase, ISsoSamlManagement
    {
        #region Member variables

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SsoSamlManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        public SsoSamlManagement(string subSiteCode, ICompanySsoSamlDataRepository companySsoSamlDataRepository)
        {
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves company sso saml details.
        /// </summary>
        /// <param name="companySsoSamlDetails">The company sso saml details</param>
        /// <returns>
        /// Returns status as success if data successfully inserted in db otherwise invalid.
        /// </returns>
        public string Save(SaveSsoSamlRequest companySsoSamlDetails)
        {
            var status = ResponseStatus.Invalid;
            if (companySsoSamlDetails != null)
            {
                if (companySsoSamlDetails.Ids != null && companySsoSamlDetails.Ids.Count > 0)
                {
                    _companySsoSamlDataRepository.Delete(companySsoSamlDetails.Ids);
                }
                var ssoSamlDetails = Mapper.Map<ICollection<CompanySsoSamlData>, ICollection<CompanySSOSAMLData>>(companySsoSamlDetails.SsoSamlDetails);
                if (ssoSamlDetails != null && ssoSamlDetails.Count > 0)
                {
                    foreach (var companySsoSaml in ssoSamlDetails)
                    {
                        companySsoSaml.SSOID = companySsoSamlDetails.SsoId;
                        companySsoSaml.CompID = companySsoSamlDetails.CompanyId;
                        if (companySsoSaml.ID > 0 && _companySsoSamlDataRepository.IsSsoSamlExists(companySsoSaml.ID))
                        {
                            _companySsoSamlDataRepository.Update(companySsoSaml);
                        }
                        else
                        {
                            _companySsoSamlDataRepository.Add(companySsoSaml);
                        }
                    }
                    status = ResponseStatus.Success;
                }
            }
            return status;
        }

        /// <summary>
        /// Determines whether saml parameter is valid or not.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns>
        /// Returns whether the saml parameter is valid or not.
        /// </returns>
        public bool IsValidSamlParameter(string tableName, string propertyName)
        {
            var isValid = false;
            if (string.Equals(tableName, "AppUser", StringComparison.OrdinalIgnoreCase))
            {
                var objAppuser = new AppUser();
                if (objAppuser.GetType().GetProperty(propertyName) != null)
                {
                    isValid = true;
                }
            }
            if (string.Equals(tableName, "Company", StringComparison.OrdinalIgnoreCase))
            {
                var objCompany = new Data.Entity.Company();
                if (objCompany.GetType().GetProperty(propertyName) != null)
                {
                    isValid = true;
                }
            }
            return isValid;
        }

        #endregion
    }
}
