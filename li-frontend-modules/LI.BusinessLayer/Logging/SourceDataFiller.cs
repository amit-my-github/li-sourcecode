using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.Data.Repository.Source;
using LI.Data.Entity;
using System;
using System.Linq;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Source data filler class
    /// </summary>
    public class SourceDataFiller : BusinessBase, ISourceDataFiller
    {
        #region Member variables

        /// <summary>
        /// The publication title cache
        /// </summary>
        private readonly IPublicationTitleCache _publicationTitleCache;

        /// <summary>
        /// The application setting provider
        /// </summary>
        private readonly IApplicationSettingProvider _applicationSettingProvider;

        /// <summary>
        /// The internal document source repository
        /// </summary>
        private readonly IInternalDocumentSourceRepository _internalDocumentSourceRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceDataFiller" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitleCache">The publication title cache.</param>
        /// <param name="applicationSettingProvider">The application setting provider.</param>
        /// <param name="internalDocumentSourceRepository">The internal document source repository.</param>
        public SourceDataFiller(string subSiteCode, IPublicationTitleCache publicationTitleCache, IApplicationSettingProvider applicationSettingProvider, IInternalDocumentSourceRepository internalDocumentSourceRepository)
        {
            _publicationTitleCache = publicationTitleCache;
            _applicationSettingProvider = applicationSettingProvider;
            _internalDocumentSourceRepository = internalDocumentSourceRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _applicationSettingProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _applicationSettingProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void FillData(ApplicationUsageLog logData)
        {
            if (logData != null && string.IsNullOrWhiteSpace(logData.Publisher))
            {
                var publisher = string.Empty;
                var titles = _publicationTitleCache.GetCache();
                if (titles != null)
                {
                    publisher = titles.Where(x => string.Equals(x.Displaycode, logData.DocumentSource, StringComparison.OrdinalIgnoreCase)).Select(x => x.PublisherName).FirstOrDefault();
                }
                if (!string.IsNullOrWhiteSpace(publisher))
                {
                    logData.Publisher = publisher;
                }
                else if (logData.CompanyId.HasValue)
                {
                    AddUnknownSource(logData.DocumentSource, logData.CompanyId.Value);
                    logData.Publisher = _applicationSettingProvider.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport);
                }
            }
        }

        /// <summary>
        /// Adds the unknown source.
        /// </summary>
        /// <param name="documentSource">The document source.</param>
        /// <param name="companyId">The company identifier.</param>
        private void AddUnknownSource(string documentSource, int companyId)
        {
            var internalDocumentSource = new InternalDocumentSource
            {
                DisplayCode = documentSource,
                CompID = companyId
            };
            _internalDocumentSourceRepository.Add(internalDocumentSource);
        }

        #endregion
    }
}
