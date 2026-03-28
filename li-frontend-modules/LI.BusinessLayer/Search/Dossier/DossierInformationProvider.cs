using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Dossier information provider class
    /// </summary>
    public class DossierInformationProvider : BusinessBase, IDossierInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The document criteria provider
        /// </summary>
        private readonly IDocumentCriteriaProvider _documentCriteriaProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public DossierMetadata DossierData { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        public SubDossierMetadata SubDossierData { get; set; }

        /// <summary>
        /// Gets or sets the sub dossiers.
        /// </summary>
        /// <value>
        /// The sub dossiers.
        /// </value>
        public ICollection<SubDossierMetadata> SubDossiers { get; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierInformationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="documentCriteriaProvider">The document criteria provider.</param>
        public DossierInformationProvider(string subSiteCode, IDossierRepository dossierRepository, IDossierNoteRepository dossierNoteRepository, IDocumentCriteriaProvider documentCriteriaProvider)
        {
            _dossierRepository = dossierRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _documentCriteriaProvider = documentCriteriaProvider;
            SubDossiers = new List<SubDossierMetadata>();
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
            _documentCriteriaProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentCriteriaProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        public void GetDossierInformation(int userId, long dossierId, long subDossierId)
        {
            DossierData = GetDossierDetails(userId, dossierId);
            SubDossierData = GetSubDossierData(subDossierId);
            SubDossiers.Clear();
            SubDossiers.AddRange(GetSubDossiers(dossierId));
        }

        /// <summary>
        /// Gets the total pending notes.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="dossierId"></param>
        /// <param name="subDossierId"></param>
        /// <returns>Returns total pending notes.</returns>
        public int GetTotalPendingNotes(int userId, long dossierId, long? subDossierId)
        {
            if (dossierId > 0 && userId > 0)
            {
                _documentCriteriaProvider.DossierId = dossierId;
                _documentCriteriaProvider.SubDossierId = subDossierId;
                var documentCriteria = _documentCriteriaProvider.GetDocumentCriteria();
                return _dossierNoteRepository.GetPendingDocumentCount(dossierId, userId, documentCriteria.MinimumSortingPriority, documentCriteria.MaximumSortingPriority);
            }
            return 0;
        }

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the type of dossier.</returns>
        public string GetDossierType(long dossierId)
        {
            return _dossierRepository.GetDossierType(dossierId);
        }

        /// <summary>
        /// Gets the dossier details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns dossier meta data.</returns>
        private DossierMetadata GetDossierDetails(int userId, long dossierId)
        {
            if (userId > 0 && dossierId > 0)
            {
                _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierDetail = _dossierRepository.GetDossierDetails(dossierId, userId);
                if (dossierDetail.HasData())
                {
                    var dataRow = dossierDetail.Tables[0].Rows[0];
                    if (dossierDetail.Tables[0].Rows.Count > 1)
                    {
                        dataRow = (dossierDetail.Tables[0].AsEnumerable().FirstOrDefault(dr => string.Equals(dr.Field<string>("AccessFrom"), AccessFromTypes.Owner, StringComparison.OrdinalIgnoreCase)) ?? dossierDetail.Tables[0].AsEnumerable().FirstOrDefault(dr => string.Equals(dr.Field<string>("AccessFrom"), AccessFromTypes.Sharing, StringComparison.OrdinalIgnoreCase))) ?? dossierDetail.Tables[0].Rows[0];
                    }
                    if (dataRow != null)
                    {
                        var dossierMetaData = new DossierMetadata
                        {
                            Id = dossierId,
                            Name = dataRow.Field<string>("Name"),
                            Note = dataRow.Field<string>("Remarks"),
                            Access = dataRow.Field<string>("Access"),
                            IsPublicDossier = string.Equals(dataRow.Field<string>("AccessFrom"), AccessFromTypes.Public, StringComparison.OrdinalIgnoreCase) && dataRow.Field<bool>("IsPublic"),
                            LastChangedDate = dataRow["LastChangedDate"] != DBNull.Value ? CultureHelper.GetShortDate(UiCultureCode, dataRow.Field<DateTime>("LastChangedDate")) : null,
                            DateCreated = dataRow["DateCreated"] != DBNull.Value ? CultureHelper.GetShortDate(UiCultureCode, dataRow.Field<DateTime>("DateCreated")) : null,
                            SharingInfo = dataRow.Field<string>("SharingInfo"),
                            ShareType = ShareType(dataRow.Field<string>("TypeName"), dataRow.Field<int>("ItemID"), UiCultureCode),
                            ParentNewsletterId = !dataRow.IsNull("ParentNewsletterId") && dataRow["ParentNewsletterId"] != DBNull.Value ? dataRow.Field<long?>("ParentNewsletterId") : null,
                            DossierType = dataRow.Field<string>("DossierType")
                        };
                        if (dossierMetaData.DossierType != null)
                        {
                            dossierMetaData.IsDossierCapacityFull = _dossierRepository.GetSubDossierDocumentCount(dossierId) == ConfigurationParameter.MaxDossierDocuments;
                        }
                        return dossierMetaData;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Shares the type.
        /// </summary>
        /// <param name="typeName">Name of the type.</param>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns type of dossier shared.
        /// </returns>
        private static string ShareType(string typeName, int itemId, string uiCultureCode)
        {
            if (string.Equals(typeName, TypeName.Public, StringComparison.OrdinalIgnoreCase))
            {
                return TextResourceManager.GetResource(TextResourceKeys.SharingTypePublic, uiCultureCode);
            }
            return GetSharingTypeName(itemId, uiCultureCode);
        }

        /// <summary>
        /// Gets the name of the sharing type.
        /// </summary>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns sharing type according to item identifier.
        /// </returns>
        private static string GetSharingTypeName(int itemId, string uiCultureCode)
        {
            var sharingType = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
            switch (itemId)
            {
                case SharingTypes.Private:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
                    break;
                case SharingTypes.Company:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.Company, uiCultureCode);
                    break;
                case SharingTypes.Group:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.Group, uiCultureCode);
                    break;
                case SharingTypes.Public:
                    sharingType = TextResourceManager.GetResource(TextResourceKeys.SharingTypePublic, uiCultureCode);
                    break;
            }
            return sharingType;
        }

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>Returns sub dossier data.</returns>
        private SubDossierMetadata GetSubDossierData(long subDossierId)
        {
            if (subDossierId > 0)
            {
                var response = _dossierRepository.GetSubDossierDetail(subDossierId);
                if (response != null && response.Tables[0].Rows.Count > 0)
                {
                    var dataRow = response.Tables[0].Rows[0];
                    return new SubDossierMetadata { Id = dataRow.Field<long>("Id"), SubDossierDocumentId = subDossierId, SubDossierTitle = dataRow.Field<string>("Name") };
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the sub dossiers.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns all the sub dossier with respect to the given dossier id.</returns>
        private ICollection<SubDossierMetadata> GetSubDossiers(long dossierId)
        {
            var subDossiers = new List<SubDossierMetadata>();
            if (dossierId > 0)
            {
                _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var response = _dossierRepository.GetSubDossiers(dossierId);
                if (response != null && response.Tables[0] != null && response.Tables[0].Rows.Count > 0)
                {
                    var dr = response.Tables[0].Select();
                    subDossiers.AddRange(dr.Select(item => new SubDossierMetadata
                    {
                        Id = item.Field<long>("HeaderId"),
                        SubDossierDocumentId = item.Field<long>("ID"),
                        SubDossierTitle = item.Field<string>("Name"),
                        SubDossierLevel = item.Field<int?>("Level")
                    }));
                }
            }
            return subDossiers;
        }

        #endregion
    }
}
