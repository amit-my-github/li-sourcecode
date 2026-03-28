using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.SubSite
{
    /// <summary>
    /// Sub site information class
    /// </summary>
    public class SubSiteInformation : ISubSiteInformation
    {

        #region Member variables

        /// <summary>
        /// The site information cache
        /// </summary>
        private readonly ISiteInformationCache _siteInformationCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubSiteInformation" /> class.
        /// </summary>
        /// <param name="siteInformationCache">The site information cache.</param>
        public SubSiteInformation(ISiteInformationCache siteInformationCache)
        {
            _siteInformationCache = siteInformationCache;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets all sub sites.
        /// </summary>
        /// <returns>
        /// Returns list sub site information
        /// </returns>
        public ICollection<Model.BusinessModel.SubSite.SubSiteInformation> GetAllSubSites()
        {
            var subSites = _siteInformationCache.GetAllSites();
            return Mapper.Map<ICollection<SiteInformationDTO>, ICollection<Model.BusinessModel.SubSite.SubSiteInformation>>(subSites);
        }
        
        /// <summary>
        /// Gets the default site.
        /// </summary>
        /// <returns>
        /// Returns Site information DTO
        /// </returns>
        public SiteInformationDTO GetDefaultSite()
        {
            return _siteInformationCache.GetDefaultSite();
        }

        /// <summary>
        /// Gets the site by code.
        /// </summary>
        /// <param name="subSiteCode">The subSiteCode.</param>
        /// <returns>
        /// Returns Site information DTO
        /// </returns>
        public SiteInformationDTO GetSiteByCode(string subSiteCode)
        {
            return _siteInformationCache.GetSiteByCode(subSiteCode);
        }

        /// <summary>
        /// Gets the site by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Site information DTO
        /// </returns>
        public SiteInformationDTO GetSiteById(int id)
        {
            return _siteInformationCache.GetSiteById(id);
        }


        /// <summary>
        /// Determines whether specified code is default site.
        /// </summary>
        /// <param name="subSiteCode">The code.</param>
        /// <returns>
        /// Returns true if it's a default site code otherwise, false.
        /// </returns>
        public bool IsDefaultSite(string subSiteCode)
        {
            return _siteInformationCache.IsDefaultSite(subSiteCode);
        }
        
        /// <summary>
        /// Gets the site name by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns site name
        /// </returns>
        public string GetSiteNameByCode(string code)
        {
            return _siteInformationCache.GetSiteNameByCode(code);
        }

        /// <summary>
        /// Gets the color of the theme.
        /// </summary>
        /// <param name="subSiteCode">The site code.</param>
        /// <returns>Returns Theme color</returns>
        public static string GetThemeColor(string subSiteCode)
        {
            string themeColor;
            switch (subSiteCode)
            {
                case SubSiteCode.PublicIntelligence:
                    themeColor = ThemeColor.PublicIntelligencePrimary;
                    break;
                case SubSiteCode.TaxIntelligence:
                    themeColor = ThemeColor.TaxIntelligencePrimary;
                    break;
                default:
                    themeColor = ThemeColor.LegalIntelligencePrimary;
                    break;
            }
            return themeColor;
        }

        #endregion

    }
}