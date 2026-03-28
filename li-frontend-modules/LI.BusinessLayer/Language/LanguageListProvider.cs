using AutoMapper;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Language;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using System.Collections.Generic;

namespace LI.BusinessLayer.Language
{
    /// <summary>
    /// Language List Provider Class
    /// </summary>
    public class LanguageListProvider : BusinessBase, ILanguageListProvider
    {
        #region Member variables

        /// <summary>
        /// The language repository
        /// </summary>
        private readonly ILanguageRepository _languageRepository;

        /// <summary>
        /// The company language access repository
        /// </summary>
        private readonly ICompanyLanguageAccessRepository _companyLanguageAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageListProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="languageRepository">The language repository.</param>
        /// <param name="companyLanguageAccessRepository">The company language access repository.</param>
        public LanguageListProvider(string subSiteCode, ILanguageRepository languageRepository, ICompanyLanguageAccessRepository companyLanguageAccessRepository)
        {
            _languageRepository = languageRepository;
            _companyLanguageAccessRepository = companyLanguageAccessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <returns>
        /// response of the language
        /// </returns>
        public ICollection<LanguageDetail> GetLanguages()
        {
            var languages = new List<LanguageDetail>();
            var languageData = _languageRepository.GetLanguage();
            if (languageData.HasItem())
            {
                languageData.Each(x => x.Name = $"{x.Name} / {x.CultureCode}");
                languages.AddRange(Mapper.Map<ICollection<Data.Entity.Language>, ICollection<LanguageDetail>>(languageData));
            }
            return languages;
        }

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// Returns language list.
        /// </returns>
        public ICollection<LanguageDetail> GetLanguageList()
        {
            var languages = new List<LanguageDetail>();
            var languageData = _languageRepository.GetLanguage();
            if (languageData.HasItem())
            {
                languages.AddRange(Mapper.Map<ICollection<Data.Entity.Language>, ICollection<LanguageDetail>>(languageData));
            }
            return languages;
        }

        /// <summary>
        /// Gets all languages.
        /// </summary>
        /// <returns>
        /// Returns the language list
        /// </returns>
        public ICollection<CompanyLanguageAccess> GetAllLanguages()
        {
            var languages = new List<CompanyLanguageAccess>();
            var languageData = _languageRepository.GetLanguage();
            if (languageData.HasItem())
            {
                languageData.Each(x => x.Name = $"{x.Name} / {x.CultureCode}");
                languages.AddRange(Mapper.Map<ICollection<Data.Entity.Language>, ICollection<CompanyLanguageAccess>>(languageData));
            }
            return languages;
        }

        /// <summary>
        /// Gets the languages by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the languages
        /// </returns>
        public ICollection<LanguageDetail> GetLanguagesByCompany(int companyId)
        {
            var languages = new List<LanguageDetail>();
            var languageData = _companyLanguageAccessRepository.GetCompanyLanguageAccesses(companyId);
            if (languageData.HasItem())
            {
                languageData.Each(x => x.Name = $"{x.Name} / {x.CultureCode}");
                languages.AddRange(Mapper.Map<ICollection<CompanyLanguageAccessDTO>, ICollection<LanguageDetail>>(languageData));
            }
            return languages;
        }

        #endregion
    }
}
