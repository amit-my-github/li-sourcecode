using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template dossier manager class
    /// </summary>
    public class HomepageTemplateDossierManager : BusinessBase, IHomepageTemplateDossierManager
    {
        #region Member variables

        /// <summary>
        /// Homepage template dossier repository
        /// </summary>
        private readonly IHomepageTemplateDossierRepository _homepageTemplateDossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateDossierManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateDossierRepository">The homepage template dossier repository.</param>
        public HomepageTemplateDossierManager(string subSiteCode, IHomepageTemplateDossierRepository homepageTemplateDossierRepository)
        {
            _homepageTemplateDossierRepository = homepageTemplateDossierRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add to homepage template dossier status
        /// </returns>
        public string AddHomepageTemplateDossier(AddHomepageTemplateDossierRequest requestData)
        {
            string response;
            if (requestData == null)
            {
                return ResponseStatus.NoAccess; 
            }
            var dossierIdList = new List<long> { requestData.DossierId };
            _homepageTemplateDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierCount = _homepageTemplateDossierRepository.GetAddToDossiersCount(dossierIdList, requestData.CompanyId);
            if (dossierCount == dossierIdList.Count)
            {
                if (IsMaxLimitToAddDossierOnHomepageTemplateReached(requestData.HomepageTemplateId))
                {
                    response = ResponseStatus.MaxLimitReached;
                }
                else
                {
                    var homepageTemplateDossierRequest = new HomepageTemplateDossier { HomepageTemplateId = requestData.HomepageTemplateId, DossierId = requestData.DossierId, SubDossierDocId = requestData.SubDossierDocumentId };
                    var isDossierAlreadyAdded = _homepageTemplateDossierRepository.IsDossierAlreadyAdded(homepageTemplateDossierRequest);
                    if (!isDossierAlreadyAdded)
                    {
                        _homepageTemplateDossierRepository.AddHomepageTemplateDossier(homepageTemplateDossierRequest);
                        response = ResponseStatus.Success;
                    }
                    else
                    {
                        response = ResponseStatus.AlreadyExist;
                    }
                }
            }
            else
            {
                response = ResponseStatus.NoAccess;
            }
            return response;
        }

        /// <summary>
        /// Deletes the homepage template dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        public string DeleteHomepageTemplateDossier(DeleteHomepageTemplateDossierRequest requestData)
        {
            string response;
            if (requestData == null)
            {
                return ResponseStatus.NoAccess;
            }
            var homepageTemplateDossierIdList = new List<long> { requestData.DossierId };
            _homepageTemplateDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierCount = _homepageTemplateDossierRepository.GetDeleteDossierCountCheck(homepageTemplateDossierIdList, requestData.CompanyId, requestData.HomepageTemplateDossierId);
            if (dossierCount == homepageTemplateDossierIdList.Count)
            {
                _homepageTemplateDossierRepository.DeleteHomepageTemplateDossier(requestData.HomepageTemplateDossierId);
                response = ResponseStatus.Success;
            }
            else
            {
                response = ResponseStatus.NoAccess;
            }
            return response;
        }

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template dossier list
        /// </returns>
        public ICollection<HomepageTemplateDossierListResponse> GetHomepageTemplateDossierList(int homepageTemplateId, int companyId)
        {
            _homepageTemplateDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            ICollection<HomepageTemplateDossierListResponse> response = null;
            var dossierItems = _homepageTemplateDossierRepository.GetHomepageTemplateDossierList(homepageTemplateId, companyId);
            if (dossierItems.HasData())
            {
                response = CreateHomepageTemplateDossierListResponse(dossierItems);
            }
            return response;
        }

        /// <summary>
        /// Gets the add to homepage template dossier list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return dossier list to add on Homepage template
        /// </returns>
        public AddDossierToHomepageResponse GetAddToHomepageTemplateDossierList(AddToHomepageTemplateDossierRequest request)
        {
            var response = new AddDossierToHomepageResponse();
            if (request == null)
            {
                return null;
            }
            _homepageTemplateDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (IsMaxLimitToAddDossierOnHomepageTemplateReached(request.HomepageTemplateId))
            {
                response.Status = ResponseStatus.MaxLimitReached;
            }
            else
            {
                var isCompanyAdmin = UserRoleManagement.IsAccessible(request.UserRoles, new List<string> { UserRole.CompanyAdministrator }, null);
                var dtoRequest = new HomepageTemplateDossierDTO
                    {
                        UserId = request.UserId,
                        CompanyId = request.CompanyId,
                        HomepageTemplateId = request.HomepageTemplateId,
                        IsCompanyAdmin = isCompanyAdmin
                    };
                var dossierItems = _homepageTemplateDossierRepository.GetAddToHomepageTemplateDossierList(dtoRequest);
                response.Status = ResponseStatus.Success;
                if (dossierItems.HasData())
                {
                    response.AddToHomepageDossierListResponse.AddRange(CreateAddToHomepageDossierListResponse(dossierItems));
                }
            }
            return response;
        }

        /// <summary>
        /// Creates the homepage template dossier list response.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns list of homepage template dossier 
        /// </returns>
        private static ICollection<HomepageTemplateDossierListResponse> CreateHomepageTemplateDossierListResponse(DataSet dossierList)
        {
            var response = new List<HomepageTemplateDossierListResponse>();
            foreach (DataRow item in dossierList.Tables[0].Rows)
            {
                var value = new HomepageTemplateDossierListResponse
                {
                    HomepageTemplateDossierId = Convert.ToInt32(item["HomePageTemplateDossierId"], CultureInfo.InvariantCulture),
                    DossierId = Convert.ToInt64(item["DossierId"], CultureInfo.InvariantCulture),
                    Name = item["Name"].ToString(),
                    DossierDocId = (item["SubDossierDocId"] != DBNull.Value) ? Convert.ToInt64(item["SubDossierDocId"], CultureInfo.InvariantCulture) : 0
                };
                response.Add(value);
            }
            return response;
        }

        /// <summary>
        /// Creates the add to homepage template dossier list response.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns list of add dossiers to homepage template 
        /// </returns>
        private ICollection<AddToHomepageDossierListResponse> CreateAddToHomepageDossierListResponse(DataSet dossierList)
        {
            var dossiers = SetAddDossierToHomepageTemplateStructure(dossierList);
            var response = FillAddToHomepageDossierListResponse(dossiers);
            return response;
        }

        /// <summary>
        /// Removes the already added sub dossiers.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns modified dossier list
        /// </returns>
        private static DataSet RemoveAlreadyAddedSubDossiers(DataSet dossierList)
        {
            var dossiers = dossierList;
            if (dossierList != null && dossierList.Tables.Count > 1 && dossierList.Tables[0] != null && dossierList.Tables[0].Rows.Count > 0 && dossierList.Tables[1].Rows.Count > 0)
            {
                var header = dossiers.Tables[1];
                header.Columns.Add("parentId", typeof(int));
                long? dossierId = null;
                int? level = null;
                foreach (DataRow item in dossiers.Tables[1].Rows)
                {
                    if (item["HomepageTemplateDossierId"] != DBNull.Value && Convert.ToInt32(item["HomepageTemplateDossierId"], CultureInfo.InvariantCulture) > 0)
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
                dossiers.AcceptChanges();
            }
            return dossiers;
        }

        /// <summary>
        /// Sets the add dossier to homepage template structure.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns dossier structure
        /// </returns>
        private static DataSet SetAddDossierToHomepageTemplateStructure(DataSet dossierList)
        {
            var dossiers = dossierList;
            var stackList = new Stack<Tuple<string, string>>();
            var lastLevel = 0;
            var dossierListCount = dossierList.Tables[0] != null ? dossierList.Tables[0].Rows.Count : 0;
            if (dossierListCount > 0)
            {
                dossiers = RemoveAlreadyAddedSubDossiers(dossiers);
                if (dossierList.Tables.Count > 1 && dossierList.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow item in dossiers.Tables[1].Rows)
                    {
                        if (Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture) == 1)
                        {
                            item["parentId"] = DBNull.Value;
                            stackList.Clear();
                            stackList.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                            lastLevel = 1;
                        }
                        else
                        {
                            if (lastLevel < Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture))
                            {
                                item["parentId"] = stackList.Peek().Item2;
                                stackList.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                                lastLevel = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                            }
                            else if (lastLevel > Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture))
                            {
                                while (stackList.Count >= Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture))
                                {
                                    stackList.Pop();
                                }
                                item["parentId"] = stackList.Peek().Item2;
                                stackList.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                                lastLevel = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                stackList.Pop();
                                item["parentId"] = stackList.Peek().Item2;
                                lastLevel = Convert.ToInt32(item["Level"], CultureInfo.InvariantCulture);
                                stackList.Push(Tuple.Create(item["Level"].ToString(), item["DossierDocId"].ToString()));
                            }
                        }
                    }
                }
            }
            return dossiers;
        }

        /// <summary>
        /// Fills the add to homepage template dossier list response.
        /// </summary>
        /// <param name="dossierList">The dossier list.</param>
        /// <returns>
        /// Returns list of add dossiers to homepage template 
        /// </returns>
        private ICollection<AddToHomepageDossierListResponse> FillAddToHomepageDossierListResponse(DataSet dossierList)
        {
            var homepageTemplateDossierList = new List<AddToHomepageDossierListResponse>();
            foreach (DataRow row in dossierList.Tables[0].Rows)
            {
                var dossier = new AddToHomepageDossierListResponse { DossierId = Convert.ToInt64(row["DossierId"], CultureInfo.InvariantCulture), Name = row["Name"].ToString() };
                if (dossierList.Tables.Count > 1 && dossierList.Tables[1].Rows.Count > 0)
                {
                    var subDossierList = dossierList.Tables[1].Rows.Cast<DataRow>().Where(item => Convert.ToInt64(item["DossierId"], CultureInfo.InvariantCulture) == Convert.ToInt64(row["DossierId"], CultureInfo.InvariantCulture) && Convert.ToInt64(item["Level"], CultureInfo.InvariantCulture) == 1).ToList();
                    if (subDossierList.Count > 0)
                    {
                        foreach (var innerDossier in subDossierList)
                        {
                            var subDossier = new AddToHomepageDossierListResponse
                                {
                                    DossierDocId = Convert.ToInt64(innerDossier["DossierDocId"], CultureInfo.InvariantCulture),
                                    SubDossierId = Convert.ToInt64(innerDossier["DossierHeaderId"], CultureInfo.InvariantCulture),
                                    Name = innerDossier["DossierHeaderName"].ToString(),
                                    DossierId = dossier.DossierId
                                };
                            FillAddToHomepageTemplateSubDossierList(Convert.ToInt64(innerDossier["DossierDocId"], CultureInfo.InvariantCulture), subDossier, dossierList, dossier.DossierId);
                            dossier.HomepageDossierList.Add(subDossier);
                        }
                    }
                }
                homepageTemplateDossierList.Add(dossier);
            }
            return homepageTemplateDossierList;
        }

        /// <summary>
        /// Fills the add to homepage template sub dossier list.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <param name="subdossier">The sub dossier.</param>
        /// <param name="subDossierData">The sub dossier data.</param>
        /// <param name="parentDossierId">The parent dossier identifier.</param>
        private void FillAddToHomepageTemplateSubDossierList(long? dossierDocId, AddToHomepageDossierListResponse subdossier, DataSet subDossierData, long parentDossierId)
        {
            var subDossierList = subDossierData.Tables[1].Rows.Cast<DataRow>().Where(item => !Convert.IsDBNull(item["parentId"]) && Convert.ToInt32(item["parentId"], CultureInfo.InvariantCulture) == dossierDocId).Select(row => new AddToHomepageDossierListResponse
            {
                DossierDocId = Convert.ToInt64(row["DossierDocId"], CultureInfo.InvariantCulture),
                Name = row["DossierHeaderName"].ToString(),
                SubDossierId = Convert.ToInt64(row["DossierHeaderId"], CultureInfo.InvariantCulture)
            }).ToList();
            foreach (var response in subDossierList)
            {
                var addToHomepageDossierListResponse = new AddToHomepageDossierListResponse
                {
                    Name = response.Name,
                    DossierDocId = response.DossierDocId,
                    DossierId = parentDossierId,
                    SubDossierId = response.SubDossierId
                };
                FillAddToHomepageTemplateSubDossierList(response.DossierDocId, addToHomepageDossierListResponse, subDossierData, parentDossierId);
                subdossier.HomepageDossierList.Add(addToHomepageDossierListResponse);
            }
        }

        /// <summary>
        /// Determines whether is maximum limit to add dossier on homepage template reached.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns></returns>
        private bool IsMaxLimitToAddDossierOnHomepageTemplateReached(int homepageTemplateId)
        {
            var status = false;
            _homepageTemplateDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var addedDossiersCount = _homepageTemplateDossierRepository.GetDossiersCountAddedOnHomepageTemplate(homepageTemplateId);
            if (addedDossiersCount >= ConfigurationParameter.MaxPinnedDossiersOnHomepage)
            {
                status = true;
            }
            return status;
        }

        #endregion
    }
}
