using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Dossier widget manager class
    /// </summary>
    public class DossierWidgetManager : BusinessBase, IDossierWidgetManager
    {
        #region Member variables

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The dossier widget unit of work
        /// </summary>
        private readonly IDossierWidgetUnitOfWork _dossierWidgetUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierWidgetManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierWidgetUnitOfWork">The dossier widget unit of work.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="log">The log.</param>
        public DossierWidgetManager(string subSiteCode, IDossierWidgetUnitOfWork dossierWidgetUnitOfWork, IDossierAuthorization dossierAuthorization, ISubSiteInformation subSiteInformation, ILogger log)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierWidgetUnitOfWork = dossierWidgetUnitOfWork;
            _subSiteInformation = subSiteInformation;
            _log = log;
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
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Checks the maximum limit status to add dossier on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status
        /// </returns>
        public string CheckMaxLimitStatusToAddDossierOnHomepage(int userId)
        {
            var alReadyAddedSourceCount = GetAddedDossierCountOnHomepage(userId);
            return alReadyAddedSourceCount >= ConfigurationParameter.MaxPinnedDossiersOnHomepage ? ResponseStatus.MaxLimitReached : ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the added dossier count on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return dossier count which are added to personal home page
        /// </returns>
        public int GetAddedDossierCountOnHomepage(int userId)
        {
            return _dossierWidgetUnitOfWork.HomepageDossierRepository.GetAddedDossierOnHomepageCount(userId);
        }

        /// <summary>
        /// changed pinned dossier status.
        /// </summary>
        /// <param name="pinnedUnpinnedDossierFromHomepageRequest">The pinned unpinned dossier from homepage request.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        public string ChangePinnedDossierStatusOfPersonalHomepage(PinnedUnpinnedDossierFromHomepageRequest pinnedUnpinnedDossierFromHomepageRequest)
        {
            if (pinnedUnpinnedDossierFromHomepageRequest != null)
            {
                if (!pinnedUnpinnedDossierFromHomepageRequest.IsPinned)
                {
                    var maximumLimit = CheckMaxLimitStatusToAddDossierOnHomepage(pinnedUnpinnedDossierFromHomepageRequest.UserId);
                    if (maximumLimit.Equals(ResponseStatus.MaxLimitReached))
                    {
                        return ResponseStatus.MaxLimitReached;
                    }
                }
                else
                {
                    pinnedUnpinnedDossierFromHomepageRequest.IsDeleted = true;
                }
                if (_dossierAuthorization.AuthorizeDossierAccess(pinnedUnpinnedDossierFromHomepageRequest.UserId, new List<long> { pinnedUnpinnedDossierFromHomepageRequest.DossierId }, DossierAuthorizationMode.Access))
                {
                    var pinnedUnpinnedDossierFromHomepageRequestData = Mapper.Map<PinnedUnpinnedDossierFromHomepageRequest, HomepageDossier>(pinnedUnpinnedDossierFromHomepageRequest);
                    _dossierWidgetUnitOfWork.HomepageDossierRepository.ChangePinnedDossierStatusOfPersonalHomepage(pinnedUnpinnedDossierFromHomepageRequestData);
                    LogApplicationUsage(pinnedUnpinnedDossierFromHomepageRequest, false);
                    return ResponseStatus.Success;
                }
            }
            return ResponseStatus.NoAccess;
        }

        /// <summary>
        /// Adds the un pinned dossier.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        public void AddUnpinnedDossier(HomepageDossier homepageDossier)
        {
            if (homepageDossier != null)
            {
                if (_dossierWidgetUnitOfWork.HomepageDossierRepository.IsUnpinnedDossierDeleted(homepageDossier)) return;
                if (_dossierWidgetUnitOfWork.HomepageDossierRepository.IsDossierExistOnHomepage(homepageDossier.DossierId, homepageDossier.SubDossierDocId, homepageDossier.UserId))
                {
                    _dossierWidgetUnitOfWork.HomepageDossierRepository.UpdateDossierOnHomepage(homepageDossier);
                }
                else
                {
                    if (CheckMaxLimitStatusForUnpinnedDossier(homepageDossier.UserId) == ResponseStatus.MaxLimitReached)
                    {
                        _dossierWidgetUnitOfWork.HomepageDossierRepository.UpdateUnpinnedItem(homepageDossier);
                    }
                    else
                    {
                        AddDossierOnHomepage(homepageDossier);
                        LogApplicationUsageForUnpinnedDossier(homepageDossier);
                    }
                }
            }
        }

        /// <summary>
        /// Updates the dossier last search date.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        public void UpdateDossierLastSearchDate(HomepageDossier homepageDossier)
        {
            _dossierWidgetUnitOfWork.HomepageDossierRepository.UpdateDossierLastSearchDate(homepageDossier);
        }

        /// <summary>
        /// Removes the unused unpinned items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void RemoveUnusedUnpinnedItems(int userId, int companyId)
        {
            var dossierIds = _dossierWidgetUnitOfWork.HomepageDossierRepository.RemoveUnusedUnpinnedDossierItems(userId);
            if (dossierIds == null) return;
            var pinnedUnpinnedDossierFromHomepageRequest = new PinnedUnpinnedDossierFromHomepageRequest { UserId = userId, CompanyId = companyId };
            foreach (var dossierId in dossierIds)
            {
                pinnedUnpinnedDossierFromHomepageRequest.DossierId = dossierId;
                LogApplicationUsage(pinnedUnpinnedDossierFromHomepageRequest, true);
            }
        }

        /// <summary>
        /// Gets the add to homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns add dossier to homepage response
        /// </returns>
        public AddDossierToHomepageResponse GetAddToHomepageDossiers(int userId, int companyId)
        {
            var response = new AddDossierToHomepageResponse();
            if (userId > 0 && companyId > 0)
            {
                if (string.Equals(CheckMaxLimitStatusToAddDossierOnHomepage(userId), ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                {
                    response.Status = ResponseStatus.MaxLimitReached;
                }
                else
                {
                    _dossierWidgetUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var dossiers = _dossierWidgetUnitOfWork.DossierRepository.GetAddToHomepageDossiers(userId, companyId);
                    response.Status = ResponseStatus.Success;
                    if (dossiers.HasData())
                    {
                        response.AddToHomepageDossierListResponse.AddRange(CreateAddToHomepageDossierResponse(dossiers));
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Adds the dossiers on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string AddDossierOnHomepage(AddDossierOnHomepageRequest requestData)
        {
            var status = string.Empty;
            if (requestData != null && requestData.DossierItems.Count > 0)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, requestData.DossierItems, DossierAuthorizationMode.Access))
                {
                    return ResponseStatus.NoAccess;
                }
                if (GetAddedDossierCountOnHomepage(requestData.UserId) >= ConfigurationParameter.MaxPinnedDossiersOnHomepage)
                {
                    status = ResponseStatus.MaxLimitReached;
                }
                else
                {
                    var subDossierDocumentId = requestData.SubDossierDocId;
                    var dossierId = requestData.DossierItems.ElementAt(0);
                    if (requestData.SubDossierDocId.HasValue && requestData.SubDossierDocId.Value == dossierId)
                    {
                        subDossierDocumentId = null;
                    }
                    var homepageDossier = new HomepageDossier
                    {
                        UserId = requestData.UserId,
                        DossierId = dossierId,
                        SubDossierDocId = subDossierDocumentId,
                        IsPinned = requestData.IsPinned,
                        ModifiedDate = requestData.ModifiedDate
                    };
                    AddDossierOnHomepage(homepageDossier);
                    status = ResponseStatus.Success;
                    AddDossiersOnHomepageLog(requestData);
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of homepage dossier.
        /// </returns>
        public HomepageDossierResponse GetHomepageDossiers(int userId)
        {
            if (userId > 0)
            {
                var companyId = _dossierWidgetUnitOfWork.CompanyRepository.GetCompanyId(userId);
                RemoveUnusedUnpinnedItems(userId, companyId);
                _dossierWidgetUnitOfWork.HomepageDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossiers = _dossierWidgetUnitOfWork.HomepageDossierRepository.GetDossiers(userId);
                return dossiers.HasData() ? ProcessHomePageDossier(dossiers, userId) : null;
            }
            return null;
        }

        /// <summary>
        /// Removes the dossier from homepage.
        /// </summary>
        /// <param name="removeDossierFromHomepageRequest">The remove dossier from homepage request.</param>
        /// <returns>Returns status of removing dossier from homepage.</returns>
        public string RemoveDossierFromHomepage(RemoveDossierFromHomepageRequest removeDossierFromHomepageRequest)
        {
            if (removeDossierFromHomepageRequest != null && removeDossierFromHomepageRequest.UserId > 0 && removeDossierFromHomepageRequest.Id > 0)
            {
                var appUserDetail = _dossierWidgetUnitOfWork.AppUserRepository.GetBasicInformation(removeDossierFromHomepageRequest.UserId);
                var homepageDossierId = _dossierWidgetUnitOfWork.HomepageDossierRepository.GetHomepagePinnedDossierId(removeDossierFromHomepageRequest.UserId, removeDossierFromHomepageRequest.Id);
                if (homepageDossierId > 0)
                {
                    var pinnedUnpinnedDossierFromHomepageRequest = new PinnedUnpinnedDossierFromHomepageRequest
                    {
                        CompanyId = appUserDetail.CompID,
                        Department = appUserDetail.Department,
                        DossierId = removeDossierFromHomepageRequest.Id,
                        FunctionArea = appUserDetail.FunctionArea,
                        HomepageDossierId = homepageDossierId,
                        IsPinned = true,
                        UserId = removeDossierFromHomepageRequest.UserId
                    };
                    return ChangePinnedDossierStatusOfPersonalHomepage(pinnedUnpinnedDossierFromHomepageRequest);
                }
            }
            return null;
        }

        /// <summary>
        /// Adds the dossier on homepage.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        private void AddDossierOnHomepage(HomepageDossier homepageDossier)
        {
            _dossierWidgetUnitOfWork.HomepageDossierRepository.AddDossierOnHomepage(homepageDossier);
        }

        /// <summary>
        /// Application usage log.
        /// </summary>
        /// <param name="pinnedUnpinnedDossierFromHomepageRequest">The pinned unpinned dossier from homepage request.</param>
        /// <param name="isAutomaticUnpinnedRemovalEvent">Set to true if is automatic unpinned removal event else false.</param>
        private void LogApplicationUsage(PinnedUnpinnedDossierFromHomepageRequest pinnedUnpinnedDossierFromHomepageRequest, bool isAutomaticUnpinnedRemovalEvent)
        {
            var eventId = pinnedUnpinnedDossierFromHomepageRequest.IsPinned ? EventType.PhpRemoveItem : EventType.PhpPinnedItem;
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = isAutomaticUnpinnedRemovalEvent ? EventType.PhpAutomaticUnpinnedItemRemoved : eventId,
                UserId = pinnedUnpinnedDossierFromHomepageRequest.UserId,
                CompanyId = pinnedUnpinnedDossierFromHomepageRequest.CompanyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Dossier, pinnedUnpinnedDossierFromHomepageRequest.DossierId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            if (!isAutomaticUnpinnedRemovalEvent)
            {
                applicationUsageLogdata.Department = pinnedUnpinnedDossierFromHomepageRequest.Department;
                applicationUsageLogdata.FunctionArea = pinnedUnpinnedDossierFromHomepageRequest.FunctionArea;
            }
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Application usage log.
        /// </summary>
        /// <param name="unpinnedDossierFromHomepageRequest">The unpinned dossier from homepage request.</param>
        private void LogApplicationUsageForUnpinnedDossier(HomepageDossier unpinnedDossierFromHomepageRequest)
        {
            var companyId = _dossierWidgetUnitOfWork.AppUserRepository.GetCompanyIdByUserId(unpinnedDossierFromHomepageRequest.UserId);
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.PhpUnpinnedItem,
                UserId = unpinnedDossierFromHomepageRequest.UserId,
                CompanyId = companyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Dossier, unpinnedDossierFromHomepageRequest.DossierId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Checks the maximum limit status for un pinned dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        private string CheckMaxLimitStatusForUnpinnedDossier(int userId)
        {
            var alReadyAddedDossierCount = _dossierWidgetUnitOfWork.HomepageDossierRepository.GetAddedUnpinnedDossierOnHomepageCount(userId);
            return alReadyAddedDossierCount >= ConfigurationParameter.MaxUnpinnedDossiersOnHomepage ? ResponseStatus.MaxLimitReached : ResponseStatus.Success;
        }

        /// <summary>
        /// Creates the add to homepage dossier response.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        /// <returns>
        /// Returns list of add dossiers to homepage. 
        /// </returns>
        private static ICollection<AddToHomepageDossierListResponse> CreateAddToHomepageDossierResponse(DataSet dossiers)
        {
            var dossierItems = SetAddDossierToHomepageStructure(dossiers);
            var response = FillAddToHomepageDossierResponse(dossierItems);
            return response;
        }

        /// <summary>
        /// Sets the add dossier to homepage structure.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        /// <returns>
        /// Returns dossier structure.
        /// </returns>
        private static DataSet SetAddDossierToHomepageStructure(DataSet dossiers)
        {
            var dossierItems = dossiers;
            var stack = new Stack<Tuple<string, string>>();
            var lastLevel = 0;
            if (dossiers.Tables[0].HasRow())
            {
                dossierItems = RemoveAlreadyAddedSubDossiers(dossierItems);
                if (dossierItems.HasData() && dossierItems.Tables.Count > 1 && dossierItems.Tables[1].HasRow())
                {
                    foreach (DataRow item in dossierItems.Tables[1].Rows)
                    {
                        if (Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture) == 1)
                        {
                            item["parentId"] = DBNull.Value;
                            stack.Clear();
                            stack.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                            lastLevel = 1;
                        }
                        else
                        {
                            if (lastLevel < Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture))
                            {
                                item["parentId"] = stack.Peek().Item2;
                                stack.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                                lastLevel = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                            }
                            else if (lastLevel > Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture))
                            {
                                while (stack.Count >= Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture))
                                {
                                    stack.Pop();
                                }
                                item["parentId"] = stack.Peek().Item2;
                                stack.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                                lastLevel = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                stack.Pop();
                                item["parentId"] = stack.Peek().Item2;
                                lastLevel = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                                stack.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                            }
                        }
                    }
                }
            }
            return dossierItems;
        }

        /// <summary>
        /// Removes the already added sub dossiers.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        /// <returns>
        /// Returns modified dossier list
        /// </returns>
        private static DataSet RemoveAlreadyAddedSubDossiers(DataSet dossiers)
        {
            var dossierItems = dossiers;
            if (dossiers.HasData() && dossiers.Tables.Count > 1 && dossiers.Tables[1].HasRow())
            {
                var header = dossierItems.Tables[1];
                header.Columns.Add("parentId", typeof(int));
                long? dossierId = null;
                int? level = null;
                foreach (DataRow item in dossierItems.Tables[1].Rows)
                {
                    if (item["HomePageDossierId"] != DBNull.Value && Convert.ToInt32(item["HomePageDossierId"], CultureInfo.InvariantCulture) > 0)
                    {
                        dossierId = Convert.ToInt64(item["DossierId"], CultureInfo.InvariantCulture);
                        level = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                        item.Delete();
                    }
                    else if (dossierId.HasValue && dossierId.Value > 0)
                    {
                        if (Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture) > level.Value)
                        {
                            item.Delete();
                        }
                        else
                        {
                            dossierId = null;
                            level = null;
                        }
                    }
                }
                dossierItems.AcceptChanges();
            }
            return dossierItems;
        }

        /// <summary>
        /// Fills the add to homepage dossier response.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        /// <returns>
        /// Returns list of add dossiers to homepage.
        /// </returns>
        private static ICollection<AddToHomepageDossierListResponse> FillAddToHomepageDossierResponse(DataSet dossiers)
        {
            var homepageDossierResponse = new List<AddToHomepageDossierListResponse>();
            foreach (DataRow row in dossiers.Tables[0].Rows)
            {
                var dossier = new AddToHomepageDossierListResponse { DossierId = Convert.ToInt64(row["DossierId"], CultureInfo.InvariantCulture), Name = row["DossierName"].ToString(), IsPublic = Convert.ToBoolean(row["IsPublic"], CultureInfo.InvariantCulture) };
                if (dossiers.Tables.Count > 1 && dossiers.Tables[1].HasRow())
                {
                    var subDossiers = dossiers.Tables[1].Rows.Cast<DataRow>().Where(item => Convert.ToInt64(item["DossierId"], CultureInfo.InvariantCulture) == Convert.ToInt64(row["DossierId"], CultureInfo.InvariantCulture) && Convert.ToInt64(item["Level"], CultureInfo.InvariantCulture) == 1).ToList();
                    if (subDossiers.Count > 0)
                    {
                        foreach (var innerDossier in subDossiers)
                        {
                            var subDossier = new AddToHomepageDossierListResponse
                            {
                                DossierDocId = Convert.ToInt64(innerDossier["DossierDocId"], CultureInfo.InvariantCulture),
                                SubDossierId = Convert.ToInt64(innerDossier["DossierHeaderId"], CultureInfo.InvariantCulture),
                                Name = innerDossier["DossierHeaderName"].ToString(),
                                DossierId = dossier.DossierId
                            };
                            FillAddToHomepageSubDossiers(Convert.ToInt64(innerDossier["DossierDocId"], CultureInfo.InvariantCulture), subDossier, dossiers, dossier.DossierId);
                            dossier.HomepageDossierList.Add(subDossier);
                        }
                    }
                }
                homepageDossierResponse.Add(dossier);
            }
            return homepageDossierResponse;
        }

        /// <summary>
        /// Fills the add to homepage sub dossiers.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <param name="subdossier">The subdossier.</param>
        /// <param name="subDossierData">The sub dossier data.</param>
        /// <param name="parentDossierId">The parent dossier identifier.</param>
        private static void FillAddToHomepageSubDossiers(long? dossierDocId, AddToHomepageDossierListResponse subdossier, DataSet subDossierData, long parentDossierId)
        {
            var subDossiers = subDossierData.Tables[1].Rows.Cast<DataRow>().Where(item => !Convert.IsDBNull(item["parentId"]) && Convert.ToInt32(item["parentId"], CultureInfo.InvariantCulture) == dossierDocId).Select(row => new AddToHomepageDossierListResponse
            {
                DossierDocId = Convert.ToInt64(row["DossierDocId"], CultureInfo.InvariantCulture),
                Name = row["DossierHeaderName"].ToString(),
                SubDossierId = Convert.ToInt64(row["DossierHeaderId"], CultureInfo.InvariantCulture)
            }).ToList();
            foreach (var response in subDossiers)
            {
                var addToHomepageDossierListResponse = new AddToHomepageDossierListResponse
                {
                    Name = response.Name,
                    DossierDocId = response.DossierDocId,
                    DossierId = parentDossierId,
                    SubDossierId = response.SubDossierId
                };
                FillAddToHomepageSubDossiers(response.DossierDocId, addToHomepageDossierListResponse, subDossierData, parentDossierId);
                subdossier.HomepageDossierList.Add(addToHomepageDossierListResponse);
            }
        }

        /// <summary>
        /// Adds the dossiers on homepage log.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        private void AddDossiersOnHomepageLog(AddDossierOnHomepageRequest requestData)
        {
            var applicationUsageLogData = new ApplicationUsageLog
            {
                EventId = EventType.PhpAddNewItem,
                UserId = requestData.UserId,
                CompanyId = requestData.CompanyId,
                Department = requestData.Department,
                FunctionArea = requestData.FunctionArea,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", "<phpdetails><itemtype>", ItemType.Dossier, "</itemtype><itemid>", requestData.DossierItems.ElementAt(0), "</itemid></phpdetails>"),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogData);
        }

        /// <summary>
        /// Processes the home page dossier.
        /// </summary>
        /// <param name="homePageDossier">The home page dossier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns response.
        /// </returns>
        private HomepageDossierResponse ProcessHomePageDossier(DataSet homePageDossier, int userId)
        {
            var dossiers = new List<HomepageDossierListResponse>();
            var response = new HomepageDossierResponse();
            var lastLogOn = _dossierWidgetUnitOfWork.AppUserRepository.GetLastLogOnDate(userId);
            foreach (DataRow row in homePageDossier.Tables[0].Rows)
            {
                var homepageDossier = new HomepageDossierListResponse
                {
                    HomepageDossierId = row.Field<int>("HomePageDossierId"),
                    Name = row.Field<string>("Name")
                };
                if (row["SubDossierDocId"] != DBNull.Value)
                {
                    homepageDossier.SubDossierId = row.Field<long>("SubDossierDocId");
                }
                homepageDossier.LastModifiedDate = row.Field<DateTime?>("LastModifiedDate");
                homepageDossier.DossierNote = row.Field<string>("DossierNote");
                homepageDossier.SharingInfo = SharingTypeHelper.GetSharedByText(row.Field<string>("SharingInfo"), UiCultureCode);
                homepageDossier.DossierId = row.Field<long>("DossierId");
                homepageDossier.IsPinned = row.Field<bool>("IsPinned");
                if (row["DateCreated"] != DBNull.Value)
                {
                    homepageDossier.DateCreated = row.Field<DateTime>("DateCreated");
                }
                if (row["ModifiedDate"] != DBNull.Value)
                {
                    homepageDossier.ModifiedDate = row.Field<DateTime>("ModifiedDate");
                }
                var fromDate = row.Field<DateTime?>("LastSearchDate") ?? lastLogOn;
                homepageDossier.LastSearchDate = fromDate;
                homepageDossier.NewDocumentCount = _dossierWidgetUnitOfWork.HomepageDossierRepository.GetNewlyAddedDocumentCount(homepageDossier.SubDossierId ?? 0, row.Field<long>("DossierId"), fromDate, userId);
                homepageDossier.DossierType = row.Field<int>("DossierType").ToString(CultureInfo.InvariantCulture);
                dossiers.Add(homepageDossier);
            }
            var pinnedDossiers = (from dossier in dossiers where dossier.IsPinned orderby dossier.Name select dossier).ToList();
            response.PinnedDossiers.AddRange(pinnedDossiers);
            if (_dossierWidgetUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var unpinnedDossiers = (from dossier in dossiers where !dossier.IsPinned orderby dossier.ModifiedDate descending select dossier).ToList();
                response.UnpinnedDossiers.AddRange(unpinnedDossiers);
            }
            return response;
        }

        /// <summary>
        /// checks homepage status for dossier.
        /// </summary>
        /// <param name="requestData">The add dossier on home page request.</param>
        public AddDossierOnHomepageResponse CheckHomepageStatusForDossiers(AddDossierOnHomepageRequest requestData)
        {
            var responseModel = new AddDossierOnHomepageResponse();
            int totalCount = 0;
            if (requestData != null && requestData.DossierItems.Count > 0)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, requestData.DossierItems, DossierAuthorizationMode.Access))
                {
                    responseModel.Status.Add(ResponseStatus.NoAccess);
                    return responseModel;
                }
                var dossierIds = requestData.DossierItems;
                var homepageDossiers = _dossierWidgetUnitOfWork.DossierRepository.GetHomepageDossiers(requestData.UserId);
                var totalAddedDossierItems = new Dictionary<long, string>();
                if (homepageDossiers != null && homepageDossiers.Count > 0)
                {
                    totalCount = homepageDossiers.Count;
                    responseModel.AllReadyAddedDossierItems = new Dictionary<long, string>();
                    totalAddedDossierItems = homepageDossiers.GroupBy(x => x.DossierId).ToDictionary(f => f.Key, f => f.First().Name);
                }
                responseModel.NewDossierItems = new Dictionary<long, string>();
                if (dossierIds.HasItem())
                {
                    var dossiers = _dossierWidgetUnitOfWork.DossierRepository.GetDossiersById(dossierIds);
                    if (dossiers.HasItem())
                    {
                        foreach (var dossier in dossiers)
                        {
                            if (totalAddedDossierItems.HasItem() && totalAddedDossierItems.ContainsKey(dossier.ID))
                            {
                                responseModel.AllReadyAddedDossierItems.Add(dossier.ID, dossier.Name);
                            }
                            else
                            {
                                responseModel.NewDossierItems.Add(dossier.ID, dossier.Name);
                            }
                        }
                    }
                }
                responseModel = GetResponseModelStatus(requestData, responseModel, totalCount, totalAddedDossierItems);
            }
            return responseModel;
        }

        /// <summary>
        /// Gets status for dossier.
        /// </summary>
        /// <param name="requestData">The status for dossier request.</param>
        /// <param name="responseModel">The response model</param>
        /// <param name="totalCount">The total count</param>
        /// <param name="totalAddedDossierItems">The total added dossiers items</param>
        /// <returns>Returns status of the response model</returns>
        private static AddDossierOnHomepageResponse GetResponseModelStatus(AddDossierOnHomepageRequest requestData, AddDossierOnHomepageResponse responseModel, int totalCount, Dictionary<long, string> totalAddedDossierItems)
        {
            var maxLimit = ConfigurationParameter.MaxPinnedDossiersOnHomepage;
            if (requestData.DossierItems.Count > 1)
            {
                if (totalAddedDossierItems.Count > 0)
                {
                    if (totalCount >= maxLimit)
                    {
                        responseModel.Status.Add(ResponseStatus.MaxLimitReached);
                    }
                    else
                    {
                        if (responseModel.NewDossierItems.HasItem() && totalCount + responseModel.NewDossierItems.Count > maxLimit)
                        {
                            responseModel.Status.Add(ResponseStatus.MaxLimitReached);
                        }
                        else
                        {
                            if (responseModel.AllReadyAddedDossierItems.HasItem())
                            {
                                responseModel.Status.Add(ResponseStatus.MultipleSelectedItemsAlreadyOnPersonalHomepage);
                            }

                            if (responseModel.NewDossierItems.HasItem())
                            {
                                responseModel.Status.Add(ResponseStatus.MultipleAddItemsOnHomepageConfirmation);
                            }
                        }
                    }
                }
                else
                {
                    responseModel.Status.Add(requestData.DossierItems.Count > maxLimit ? ResponseStatus.MaxLimitReached : ResponseStatus.MultipleAddItemsOnHomepageConfirmation);
                }
            }
            else
            {
                if (responseModel.AllReadyAddedDossierItems.HasItem())
                {
                    responseModel.Status.Add(ResponseStatus.MultipleSelectedItemsAlreadyOnPersonalHomepage);
                }
                else if (totalCount >= maxLimit)
                {
                    responseModel.Status.Add(ResponseStatus.MaxLimitReached);
                }
                else
                {
                    responseModel.Status.Add(ResponseStatus.MultipleAddItemsOnHomepageConfirmation);
                }
            }
            return responseModel;
        }

        /// <summary>
        /// Adds dossiers to home page.
        /// </summary>
        /// <param name="requestData">The add dossiers on home page request.</param>
        ///  <returns>
        /// Returns success.
        /// </returns>
        public string AddDossiersOnHomepage(AddDossierOnHomepageRequest requestData)
        {
            var changeMade = "";
            if (requestData != null && requestData.DossierItems.Count > 0)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, requestData.DossierItems, DossierAuthorizationMode.Access))
                {
                    return ResponseStatus.NoAccess;
                }
                var homepageDossiers = new List<HomepageDossier>();
                foreach (var dossierId in requestData.DossierItems)
                {
                    var homePageDossier = new HomepageDossier
                    {
                        UserId = requestData.UserId,
                        DossierId = dossierId,
                        SubDossierDocId = requestData.SubDossierDocId,
                        IsPinned = requestData.IsPinned,
                        ModifiedDate = requestData.ModifiedDate
                    };
                    homepageDossiers.Add(homePageDossier);
                }
                _dossierWidgetUnitOfWork.HomepageDossierRepository.AddMultipleDossiersOnHomepage(homepageDossiers);
                if (requestData.DossierItems != null)
                {
                    changeMade = requestData.DossierItems.Aggregate(changeMade, (current, dossierId) => current + string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", "<phpdetails><itemtype>", ItemType.Dossier, "</itemtype><itemid>", dossierId, "</itemid></phpdetails>"));
                }
                var applicationUsageLogData = new ApplicationUsageLog
                {
                    EventId = EventType.PhpAddNewItem,
                    UserId = requestData.UserId,
                    CompanyId = requestData.CompanyId,
                    Department = requestData.Department,
                    FunctionArea = requestData.FunctionArea,
                    ChangesMade = changeMade,
                    Timestamp = DateTime.Now,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    LanguageCode = UiCultureCode
                };
                _log.LogApplicationUsage(applicationUsageLogData);
            }
            return ResponseStatus.Success;
        }

        #endregion
    }
}
