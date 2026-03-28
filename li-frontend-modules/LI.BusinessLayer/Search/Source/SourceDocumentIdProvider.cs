using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{

    /// <summary>
    /// Source document identifier provider class
    /// </summary>
    public class SourceDocumentIdProvider : BusinessBase, ISourceDocumentIdProvider
    {
        #region Member variables
        
        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the SourceDocumentIdProvider class.
        /// </summary>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        public SourceDocumentIdProvider(ISourceInformationProvider sourceInformationProvider)
        {
            _sourceInformationProvider = sourceInformationProvider;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the source document identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns List of source
        /// </returns>
        public ICollection<SourceItem> GetSourceDocumentId(SourceDocumentIdRequest request)
        {
            if (request != null)
            {   
                _sourceInformationProvider.UserId = request.UserId;
                _sourceInformationProvider.CompanyId = request.CompanyId;
                _sourceInformationProvider.PublicationTitleIds.Clear();
                _sourceInformationProvider.PublicationTitleIds.Add(request.SourceId);
                return _sourceInformationProvider.GetSourceInformation();
            }
            return new List<SourceItem>();
        }

        #endregion

    }
}
