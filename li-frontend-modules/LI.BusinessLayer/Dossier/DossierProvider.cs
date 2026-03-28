using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Search.Navigation;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// DossierProvider class
    /// </summary>
    public class DossierProvider : BusinessBase, IDossierProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier option unit of work
        /// </summary>
        private readonly IDossierOptionUnitOfWork _dossierOptionUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierOptionUnitOfWork">The dossier option unit of work.</param>
        public DossierProvider(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierOptionUnitOfWork dossierOptionUnitOfWork)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierOptionUnitOfWork = dossierOptionUnitOfWork;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// return sharing information
        /// </returns>
        public SharingInformation GetSharingInformation(long dossierId, int userId)
        {
            SharingInformation sharingInformation = null;
            if (dossierId != 0 && _dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access))
            {
                var dossierData = _dossierOptionUnitOfWork.DossierRepository.GetSharingInformation(dossierId);
                if (dossierData != null)
                {
                    sharingInformation = new SharingInformation
                    {
                        SharingType = dossierData.Type,
                        UserId = dossierData.UserID
                    };
                }
            }
            return sharingInformation;
        }

        /// <summary>
        /// Gets the last dossier identifier by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return last dossier id
        /// </returns>
        public long GetLastDossierIdByUserId(int userId)
        {
            return _dossierOptionUnitOfWork.DossierRepository.GetLastDossierIdByUserId(userId);
        }

        /// <summary>
        /// Gets the dossier for update.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return the dossier information.
        /// </returns>
        public ChangeDossierResponse GetDossierForUpdate(int userId, long dossierId)
        {
            var changeDossierResponse = new ChangeDossierResponse();
            if (_dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access))
            {
                var dossierResponse = _dossierOptionUnitOfWork.DossierRepository.GetDossierInfo(dossierId);
                if (dossierResponse != null)
                {
                    changeDossierResponse = Mapper.Map<DossierDTO, ChangeDossierResponse>(dossierResponse);
                }
            }
            return changeDossierResponse;
        }

        /// <summary>
        /// Gets the dossiers for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Dossier response
        /// </returns>
        public DossierResponse GetDossiersForUser(DossierListRequest requestData)
        {
            var dossierResponse = new DossierResponse();
            if (requestData != null)
            {
                var sortByClause = GetSortByClause(requestData.SortBy);
                var typeClause = GetTypeClause(requestData.TypeId, requestData.ParentNewsletterId);
                var sharingTypeClause = GetSharingTypeClause(requestData.SharingType);
                var tagClause = GetTagClause(requestData.TagId);
                var ownerClause = GetOwnerClause(requestData.OwnerId);
                var dossierTypeClause = GetDossierTypeClause(requestData.DossierType);
                var searchClause = GetSearchClause(requestData.SearchText);
                _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossiers = _dossierOptionUnitOfWork.DossierRepository.GetDossiersForUser(requestData.UserId, requestData.CompanyId, requestData.PageNo, requestData.PageSize, typeClause, sharingTypeClause, sortByClause, searchClause, tagClause, ownerClause, dossierTypeClause, requestData.ParentNewsletterId);
                if (dossiers.HasData())
                {
                    ModifySharingTypeName(dossiers);
                    var navigationCount = 0;
                    if (dossiers.HasData(1))
                    {
                        dossierResponse.Count = GetTotalRecordCount(dossiers.Tables[1], typeClause, ref navigationCount);
                    }
                    var dossiersNavigation = new List<DossierNavigation>();
                    var isPublicDossierDisplay = AddTypeNavigation(requestData.ParentNewsletterId, dossiers, navigationCount, dossiersNavigation);
                    var dossierItems = new List<DossierItem>();
                    AddPublicDossierItem(requestData.PageNo, isPublicDossierDisplay, typeClause, dossierItems);
                    AddNewsletterArchiveItem(requestData, dossiers, dossierItems);
                    AddDossiers(dossiers, typeClause, isPublicDossierDisplay, dossierItems);
                    dossierResponse.DossierItems.AddRange(dossierItems);
                    if (dossierResponse.Count == 0 && dossierResponse.DossierItems.Count > 0)
                    {
                        dossierResponse.Count = dossierResponse.DossierItems.Count;
                    }
                    if (dossierResponse.Count > 1)
                    {
                        AddDossierOwnerNavigation(requestData.ParentNewsletterId, dossiers, navigationCount, dossiersNavigation);
                        AddDossierSharingTypeNavigation(requestData.ParentNewsletterId, dossiers, navigationCount, dossiersNavigation);
                        AddDossierTagNavigation(requestData.ParentNewsletterId, dossiers, navigationCount, dossiersNavigation);
                        AddDossierTypeNavigation(requestData.ParentNewsletterId, dossiers, dossiersNavigation);
                        AddNewsletterNavigation(requestData.ParentNewsletterId, dossiers, dossiersNavigation);
                    }
                    dossierResponse.DossierNavigation.AddRange(dossiersNavigation);
                }
            }
            return dossierResponse;
        }

        /// <summary>
        /// Gets the sort by clause.
        /// </summary>
        /// <param name="sortBy">The sort by.</param>
        /// <returns>
        /// Returns the sort by clause.
        /// </returns>
        private static string GetSortByClause(string sortBy)
        {
            return string.Equals(sortBy, DossierSortField.LastChangedDate, StringComparison.OrdinalIgnoreCase) ? $"ORDER BY {sortBy} DESC " : $"ORDER BY {DossierSortField.Name} ";
        }

        /// <summary>
        /// Gets the type clause.
        /// </summary>
        /// <param name="typeId">The type identifier.</param>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <returns>
        /// Returns the type clause.
        /// </returns>
        private static string GetTypeClause(int typeId, long? parentNewsletterId)
        {
            var typeClause = string.Empty;
            if (typeId != 0 && !parentNewsletterId.HasValue)
            {
                typeClause = $" AND SharingTypeId = {Convert.ToString(typeId, CultureInfo.InvariantCulture)}";
            }
            return typeClause;
        }

        /// <summary>
        /// Gets the sharing type clause.
        /// </summary>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <returns>
        /// Returns the sharing type clause.
        /// </returns>
        private static string GetSharingTypeClause(string sharingType)
        {
            var sharingClause = string.Empty;
            if (!string.IsNullOrWhiteSpace(sharingType))
            {
                sharingClause = $" AND sharingType = '{sharingType}'";
            }
            return sharingClause;
        }

        /// <summary>
        /// Gets the tag clause.
        /// </summary>
        /// <param name="tagId">The tag identifier.</param>
        /// <returns>
        /// Returns the tag clause.
        /// </returns>
        private static string GetTagClause(int tagId)
        {
            var tagClause = string.Empty;
            if (tagId > 0)
            {
                tagClause = $" AND DossierTag.ID = {Convert.ToString(tagId, CultureInfo.InvariantCulture)}";
            }
            return tagClause;
        }

        /// <summary>
        /// Gets the owner clause.
        /// </summary>
        /// <param name="ownerId">The owner identifier.</param>
        /// <returns>
        /// Returns the owner clause.
        /// </returns>
        private static string GetOwnerClause(int ownerId)
        {
            var ownerClause = string.Empty;
            if (ownerId > 0)
            {
                ownerClause = $" AND UserID = {Convert.ToString(ownerId, CultureInfo.InvariantCulture)}";
            }
            return ownerClause;
        }

        /// <summary>
        /// Gets the dossier type clause.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns dossier type clause.
        /// </returns>
        private static string GetDossierTypeClause(string dossierType)
        {
            var dossierTypeClause = string.Empty;
            if (!string.IsNullOrWhiteSpace(dossierType) && (string.Equals(dossierType, DossierType.Dossier, StringComparison.OrdinalIgnoreCase) || string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase) || string.Equals(dossierType, DossierType.Citation, StringComparison.OrdinalIgnoreCase)))
            {
                dossierTypeClause = $" AND DossierType = '{dossierType}'";
            }
            return dossierTypeClause;
        }

        /// <summary>
        /// Gets the search clause.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the search clause.
        /// </returns>
        private static string GetSearchClause(string searchText)
        {
            var searchClause = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchClause = " AND ( Dossier.Name LIKE '%" + searchText.Trim().EscapeSqlLikeWildcardCharacter().ToSafeSqlString() + "%'  or Dossier.Remarks LIKE '%" + searchText.Trim().EscapeSqlLikeWildcardCharacter().ToSafeSqlString() + "%' )";
            }
            return searchClause;
        }

        /// <summary>
        /// Modifies the name of the sharing type.
        /// </summary>
        /// <param name="result">The result.</param>
        private static void ModifySharingTypeName(DataSet result)
        {
            if (result != null && result.Tables.Count > 0)
            {
                foreach (DataTable table in result.Tables)
                {
                    if (table.HasRow() && table.Columns.Contains("SharingTypeId"))
                    {
                        foreach (DataRow row in table.Rows)
                        {
                            var sharingTypeId = row.Field<int>("SharingTypeId");
                            if (sharingTypeId != 0)
                            {
                                if (string.Equals(row.Field<string>("TypeName"), SharingTypeName.Public, StringComparison.OrdinalIgnoreCase))
                                {
                                    row["TypeName"] = SharingTypeHelper.GetSharingType(SharingTypes.Public);
                                }
                                else if (!string.Equals(row.Field<string>("TypeName"), SharingTypeName.ExternallyShared, StringComparison.OrdinalIgnoreCase))
                                {
                                    row["TypeName"] = SharingTypeHelper.GetSharingType(sharingTypeId);
                                }
                            }
                        }
                    }
                }
                result.AcceptChanges();
            }
        }

        /// <summary>
        /// Gets the total record count.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="typeClause">The type clause.</param>
        /// <param name="navigationCount">The navigation count.</param>
        /// <returns>
        /// Returns the total record count.
        /// </returns>
        private static int GetTotalRecordCount(DataTable result, string typeClause, ref int navigationCount)
        {
            var totalRecordCount = 0;
            foreach (DataRow item in result.Rows)
            {
                navigationCount += item.Field<int>("TotalDossier");
                if (string.IsNullOrWhiteSpace(typeClause) && string.Equals(DossierNavigationFilter.PublicShared, item.Field<string>("SharingType"), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                totalRecordCount += item.Field<int>("TotalDossier");
            }
            return totalRecordCount;
        }

        /// <summary>
        /// Adds the type navigation.
        /// </summary>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="navigationCount">The navigation count.</param>
        /// <param name="dossiersNavigation">The dossiers navigation.</param>
        /// <returns>
        /// Returns true if having public dossier else return false.
        /// </returns>
        private bool AddTypeNavigation(long? parentNewsletterId, DataSet dossiers, int navigationCount, ICollection<DossierNavigation> dossiersNavigation)
        {
            var isPublicDossierDisplay = false;
            if (dossiers.HasData(0) && !parentNewsletterId.HasValue)
            {
                var dossierNavigation = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Type
                };
                isPublicDossierDisplay = dossiers.Tables[0].AsEnumerable().Any(x => x.Field<string>("TypeName") == SharingTypeName.Public && x.Field<int>("TotalDossier") > 0);
                foreach (DataRow item in dossiers.Tables[0].Rows)
                {
                    var sharingTypeId = item.Field<int>("SharingTypeId");
                    if (navigationCount != item.Field<int>("TotalDossier") && sharingTypeId != 0)
                    {
                        var dossierNavigationItem = new DossierNavigationItem
                        {
                            Id = sharingTypeId,
                            Name = GetSharingTypeNameText(item.Field<string>("TypeName"), UiCultureCode),
                            TotalCount = item.Field<int>("TotalDossier")
                        };
                        dossierNavigation.DossierNavigationItems.Add(dossierNavigationItem);
                    }
                }
                if (dossierNavigation.DossierNavigationItems.Count > 0)
                {
                    dossiersNavigation.Add(dossierNavigation);
                }
            }
            return isPublicDossierDisplay;
        }

        /// <summary>
        /// Gets the sharing type name text.
        /// </summary>
        /// <param name="typeName">Name of the type.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>Return the sharing type</returns>
        public static string GetSharingTypeNameText(string typeName, string uiCultureCode)
        {
            var sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
            if (string.Equals(typeName, SharingTypeName.Private, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, uiCultureCode);
            }
            else if (string.Equals(typeName, SharingTypeName.Company, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypeCompany, uiCultureCode);
            }
            else if (string.Equals(typeName, SharingTypeName.Group, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypeGroup, uiCultureCode);
            }
            else if (string.Equals(typeName, SharingTypeName.Public, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypePublic, uiCultureCode);
            }
            return sharingTypeText;
        }

        /// <summary>
        /// Adds the public dossier item.
        /// </summary>
        /// <param name="pageNo">The page no.</param>
        /// <param name="isPublicDossierDisplay">if set to <c>true</c> public dossier display.</param>
        /// <param name="typeClause">The type clause.</param>
        /// <param name="dossierItems">The dossier items.</param>
        private void AddPublicDossierItem(int pageNo, bool isPublicDossierDisplay, string typeClause, ICollection<DossierItem> dossierItems)
        {
            if (pageNo == 1 && isPublicDossierDisplay && string.IsNullOrWhiteSpace(typeClause))
            {
                var dossierItem = new DossierItem
                {
                    Id = SharingTypes.Public,
                    Name = GetSharingTypeNameText(SharingTypeName.Public, UiCultureCode),
                    TypeName = GetSharingTypeNameText(SharingTypeName.Public, UiCultureCode),
                    IsPublicDossier = true
                };
                dossierItems.Add(dossierItem);
            }
        }

        /// <summary>
        /// Adds the newsletter archive item.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="dossierItems">The dossier items.</param>
        private void AddNewsletterArchiveItem(DossierListRequest requestData, DataSet dossiers, ICollection<DossierItem> dossierItems)
        {
            if (dossiers.HasData() && dossiers.HasData(5))
            {
                var isDisplayNewsletterArchive = dossiers.Tables[5].AsEnumerable().Any(x => string.Equals(x.Field<string>("DossierType"), ArchiveNewsletter.Archive, StringComparison.OrdinalIgnoreCase) && x.Field<int>("TotalDossier") > 0);
                if (requestData.PageNo == 1 && isDisplayNewsletterArchive && !requestData.ParentNewsletterId.HasValue)
                {
                    var dossierItem = new DossierItem
                    {
                        Id = Convert.ToInt64(ArchiveNewsletter.NewsletterArchiveId, CultureInfo.InvariantCulture),
                        Name = TextResourceManager.GetResource(TextResourceKeys.NewsletterArchive, UiCultureCode),
                        TypeName = TextResourceManager.GetResource(TextResourceKeys.NewsletterArchive, UiCultureCode)
                    };
                    dossierItems.Add(dossierItem);
                }
            }
        }

        /// <summary>
        /// Adds the dossiers.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="typeClause">The type clause.</param>
        /// <param name="isPublicDossierDisplay">if set to <c>true</c> if public dossier display.</param>
        /// <param name="dossierItems">The dossier items.</param>
        private void AddDossiers(DataSet dossiers, string typeClause, bool isPublicDossierDisplay, ICollection<DossierItem> dossierItems)
        {
            if (dossiers.HasData() && dossiers.HasData(2))
            {
                foreach (DataRow item in dossiers.Tables[2].Rows)
                {
                    if (string.IsNullOrWhiteSpace(typeClause) && isPublicDossierDisplay && string.Equals(item.Field<string>("TypeName"), SharingTypeName.Public, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var dossierItem = new DossierItem
                    {
                        Id = item.Field<long>("Id"),
                        UserId = item.Field<int>("UserId"),
                        Name = item.Field<string>("Name"),
                        Remarks = item.Field<string>("Remarks"),
                        DossierType = item.Field<string>("DossierType"),
                        TypeName = GetSharingTypeNameText(item.Field<string>("TypeName"), UiCultureCode),
                        TotalSharedDoc = item.Field<int>("TotalSharedDoc"),
                        DossierRights = item.Field<string>("DossierRights"),
                        SharingInfo = SharingTypeHelper.GetSharedByText(item.Field<string>("SharingType"), UiCultureCode),
                        SiteName = item.Field<string>("SiteName"),
                        LastChangedDate = item["LastChangedDate"] != DBNull.Value ? CultureHelper.GetShortDate(UiCultureCode, item.Field<DateTime>("LastChangedDate")) : null,
                        DateCreated = item["DateCreated"] != DBNull.Value ? CultureHelper.GetShortDate(UiCultureCode, item.Field<DateTime>("DateCreated")) : null,
                        IsPublicDossier = item.Field<bool>("IsPublic"),
                        ParentNewsletterId = item["ParentNewsletterId"] != DBNull.Value ? item.Field<long?>("ParentNewsletterId") : null,
                        InternalDossierType = item.Field<string>("DossierType")
                    };
                    dossierItems.Add(dossierItem);
                }
            }
        }

        /// <summary>
        /// Adds the dossier owner navigation.
        /// </summary>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="navigationCount">The navigation count.</param>
        /// <param name="dossiersNavigation">The dossiers navigation.</param>
        private static void AddDossierOwnerNavigation(long? parentNewsletterId, DataSet dossiers, int navigationCount, ICollection<DossierNavigation> dossiersNavigation)
        {
            if (dossiers.HasData() && dossiers.HasData(4) && !parentNewsletterId.HasValue)
            {
                var dossierNavigation = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Owner
                };
                foreach (DataRow item in dossiers.Tables[4].Rows)
                {
                    if (navigationCount != item.Field<int>("Total"))
                    {
                        var dossierNavigationItem = new DossierNavigationItem
                        {
                            Id = item.Field<int>("ID"),
                            Name = item.Field<string>("Name"),
                            TotalCount = item.Field<int>("Total")
                        };
                        dossierNavigation.DossierNavigationItems.Add(dossierNavigationItem);
                    }
                }
                if (dossierNavigation.DossierNavigationItems.Count > 0)
                {
                    dossiersNavigation.Add(dossierNavigation);
                }
            }
        }

        /// <summary>
        /// Adds the dossier sharing type navigation.
        /// </summary>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="navigationCount">The navigation count.</param>
        /// <param name="dossiersNavigation">The dossiers navigation.</param>
        private void AddDossierSharingTypeNavigation(long? parentNewsletterId, DataSet dossiers, int navigationCount, ICollection<DossierNavigation> dossiersNavigation)
        {
            if (dossiers.HasData() && dossiers.HasData(1) && !parentNewsletterId.HasValue)
            {
                var dossierNavigation = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Sharing
                };
                foreach (DataRow item in dossiers.Tables[1].Rows)
                {
                    if (navigationCount != item.Field<int>("TotalDossier"))
                    {
                        var dossierNavigationItem = new DossierNavigationItem
                        {
                            Name = SharingTypeHelper.GetSharedByText(item.Field<string>("SharingType"), UiCultureCode),
                            FilterText = item.Field<string>("SharingType"),
                            TotalCount = item.Field<int>("TotalDossier")
                        };
                        dossierNavigation.DossierNavigationItems.Add(dossierNavigationItem);
                    }
                }
                if (dossierNavigation.DossierNavigationItems.Count > 0)
                {
                    var navigationItems = dossierNavigation.DossierNavigationItems.ToList();
                    dossierNavigation.DossierNavigationItems.Clear();
                    dossierNavigation.DossierNavigationItems.AddRange(navigationItems.OrderBy(x => x.Name).ToList());
                    dossiersNavigation.Add(dossierNavigation);
                }
            }
        }

        /// <summary>
        /// Adds the dossier tag navigation.
        /// </summary>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="navigationCount">The navigation count.</param>
        /// <param name="dossiersNavigation">The dossiers navigation.</param>
        private static void AddDossierTagNavigation(long? parentNewsletterId, DataSet dossiers, int navigationCount, ICollection<DossierNavigation> dossiersNavigation)
        {
            if (dossiers.HasData() && dossiers.HasData(3) && !parentNewsletterId.HasValue)
            {
                var dossierNavigation = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Tag
                };
                foreach (DataRow item in dossiers.Tables[3].Rows)
                {
                    if (navigationCount != item.Field<int>("Total"))
                    {
                        var dossierNavigationItem = new DossierNavigationItem
                        {
                            Id = item.Field<int>("ID"),
                            Name = item.Field<string>("Name"),
                            TotalCount = item.Field<int>("Total")
                        };
                        dossierNavigation.DossierNavigationItems.Add(dossierNavigationItem);
                    }
                }
                if (dossierNavigation.DossierNavigationItems.Count > 0)
                {
                    dossiersNavigation.Add(dossierNavigation);
                }
            }
        }

        /// <summary>
        /// Adds the dossier type navigation.
        /// </summary>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="dossiersNavigation">The dossiers navigation.</param>
        private static void AddDossierTypeNavigation(long? parentNewsletterId, DataSet dossiers, ICollection<DossierNavigation> dossiersNavigation)
        {
            if (dossiers.HasData() && dossiers.HasData(5) && !parentNewsletterId.HasValue)
            {
                var dossierNavigation = new DossierNavigation
                {
                    Name = DossierNavigationFilter.DossierType
                };
                foreach (DataRow item in dossiers.Tables[5].Rows)
                {
                    var dossierNavigationItem = new DossierNavigationItem
                    {
                        Name = item.Field<string>("DossierType"),
                        FilterText = item.Field<string>("DossierType"),
                        TotalCount = item.Field<int>("TotalDossier")
                    };
                    dossierNavigation.DossierNavigationItems.Add(dossierNavigationItem);
                }
                if (dossierNavigation.DossierNavigationItems.Count > 0)
                {
                    dossiersNavigation.Add(dossierNavigation);
                }
            }
        }

        /// <summary>
        /// Adds the newsletter navigation.
        /// </summary>
        /// <param name="parentNewsletterId">The parent newsletter identifier.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="dossiersNavigation">The dossiers navigation.</param>
        private static void AddNewsletterNavigation(long? parentNewsletterId, DataSet dossiers, ICollection<DossierNavigation> dossiersNavigation)
        {
            if (dossiers.HasData() && dossiers.Tables.Count > 6 && dossiers.HasData(6) && parentNewsletterId.HasValue && parentNewsletterId.Value == -2)
            {
                var dossierNavigation = new DossierNavigation
                {
                    Name = DossierNavigationFilter.ParentNewsletter
                };
                foreach (DataRow item in dossiers.Tables[6].Rows)
                {
                    var dossierNavigationItem = new DossierNavigationItem
                    {
                        Id = Convert.ToInt32(item.Field<long>("ParentNewsletterId"), CultureInfo.InvariantCulture),
                        Name = item.Field<string>("Name"),
                        TotalCount = item.Field<int>("TotalNewsletterArchive")
                    };
                    dossierNavigation.DossierNavigationItems.Add(dossierNavigationItem);
                }
                if (dossierNavigation.DossierNavigationItems.Count > 0)
                {
                    dossiersNavigation.Add(dossierNavigation);
                }
            }
        }

        /// <summary>
        /// Gets the dossier names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns list of dossier names for particular user</returns>
        public ICollection<string> GetDossierNames(string searchText, int userId, int companyId)
        {
            var dossierNames = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchText) && userId > 0 && companyId > 0)
            {
                _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossiers = _dossierOptionUnitOfWork.DossierRepository.GetDossierNames(searchText, userId, companyId);
                if (dossiers.HasItem())
                {
                    dossierNames.AddRange(dossiers);
                }
            }
            return dossierNames;
        }

        /// <summary>
        /// Gets the shared dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Shared dossier details.
        /// </returns>
        public SharedDossierResponse GetSharedDossierDetails(long dossierId, int companyId)
        {
            var response = new SharedDossierResponse();
            _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _dossierOptionUnitOfWork.CompanyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _dossierOptionUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierDetails = _dossierOptionUnitOfWork.DossierRepository.GetDossierInformation(dossierId);
            if (dossierDetails != null)
            {
                var companyDetail = _dossierOptionUnitOfWork.CompanyRepository.GetCompanyDetail(companyId);
                if (companyDetail != null)
                {
                    response.IsUniversity = string.Equals(companyDetail.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase);
                    response.IsGovernmentCompany = string.Equals(companyDetail.CompanyType, CompanyType.Government, StringComparison.OrdinalIgnoreCase);
                    response.AllowExternalSharing = companyDetail.AllowInterCompanyDossierSharing;
                }
                response.DossierName = dossierDetails.Name;
                response.SharingType = dossierDetails.Type ?? SharingTypes.Private;
                response.SendEmail = dossierDetails.SendNotification.HasValue && dossierDetails.SendNotification.Value;
                response.DossierType = dossierDetails.DossierType;
                response.IsExternalCompanySharing = dossierDetails.EnableSharingWithExternalCompany.HasValue && dossierDetails.EnableSharingWithExternalCompany.Value;
                response.Remark = dossierDetails.Remarks;
                if (response.SharingType == SharingTypes.Company)
                {
                    response.CompanyAccessType = dossierDetails.CompanyAccessRights;
                    var externalSharedUser = _dossierOptionUnitOfWork.SharedDossierRepository.GetExternalDossierSharedUsers(dossierId);
                    var sharingList = FillSharingList(externalSharedUser);
                    response.SharingList.AddRange(sharingList);
                }
                else
                {
                    response.IsShowOnPublicDossier = dossierDetails.IsPublic;
                    var sharedUser = _dossierOptionUnitOfWork.SharedDossierRepository.GetSharedDossierUsers(dossierId, companyId);
                    var userSharingData = FillSharingList(sharedUser);
                    if (userSharingData != null)
                    {
                        response.SharingList.AddRange(userSharingData);
                    }
                    var departmentList = _dossierOptionUnitOfWork.DossierRepository.GetDepartments(companyId, dossierId);
                    if (departmentList.HasData())
                    {
                        foreach (DataRow department in departmentList.Tables[0].Rows)
                        {
                            var displayText = department.Field<string>("DepartmentName");
                            if (string.Equals(displayText, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase))
                            {
                                displayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode);
                            }
                            var sharingData = new UserSharingData
                            {
                                Department = department.Field<string>("DepartmentName"),
                                AccessType = department.Field<string>("AccessRights"),
                                ItemType = SharingTypeFilter.Department,
                                DisplayText = displayText
                            };
                            response.SharingList.Add(sharingData);
                        }
                    }
                }
                return response;
            }
            return response;
        }

        /// <summary>
        /// Fills the sharing list.
        /// </summary>
        /// <param name="sharedDossierDetails">The shared dossier details.</param>
        /// <returns>
        /// Returns collection of shared users
        /// </returns>
        private static ICollection<UserSharingData> FillSharingList(ICollection<SharedDossierDTO> sharedDossierDetails)
        {
            var sharedDossierDataList = new List<UserSharingData>();
            if (sharedDossierDetails != null)
            {
                foreach (var sharedDossierData in sharedDossierDetails)
                {
                    var userSharingData = new UserSharingData();
                    if (!string.Equals(sharedDossierData.AddedFrom, DossierSharingAddedFromType.Department, StringComparison.OrdinalIgnoreCase))
                    {
                        userSharingData.UserId = sharedDossierData.UserID;
                        userSharingData.UserName = sharedDossierData.OwnerFullName;
                        userSharingData.AccessType = sharedDossierData.AccessRights;
                        userSharingData.Email = sharedDossierData.EmailAddress;
                        if (string.Equals(sharedDossierData.AddedFrom, DossierSharingAddedFromType.Individual, StringComparison.OrdinalIgnoreCase))
                        {
                            userSharingData.ItemType = SharingTypeFilter.User;
                        }
                        else if (string.Equals(sharedDossierData.AddedFrom, DossierSharingAddedFromType.External, StringComparison.OrdinalIgnoreCase))
                        {
                            userSharingData.ItemType = SharingTypeFilter.Email;
                        }
                        userSharingData.IsInvitationAccepted = sharedDossierData.IsInvitationAccepted;
                        userSharingData.ApprovalStatus = sharedDossierData.ApprovalStatus;
                        userSharingData.ApprovalStatusChangedBy = sharedDossierData.ApprovalStatusChangedBy;
                    }
                    sharedDossierDataList.Add(userSharingData);
                }
            }
            return sharedDossierDataList;
        }

        /// <summary>
        /// Gets the dossier owner information.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns dossier owner information</returns>
        public ICollection<DossierOwnerResponse> GetDossierOwnerInformation(DossierOwnerRequest requestData)
        {
            var dossierOwner = new List<DossierOwnerResponse>();
            if (requestData != null)
            {
                _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _dossierOptionUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userRoles = _dossierOptionUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(requestData.UserId);
                var dossierData = requestData.CompanyId > 0 && userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator) ? _dossierOptionUnitOfWork.DossierRepository.GetDossiersForAdmin(requestData.DossierIds) : _dossierOptionUnitOfWork.DossierRepository.GetDossiers(requestData.UserId, requestData.DossierIds);
                if (dossierData.HasData())
                {
                    foreach (DataRow rowData in dossierData.Tables[0].Rows)
                    {
                        var dossierOwnerResponse = new DossierOwnerResponse { DossierId = rowData.Field<long>("ID"), Name = rowData.Field<string>("Name") };
                        if (requestData.UserId == rowData.Field<int>("UserID") || (requestData.CompanyId > 0 && userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator)))
                        {
                            dossierOwnerResponse.HasWriteAccess = true;
                            dossierOwnerResponse.Owners.AddRange(GetOwnerInformation(requestData, userRoles, dossierOwnerResponse.DossierId));
                        }
                        else
                        {
                            dossierOwnerResponse.HasWriteAccess = false;
                        }
                        if (requestData.DossierIds.Count == 1 && string.Equals(dossierData.Tables[0].Rows[0].Field<string>("DossierType"), DossierType.Dossier, StringComparison.OrdinalIgnoreCase))
                        {
                            var mappedItems = new List<MappedAlert>();
                            var dossierId = requestData.DossierIds.First();
                            var userId = requestData.CompanyId > 0 ? _dossierOptionUnitOfWork.DossierRepository.GetUserIdByDossierId(dossierId) : requestData.UserId;
                            var alertInfo = _dossierOptionUnitOfWork.DossierRepository.GetAlerts(userId, dossierId);
                            if (alertInfo.HasItem())
                            {
                                foreach (var rowInfo in alertInfo)
                                {
                                    var mappedAlert = new MappedAlert
                                    {
                                        AlertId = rowInfo.ID,
                                        Name = rowInfo.Name
                                    };
                                    if (userId == rowInfo.UserID)
                                    {
                                        mappedAlert.HasWriteAccess = true;
                                        mappedAlert.IsSelected = true;
                                    }
                                    else
                                    {
                                        mappedAlert.HasWriteAccess = false;
                                        mappedAlert.IsSelected = false;
                                    }
                                    mappedItems.Add(mappedAlert);
                                }
                            }
                            dossierOwnerResponse.MappedAlerts.AddRange(mappedItems);
                            dossierOwnerResponse.DossierType = rowData.Field<string>("DossierType");
                        }
                        dossierOwner.Add(dossierOwnerResponse);
                    }
                }
            }
            return dossierOwner;
        }

        /// <summary>
        /// Gets the owner information.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="userRoles">The user roles.</param>
        /// <param name="dossierId">The dossierId.</param>
        /// <returns>Return owner information</returns>
        private Dictionary<int, string> GetOwnerInformation(DossierOwnerRequest requestData, ICollection<string> userRoles, long dossierId)
        {
            var userId = _dossierOptionUnitOfWork.DossierRepository.GetUserIdByDossierId(dossierId);
            var changeOwnerData = requestData.CompanyId > 0 && userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator) ? _dossierOptionUnitOfWork.AppUserRepository.GetUsersForAdminChangeDossierOwner(requestData.CompanyId, userId) : _dossierOptionUnitOfWork.SharedDossierRepository.GetUsersForChangeDossierOwner(dossierId);
            var sharedOwnersList = new Dictionary<int, string>();
            if (changeOwnerData.HasItem())
            {
                foreach (var changeOwnerRowData in changeOwnerData)
                {
                    sharedOwnersList.Add(changeOwnerRowData.UserID, changeOwnerRowData.FullName);
                }
            }
            return sharedOwnersList;
        }

        /// <summary>
        /// Gets the document tag details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document tag response
        /// </returns>
        public DocumentTagResponse GetDocumentTagDetails(DocumentTagRequest requestData)
        {
            var responseData = new DocumentTagResponse()
            {
                ExistingTagItems = new List<DocumentTags>(),
                OtherTagItems = new List<DocumentTags>()
            };
            if (requestData != null)
            {
                _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    responseData.Status = ResponseStatus.NoAccess;
                    return responseData;
                }
                var dsCurrentTags = _dossierOptionUnitOfWork.DossierRepository.GetCurrentTags(requestData.DocumentsId, requestData.DossierId);
                var excludeTags = new List<long>();
                if (dsCurrentTags.HasData())
                {
                    foreach (DataRow rowData in dsCurrentTags.Tables[0].Rows)
                    {
                        var documentTags = new DocumentTags
                        {
                            Id = rowData.Field<long>("TagID"),
                            Name = rowData.Field<string>("TagName")
                        };
                        if (rowData.Field<int>("Count") == requestData.DocumentsId.Count)
                        {
                            documentTags.IsSelected = true;
                        }
                        else
                        {
                            documentTags.IsSelected = true;
                            documentTags.IsPartialSelected = true;
                        }
                        excludeTags.Add(rowData.Field<long>("TagID"));
                        responseData.ExistingTagItems.Add(documentTags);
                    }
                }
                var dsOtherTags = _dossierOptionUnitOfWork.DossierRepository.GetOtherTags(requestData.DocumentsId, requestData.DossierId, excludeTags);
                if (dsOtherTags.HasData())
                {
                    foreach (DataRow rowData in dsOtherTags.Tables[0].Rows)
                    {
                        var documentTags = new DocumentTags
                        {
                            Id = rowData.Field<long>("TagID"),
                            Name = rowData.Field<string>("TagName")
                        };
                        responseData.OtherTagItems.Add(documentTags);
                    }
                }
                responseData.Status = ResponseStatus.Success;
                return responseData;
            }
            responseData.Status = ResponseStatus.Failure;
            return responseData;
        }

        /// <summary>
        /// Saves the document tag.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        public string SaveDocumentTag(DocumentTagRequest requestData)
        {
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsDossierDocId = _dossierOptionUnitOfWork.DossierRepository.GetDossierDocuments(requestData.DocumentsId, requestData.DossierId);
                foreach (var tagName in requestData.TagItems)
                {
                    if (!string.IsNullOrWhiteSpace(tagName))
                    {
                        var tagId = _dossierOptionUnitOfWork.DossierRepository.CheckTagName(tagName);
                        foreach (var docId in requestData.DocumentsId)
                        {
                            var dossDocId = GetDossierDocId(dsDossierDocId, docId);
                            tagId = _dossierOptionUnitOfWork.DossierRepository.InsertNewTag(tagId, dossDocId, tagName);
                        }
                    }
                }
                foreach (var docId in requestData.DocumentsId)
                {
                    var dossDocId = GetDossierDocId(dsDossierDocId, docId);
                    if (dossDocId != 0)
                    {
                        foreach (var tagIdsValue in requestData.TagsId)
                        {
                            if (!string.IsNullOrWhiteSpace(tagIdsValue))
                            {
                                var tagType = tagIdsValue.Split(':');
                                if (string.Equals(tagType[1], "F", StringComparison.OrdinalIgnoreCase))
                                {
                                    _dossierOptionUnitOfWork.DossierRepository.PerformExistingCheckedTagsOperation(Convert.ToInt64(tagType[0], CultureInfo.InvariantCulture), dossDocId);
                                }
                            }
                        }
                        foreach (var tagIdValueUnchecked in requestData.UncheckedTagsId)
                        {
                            if (tagIdValueUnchecked != null)
                            {
                                _dossierOptionUnitOfWork.DossierRepository.PerformExistingNotCheckedTagsOperation(Convert.ToInt64(tagIdValueUnchecked, CultureInfo.InvariantCulture), dossDocId);
                            }
                        }
                    }
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Gets the dossier document identifier.
        /// </summary>
        /// <param name="dsDossierDocId">The ds dossier document identifier.</param>
        /// <param name="docId">The document identifier.</param>
        /// <returns>Returns dossier document Id</returns>
        private static long GetDossierDocId(DataSet dsDossierDocId, string docId)
        {
            if (dsDossierDocId != null)
            {
                var drResult = dsDossierDocId.Tables[0].AsEnumerable().Where(dr => string.Equals(dr.Field<string>("FinalDocumentID"), docId, StringComparison.Ordinal)).Select(row => row).ToList();
                return drResult.HasItem() ? drResult[0].Field<long>("DossierDocID") : 0;
            }
            return 0;
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier data.</returns>
        public IDictionary<long, string> GetDossiers(int userId)
        {
            return _dossierOptionUnitOfWork.DossierRepository.GetDossiers(userId);
        }

        /// <summary>
        /// Gets the collection navigation filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection navigation filter list.
        /// </returns>
        public ICollection<CollectionNavigationFilterDetail> GetCollectionNavigationFilters(int userId)
        {
            var data = new List<CollectionNavigationFilterDetail>();
            _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var collections = _dossierOptionUnitOfWork.DossierRepository.GetCollections(userId);
            if (collections.HasData())
            {
                foreach (DataRow dataRow in collections.Tables[0].Rows)
                {
                    var collectionsFilterSearchNavigation = new CollectionNavigationFilterDetail
                    {
                        Id = dataRow.Field<long>("Id"),
                        Name = dataRow.Field<string>("Name"),
                        Field = CustomNavigations.CollectionFilter
                    };
                    data.Add(collectionsFilterSearchNavigation);
                }
            }
            return data;
        }

        #endregion
    }
}