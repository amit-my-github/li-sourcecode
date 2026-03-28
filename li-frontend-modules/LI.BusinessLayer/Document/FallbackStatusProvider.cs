using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Document;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Fallback status provider class
    /// </summary>
    public class FallbackStatusProvider : BusinessBase, IFallbackStatusProvider
    {
        #region Member variables

        /// <summary>
        /// The fallback cache
        /// </summary>
        private readonly IFallbackCache _fallbackCache;

        /// <summary>
        /// The document fallback repository
        /// </summary>
        private readonly IDocumentFallbackRepository _documentFallbackRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackStatusProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fallbackCache">The fallback cache.</param>
        /// <param name="documentFallbackRepository">The document fallback repository.</param>
        public FallbackStatusProvider(string subSiteCode, IFallbackCache fallbackCache, IDocumentFallbackRepository documentFallbackRepository)
        {
            _fallbackCache = fallbackCache;
            _documentFallbackRepository = documentFallbackRepository;
            Sources = new List<string>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the is kluwer eip enabled for company.
        /// </summary>
        /// <value>
        /// The is kluwer eip enabled for company.
        /// </value>
        public bool? IsKluwerEipEnabledForCompany { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns> Returns true if fallback enable, otherwise false.</returns>
        public bool GetStatus()
        {
            var result = Find();
            var status = result.Count > 0;
            if (!status)
            {
                status = CheckSettings();
            }
            return status;
        }

        /// <summary>
        /// Determines whether is law browser source or not.
        /// </summary>
        /// <returns>
        /// Returns true if law browser fallback enable; otherwise false.
        /// </returns>
        public bool IsLawBrowserSource()
        {
            var result = Find();
            return result.Any(x => string.Equals(x.PresentationType, PresentationType.LawBrowser, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the active fallback sources.
        /// </summary>
        /// <returns>returns all sources set for law browser</returns>
        public ICollection<string> GetLawBrowserSources()
        {
            var fallbackData = _fallbackCache.GetData() ?? SetFallbackData();
            return fallbackData.Where(x => string.Equals(x.PresentationType, PresentationType.LawBrowser, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(x.Source)).Select(s => s.Source).ToList();
        }

        /// <summary>
        /// Determines whether is local presentation source or not.
        /// </summary>
        /// <returns>
        /// Returns true if local presentation fallback enable; otherwise false.
        /// </returns>
        public bool IsLocalPresentationSource()
        {
            var status = DocumentUtility.IsLocalContentUrl(DocumentUrl) || (IsKluwerPublisher() && IsKluwerEipEnabledForCompany.HasValue && !IsKluwerEipEnabledForCompany.Value);
            var result = Find();
            if (result.Count > 0)
            {
                status = result.Any(x => string.Equals(x.PresentationType, PresentationType.LocalContentPresentation, StringComparison.OrdinalIgnoreCase));
            }
            return status;
        }

        /// <summary>
        /// Determines whether source is eligible for jurisprudence viewer.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if source is eligible for jurisprudence viewer; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEligibleForJurisprudenceViewer()
        {
            var result = Find();
            return result.Any(x => string.Equals(x.PresentationType, PresentationType.JurisprudenceViewer, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Checks the settings.
        /// </summary>
        /// <returns>
        /// Returns status
        /// </returns>
        private bool CheckSettings()
        {
            //Make EIP off for those company not want to use kluwer EIP
            var status = IsKluwerPublisher() && IsKluwerEipEnabledForCompany.HasValue && !IsKluwerEipEnabledForCompany.Value;
            if (!status && !string.IsNullOrWhiteSpace(DocumentUrl) && DocumentUtility.IsProtectedContentUrl(DocumentUrl))
            {
                //Protected content always download from backend
                status = true;
            }
            if (!status && IsCentralGovernmentOldContent())
            {
                status = true;
            }
            return status;
        }

        /// <summary>
        /// Determines whether is central government old content.
        /// </summary>
        /// <returns>
        ///   true, if is central government old content, otherwise return false.
        /// </returns>
        private bool IsCentralGovernmentOldContent()
        {
            return Sources != null && Sources.Contains(SourceName.Rijksoverheid) && PublicationDate.HasValue && DateTime.Now.Year - PublicationDate.Value.Year >= 2;
        }

        /// <summary>
        /// Determines whether publisher is kluwer.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if publisher is kluwer; otherwise, <c>false</c>.
        /// </returns>
        private bool IsKluwerPublisher()
        {
            return DocumentUtility.IsKluwer(Publisher);
        }

        /// <summary>
        /// Sets the fallback data.
        /// </summary>
        /// <returns>
        /// Returns fallback data
        /// </returns>
        private ICollection<FallbackCacheItem> SetFallbackData()
        {
            var fallbackData = new List<FallbackCacheItem>();
            var data = _documentFallbackRepository.GetAll();
            if (data != null && data.Count > 0)
            {
                fallbackData.AddRange(data.Select(item => new FallbackCacheItem
                {
                    Source = !string.IsNullOrWhiteSpace(item.Source) ? item.Source : null,
                    Publisher = item.Publisher,
                    PresentationType = item.PresentationType,
                    CompanyId = item.CompanyId
                }).ToList());
            }
            _fallbackCache.PutData(fallbackData);
            return fallbackData;
        }

        /// <summary>
        /// Finds fallback for source.
        /// </summary>
        /// <returns>Returns fallback data</returns>
        private ICollection<FallbackCacheItem> Find()
        {
            var fallbackCacheItems = new List<FallbackCacheItem>();
            var fallbackData = _fallbackCache.GetData() ?? SetFallbackData();
            if (fallbackData != null && fallbackData.Count > 0 && !string.IsNullOrWhiteSpace(Publisher))
            {
                var publisherFallbackData = fallbackData.Where(x => string.Equals(x.Publisher, Publisher.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
                fallbackCacheItems = publisherFallbackData.Where(x => !string.IsNullOrWhiteSpace(x.Source) && Sources.Contains(x.Source) && x.CompanyId == null).ToList();
                if (fallbackCacheItems.Count > 0)
                {
                    return fallbackCacheItems;
                }

                fallbackCacheItems = publisherFallbackData.Where(x => string.IsNullOrWhiteSpace(x.Source) && x.CompanyId == null).ToList();
                if (fallbackCacheItems.Count > 0)
                {
                    return fallbackCacheItems;
                }

                fallbackCacheItems = publisherFallbackData.Where(x => !string.IsNullOrWhiteSpace(x.Source) && Sources.Contains(x.Source) && x.CompanyId == CompanyId).ToList();
                if (fallbackCacheItems.Count > 0)
                {
                    return fallbackCacheItems;
                }
                fallbackCacheItems = publisherFallbackData.Where(x => string.IsNullOrWhiteSpace(x.Source) && x.CompanyId == CompanyId).ToList();
            }
            return fallbackCacheItems;
        }

        #endregion
    }
}
