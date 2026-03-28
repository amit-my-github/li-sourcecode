using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.PersonalHomepage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    ///  News provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class NewsProvider : BusinessBase, INewsProvider
    {
        #region Member variables

        /// <summary>
        /// The news repository
        /// </summary>
        private readonly INewsRepository _newsRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The application use repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsRepository">The news repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companyRepository">The company repository.</param>
        public NewsProvider(string subSiteCode, INewsRepository newsRepository, IAppUserRepository appUserRepository, ISubSiteInformation subSiteInformation, ICompanyRepository companyRepository)
        {
            _newsRepository = newsRepository;
            _appUserRepository = appUserRepository;
            _subSiteInformation = subSiteInformation;
            _companyRepository = companyRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of news
        /// </returns>
        public ICollection<HomepageNews> GetHomepageNews(int userId)
        {
            if (userId > 0)
            {
                return GetNews(userId, false);
            }
            return new List<HomepageNews>();
        }

        /// <summary>
        /// Gets the homepage company news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company news.
        /// </returns>
        public ICollection<HomepageNews> GetHomepageCompanyNews(int userId)
        {
            if (userId > 0)
            {
                return GetNews(userId, true);
            }
            return new List<HomepageNews>();
        }

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isGetNewsForCompanyWidget">If it is true;loads the company internal news else it will show the regular news.</param>
        /// <returns>
        /// Returns homepage news.
        /// </returns>
        private ICollection<HomepageNews> GetNews(int userId, bool isGetNewsForCompanyWidget)
        {
            ICollection<HomepageNews> homepageNews = new List<HomepageNews>();
            if (userId > 0)
            {
                var userCompanyData = GetUserCompanyData(userId);
                var siteInformation = GetSiteInformation();
                int? companyType = GetCompanyType(userCompanyData.CompanyType);
                _newsRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                DataSet news;
                if (isGetNewsForCompanyWidget)
                {
                    news = _newsRepository.GetCompanyNewsHomepage(userId, userCompanyData, siteInformation, ConfigurationParameter.MaxNewsShownOnHomepage, companyType);
                }
                else
                {
                    var isSeparateCompanyInternalNewsEnable = _companyRepository.IsShowSeparateWidgetForCompanyInternalNews(userId);
                    news = _newsRepository.GetHomepageNews(userId, userCompanyData, siteInformation, ConfigurationParameter.MaxNewsShownOnHomepage, companyType, isSeparateCompanyInternalNewsEnable);
                }
                if (news != null)
                {
                    homepageNews = ParseNews(news);
                }
            }
            return homepageNews;
        }

        /// <summary>
        /// Parses the news.
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <returns>Returns the news records after parsing.</returns>
        private static ICollection<HomepageNews> ParseNews(DataSet dataSet)
        {
            if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
            {
                return (from DataRow dataRow in dataSet.Tables[0].Rows select ParseNewsData(dataRow)).ToList();
            }
            return new List<HomepageNews>();
        }

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <returns>Returns the type of company.</returns>
        private static int? GetCompanyType(string company)
        {
            int? companyType;
            if (string.Equals(company, CompanyType.University))
            {
                companyType = CompanyTypeForNews.AllUniversities;
            }
            else if (string.Equals(company, CompanyType.Government))
            {
                companyType = CompanyTypeForNews.AllGovernmentCompanies;
            }
            else
            {
                companyType = null;
            }
            return companyType;
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <returns>It returns site information</returns>
        private SiteInformationDTO GetSiteInformation()
        {
            return _subSiteInformation.GetSiteByCode(SubSiteCode);
        }

        /// <summary>
        /// Gets the user company data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        private AppUserDTO GetUserCompanyData(int userId)
        {
            return _appUserRepository.GetUserCompanyDetailByUserId(userId);
        }

        /// <summary>
        /// Parses the news data.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns news data 
        /// </returns>
        private static HomepageNews ParseNewsData(DataRow row)
        {
            var homepageNews = new HomepageNews
            {
                Timestamp = Convert.ToDateTime(row["DateAdded"], CultureInfo.InvariantCulture),
                NewsTitle = row["Header"].ToString().Trim(),
                NewsId = Convert.ToInt32(row["Id"], CultureInfo.InvariantCulture),
                NewsDescription = row["News"].ToString().Trim(),
                Category = row["Category"].ToString().Trim()
            };
            return homepageNews;
        }

        #endregion
    }
}