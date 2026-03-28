using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using System.Data;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Document criteria provider class.
    /// </summary>
    public class DocumentCriteriaProvider : BusinessBase, IDocumentCriteriaProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCriteriaProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        public DocumentCriteriaProvider(string subSiteCode, IDossierDocRepository dossierDocRepository, IDossierRepository dossierRepository)
        {
            _dossierDocRepository = dossierDocRepository;
            _dossierRepository = dossierRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document criteria.
        /// </summary>
        /// <returns>Returns the document criteria (maximum sorting priority and minimum sorting priority).</returns>
        public DocumentCriteria GetDocumentCriteria()
        {
            var documentCriteria = new DocumentCriteria();
            if (!SubDossierId.HasValue || SubDossierId.Value == -1)
            {
                documentCriteria.MaximumSortingPriority = _dossierDocRepository.GetUnassignedDocumentsMaximumSortingPriority(DossierId);
            }
            else
            {
                _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var sortingPriority = _dossierDocRepository.GetNextSubDossiersSortingPriority(DossierId, SubDossierId.Value);
                if (sortingPriority.HasData())
                {
                    documentCriteria.MinimumSortingPriority = sortingPriority.Tables[0].Rows[0].Field<int?>("SortingPrio");
                    if (sortingPriority.Tables[0].Rows.Count > 1)
                    {
                        documentCriteria.MaximumSortingPriority = sortingPriority.Tables[0].Rows[1].Field<int?>("SortingPrio");
                    }
                }
            }
            return documentCriteria;
        }

        /// <summary>
        /// Gets the document criteria for sub dossier.
        /// </summary>
        /// <returns>
        /// Returns the document criteria (maximum sorting priority and minimum sorting priority)
        /// </returns>
        public DocumentCriteria GetDocumentCriteriaForSubDossier()
        {
            var documentCriteria = new DocumentCriteria();
            var subDossierInfo = _dossierRepository.GetSubDossierData(SubDossierId ?? 0);
            if (subDossierInfo != null)
            {
                documentCriteria.MinimumSortingPriority = subDossierInfo.SortingPrio;
                var max = _dossierDocRepository.GetSortingPriorityOfChildSubDossier(DossierId, subDossierInfo.Level ?? 0, subDossierInfo.SortingPrio ?? 0);
                if (max.HasValue)
                {
                    documentCriteria.MaximumSortingPriority = max.Value;
                }
            }
            return documentCriteria;
        }

        #endregion

    }
}
