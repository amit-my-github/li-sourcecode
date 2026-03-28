using AutoMapper;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Fallback setting list provider class
    /// </summary>
    public class FallbackSettingProvider : BusinessBase, IFallbackSettingProvider
    {
        #region Member variables

        /// <summary>
        /// The document fallback repository
        /// </summary>
        private readonly IDocumentFallbackRepository _documentFallbackRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackSettingProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentFallbackRepository">The document fallback repository.</param>
        public FallbackSettingProvider(string subSiteCode, IDocumentFallbackRepository documentFallbackRepository)
        {
            _documentFallbackRepository = documentFallbackRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document fallback list.
        /// </summary>
        /// <returns>
        /// Returns document fallback collection
        /// </returns>
        public ICollection<FallbackSetting> GetDocumentFallbacks()
        {
            var fallbackDetail = _documentFallbackRepository.GetDocumentFallbackSettings();
            var response = Mapper.Map<ICollection<DocumentFallbackDTO>, ICollection<FallbackSetting>>(fallbackDetail);
            return response;
        }

        #endregion
    }
}
