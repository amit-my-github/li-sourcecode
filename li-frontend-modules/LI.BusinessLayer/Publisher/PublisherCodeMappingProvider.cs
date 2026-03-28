using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher code mapping provider class
    /// </summary>
    public class PublisherCodeMappingProvider : BusinessBase, IPublisherCodeMappingProvider
    {
        #region Member variables

        /// <summary>
        /// The publication title code repository
        /// </summary>
        private readonly IPublicationTitleCodeRepository _publicationTitleCodeRepository;

        /// <summary>
        /// The custom cache client
        /// </summary>
        private readonly ICustomCacheClient _customCacheClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Publisher code mapping provider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitleCodeRepository">The publication title code repository.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        public PublisherCodeMappingProvider(string subSiteCode, IPublicationTitleCodeRepository publicationTitleCodeRepository, ICustomCacheClient customCacheClient)
        {
            _publicationTitleCodeRepository = publicationTitleCodeRepository;
            _customCacheClient = customCacheClient;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets code mapping of all publishers.
        /// </summary>
        /// <returns>
        /// Returns all publication title codes mapping details
        /// </returns>
        public IDictionary<string, ICollection<PublicationTitleDTO>> GetAllPublisherCodeMapping()
        {
            var cachedPublisherCodes = _customCacheClient.GetItem<IDictionary<string, ICollection<PublicationTitleDTO>>>(CustomCacheKeys.PublisherCodeMappingCacheKey);
            if (!cachedPublisherCodes.HasItem())
            {
                cachedPublisherCodes = new Dictionary<string, ICollection<PublicationTitleDTO>>();
                var publicationCodes = _publicationTitleCodeRepository.GetPublisherCodeMapping();
                if (publicationCodes.HasItem())
                {
                    foreach (var itemCode in publicationCodes)
                    {
                        var publicationTitle = new PublicationTitleDTO
                        {
                            ID = itemCode.ID,
                            Name = itemCode.Name,
                            Displaycode = itemCode.Displaycode,
                            AccessCodeID = itemCode.AccessCodeID
                        };
                        if (cachedPublisherCodes.ContainsKey(itemCode.ExternalCode))
                        {
                            var hasExternalCode = cachedPublisherCodes[itemCode.ExternalCode].Any(x => x.ID == itemCode.ID);
                            if (!hasExternalCode)
                            {
                                cachedPublisherCodes[itemCode.ExternalCode].Add(publicationTitle);
                            }
                        }
                        else
                        {
                            cachedPublisherCodes.Add(itemCode.ExternalCode, new List<PublicationTitleDTO> { publicationTitle });
                        }
                    }
                    _customCacheClient.Put(CustomCacheKeys.PublisherCodeMappingCacheKey, cachedPublisherCodes);
                }
            }
            return cachedPublisherCodes;
        }

        /// <summary>
        /// Expires the publisher code mapping cache.
        /// </summary>
        public void ExpirePublisherCodeMappingCache()
        {
            _customCacheClient.SetExpired(CustomCacheKeys.PublisherCodeMappingCacheKey);
        }

        #endregion
    }
}
