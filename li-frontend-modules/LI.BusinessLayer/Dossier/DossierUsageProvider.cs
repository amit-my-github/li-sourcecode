using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Dossier usage provider class
    /// </summary>
    public class DossierUsageProvider: BusinessBase, IDossierUsageProvider
    {
        #region Member variables
        
        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document tag repository
        /// </summary>
        private readonly IDossierDocTagRepository _dossierDocTagRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierUsageProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocTagRepository">The dossier document tag repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        public DossierUsageProvider(string subSiteCode, IDossierRepository dossierRepository, IDossierDocTagRepository dossierDocTagRepository, IDossierDocRepository dossierDocRepository)
        {
            SubSiteCode = subSiteCode;
            _dossierRepository = dossierRepository;
            _dossierDocTagRepository = dossierDocTagRepository;
            _dossierDocRepository = dossierDocRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the related dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns related dossiers
        /// </returns>
        public ICollection<RelatedDossier> GetRelatedDossiers(int userId, string documentId)
        {
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossiers = _dossierRepository.GetRelatedDossiers(userId, documentId);
            List<RelatedDossier> relatedDossiers = null;
            if (dossiers.HasData())
            {
                relatedDossiers = (from DataRow dossier in dossiers.Tables[0].Rows select new RelatedDossier {Id = Convert.ToInt64(dossier["DossierId"], CultureInfo.InvariantCulture), Name = dossier["DossierName"].ToString(), DocumentAddedDate = dossier.Field<DateTime?>("DocumentAddedDate")}).ToList();
            }
            return relatedDossiers;
        }

        /// <summary>
        /// Gets the associated tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns tags
        /// </returns>
        public ICollection<string> GetAssociatedTags(long dossierId, string documentId)
        {
            _dossierDocTagRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var tags = _dossierDocTagRepository.GetAssociatedTags(dossierId, documentId);
            return tags.HasData() ? tags.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("TagName")).ToList() : new List<string>();
        }

        /// <summary>
        /// Gets the dossier document identifier by document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns dossier document identifier
        /// </returns>
        public long? GetDossierDocIdByDocumentId(long dossierId, string documentId)
        {
            return _dossierDocRepository.GetIdByDocumentId(dossierId, documentId);
        }

        #endregion
    }
}
