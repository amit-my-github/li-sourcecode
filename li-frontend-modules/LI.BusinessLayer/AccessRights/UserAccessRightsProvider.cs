using LI.BusinessLayer.AccessCode;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AccessRights;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.AccessRights;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// User access rights provider class
    /// </summary>
    public class UserAccessRightsProvider : BusinessBase, IUserAccessRightsProvider
    {
        #region Member variables

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly IInternalKnowhowAccessCodeProvider _internalKnowhowAccessCodeProvider;

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the UserAccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="internalKnowhowAccessCodeProvider">The internal knowhow access code provider.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        public UserAccessRightsProvider(string subSiteCode, IInternalKnowhowAccessCodeProvider internalKnowhowAccessCodeProvider, IAccessRightUnitOfWork accessRightUnitOfWork)
        {
            _internalKnowhowAccessCodeProvider = internalKnowhowAccessCodeProvider;
            _accessRightUnitOfWork = accessRightUnitOfWork;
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
            _internalKnowhowAccessCodeProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _internalKnowhowAccessCodeProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publishers based on user and company identifier
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishers(int id, int companyId)
        {
            var publishersInvoice = new List<AccessRightDetailDTO>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var publishers = GetPublishersRelatedDetails(id, companyId);
            if (publishers.Tables["Publisher"].HasRow())
            {
                var publisherIds = publishers.Tables["Publisher"].AsEnumerable().Where(x => x.Field<int>("PublisherID") != 0).Select(x => x.Field<int>("PublisherID")).ToList();
                if (publisherIds.HasItem())
                {
                    publishersInvoice = (List<AccessRightDetailDTO>)_accessRightUnitOfWork.AccessRightsDetailRepository.GetPublishersInvoiceByUser(id, companyId, publisherIds);
                }
            }
            return publishers.HasData() ? ConvertToPublisherModel(publishersInvoice, publishers) : new List<AccessRightPublisher>();
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information on publisher identifier
        /// </returns>
        public ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodes(int? id, int userId, int companyId, string searchText)
        {
            var accessCodeItems = new List<Model.BusinessModel.AccessRights.AccessCode>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            ICollection<int> internalAccessCodes = null;
            IDictionary<int, ICollection<string>> companyInternalKnowHowAccessCodes = null;
            IDictionary<int, ICollection<string>> userIntenalKnowHowAccessCodes = null;
            ICollection<int> intenalKnowhowAccessCodeIds = null;
            if (_accessRightUnitOfWork.CompanyRepository.GetAccessCodeRelatedSettings(companyId).EnableEnhancedInternalKnowHowAccess)
            {
                GetInternalKnowHowAccessCodes(companyId, userId, out internalAccessCodes, out companyInternalKnowHowAccessCodes, out userIntenalKnowHowAccessCodes, out intenalKnowhowAccessCodeIds);
            }
            var accessCodes = GetAccessCodeRelatedDetails(internalAccessCodes, id, companyId, userId, searchText);
            if (companyInternalKnowHowAccessCodes != null && companyInternalKnowHowAccessCodes.HasItem())
            {
                AddInternalAccessCode(accessCodes, companyInternalKnowHowAccessCodes);
            }
            if (accessCodes.HasData("Publisher"))
            {
                var accessCodeIds = accessCodes.Tables["Publisher"].AsEnumerable().Select(x => x.Field<int>("AccessCodeID")).Distinct().ToList();
                var subSiteMappings = _accessRightUnitOfWork.SiteAccessCodeMappingRepository.GetSiteAccessCodeMapping();
                foreach (var accessCodeId in accessCodeIds)
                {
                    var publisher = new Model.BusinessModel.AccessRights.AccessCode();
                    var codeId = accessCodeId;
                    publisher.Id = accessCodeId;
                    if (intenalKnowhowAccessCodeIds != null && intenalKnowhowAccessCodeIds.Count > 0 && intenalKnowhowAccessCodeIds.Contains(accessCodeId))
                    {
                        publisher.InternalKnowhowAccessCode = true;
                        if (userIntenalKnowHowAccessCodes != null && userIntenalKnowHowAccessCodes.ContainsKey(accessCodeId))
                        {
                            publisher.HasAccess = true;
                        }
                    }
                    else
                    {
                        GetUserAccess(codeId, publisher, accessCodes.Tables["AccessCodes"]);
                    }
                    GetSources(codeId, publisher, accessCodes);
                    if (accessCodes.HasData("SiteInformation"))
                    {
                        publisher.SubSites = GetSubSiteAccess(codeId, accessCodes, userIntenalKnowHowAccessCodes, subSiteMappings);
                    }
                    accessCodeItems.Add(publisher);
                }
            }
            return accessCodeItems.HasItem() ? accessCodeItems : new List<Model.BusinessModel.AccessRights.AccessCode>();
        }

        /// <summary>
        /// Collects the publishers details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set that contain publisher details
        /// </returns>
        private DataSet GetPublishersRelatedDetails(int id, int companyId)
        {
            var publishers = new DataSet { Locale = CultureInfo.InvariantCulture };
            var resultSet = _accessRightUnitOfWork.PublisherRepository.GetPublishers(companyId).Tables[0].Copy();
            resultSet.TableName = "Publisher";
            publishers.Tables.Add(resultSet);
            resultSet = _accessRightUnitOfWork.CompanyAccessRepository.GetMappedAccessCodesCountByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "AccessCodeCount";
            publishers.Tables.Add(resultSet);
            resultSet = _accessRightUnitOfWork.CompanyAccessRepository.GetMappedAccessCodesCountByUser(id, companyId).Tables[0].Copy();
            resultSet.TableName = "MappedAccessCodeCount";
            publishers.Tables.Add(resultSet);
            resultSet = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "SiteInformation";
            publishers.Tables.Add(resultSet);
            return publishers;
        }

        /// <summary>
        /// Converts to publisher model.
        /// </summary>
        /// <param name="publishersInvoice">The publishers invoice.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns strongly type list of publishers
        /// </returns>
        private static ICollection<AccessRightPublisher> ConvertToPublisherModel(List<AccessRightDetailDTO> publishersInvoice, DataSet publishers)
        {
            var publisherItem = new List<AccessRightPublisher>();
            var accessCodeCount = 0;
            var mappedAccessCodeCount = 0;
            if (publishers.Tables["Publisher"].HasRow())
            {
                foreach (DataRow drItem in publishers.Tables[0].Rows)
                {
                    var id = drItem.Field<int>("PublisherID");
                    var publisher = new AccessRightPublisher { Id = id, Name = drItem.Field<string>("Name"), IsActive = drItem.Field<string>("IsActive") == "Y" };
                    if (publishers.HasData("AccessCodeCount"))
                    {
                        accessCodeCount = publishers.Tables["AccessCodeCount"].AsEnumerable().Where(dr => dr.Field<int>("PublisherID") == id).Select(dr => dr.Field<int>("AccessCount")).FirstOrDefault();
                    }
                    if (publishers.HasData("MappedAccessCodeCount"))
                    {
                        mappedAccessCodeCount = publishers.Tables["MappedAccessCodeCount"].AsEnumerable().Where(dr => dr.Field<int>("PublisherID") == id).Select(dr => dr.Field<int>("AccessCount")).FirstOrDefault();
                        publisher.AccessCount = mappedAccessCodeCount;
                    }
                    if (publishers.HasData("SiteInformation"))
                    {
                        publisher.SubSiteCount = publishers.Tables["SiteInformation"].Rows.Count;
                    }
                    publisher.AccessStatus = GetAccessStatus(accessCodeCount, mappedAccessCodeCount);
                    var accessRightsDetails = GetInvoice(id, publishersInvoice);
                    if (accessRightsDetails != null)
                    {
                        publisher.Remark = accessRightsDetails.Remarks;
                    }
                    publisherItem.Add(publisher);
                }
            }
            return publisherItem;
        }

        /// <summary>
        /// Gets the access status.
        /// </summary>
        /// <param name="accessCodeCount">The access code count.</param>
        /// <param name="mappedAccessCodeCount">The mapped access code count.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private static string GetAccessStatus(int accessCodeCount, int mappedAccessCodeCount)
        {
            var status = AccessRightAccessStatus.PartialAccess;
            if (mappedAccessCodeCount == 0)
            {
                status = AccessRightAccessStatus.NoAccess;
            }
            else if (accessCodeCount == mappedAccessCodeCount)
            {
                status = AccessRightAccessStatus.AllAccess;
            }
            return status;
        }

        /// <summary>
        /// Gets the invoice.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="publishersInvoice">The publishers invoice.</param>
        /// <returns>
        /// Returns Access right detail DTO
        /// </returns>
        private static AccessRightDetailDTO GetInvoice(int id, ICollection<AccessRightDetailDTO> publishersInvoice)
        {
            return publishersInvoice.HasItem() ? publishersInvoice.Where(x => x.PublisherID == id).Select(x => x).FirstOrDefault() : null;
        }

        /// <summary>
        /// Collects the access code details.
        /// </summary>
        /// <param name="internalAccessCodes">The internal access codes.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns result set that contain access code details
        /// </returns>
        private DataSet GetAccessCodeRelatedDetails(ICollection<int> internalAccessCodes, int? id, int companyId, int userId, string searchText)
        {
            var accessCodes = new DataSet { Locale = CultureInfo.InvariantCulture };
            var mappedAccessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodesByPublisher(id, companyId, searchText, internalAccessCodes).Tables[0].DefaultView.ToTable(true);
            mappedAccessCodes.TableName = "Publisher";
            accessCodes.Tables.Add(mappedAccessCodes);
            var userAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetAccessCodesByUser(userId, companyId).Tables[0].Copy();
            userAccessCodes.TableName = "AccessCodes";
            accessCodes.Tables.Add(userAccessCodes);
            var siteInformation = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId).Tables[0].Copy();
            siteInformation.TableName = "SiteInformation";
            accessCodes.Tables.Add(siteInformation);
            var companyAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccessRightsDataByCompany(companyId).Tables[0].Copy();
            companyAccessCodes.TableName = "CompanyAccessCode";
            accessCodes.Tables.Add(companyAccessCodes);
            var userLevelAccessCodes = _accessRightUnitOfWork.UserAccessRepository.GetUserAccessCodesByUser(companyId).Tables[0].Copy();
            userLevelAccessCodes.TableName = "UserAccessCode";
            accessCodes.Tables.Add(userLevelAccessCodes);
            return accessCodes;
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="accessCodeData">The publisher data.</param>
        /// <param name="intenalKnowhowAccessCodesDetails">The intenal knowhow access codes details.</param>
        /// <param name="subSiteMappings">The sub site mappings.</param>
        /// <returns>
        /// Returns sub site list
        /// </returns>
        private static ICollection<SubSiteAccess> GetSubSiteAccess(int codeId, DataSet accessCodeData, IDictionary<int, ICollection<string>> intenalKnowhowAccessCodesDetails, ICollection<SiteAccessCodeMappingDTO> subSiteMappings)
        {
            var subSites = new List<SubSiteAccess>();
            var subSiteAccess = accessCodeData.Tables["CompanyAccessCode"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x).ToList();
            if (subSiteAccess.HasItem())
            {
                foreach (DataRow item in subSiteAccess)
                {
                    var subSite = GetSiteAccess(accessCodeData, item, intenalKnowhowAccessCodesDetails, subSiteMappings, codeId);
                    if (subSite != null)
                    {
                        subSites.Add(subSite);
                    }
                }
            }
            return subSites;
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="publisherData">The publisher data.</param>
        private static void GetSources(int codeId, Model.BusinessModel.AccessRights.AccessCode publisher, DataSet publisherData)
        {
            var sourceInfo = publisherData.Tables["Publisher"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x).ToArray();
            if (sourceInfo.Length > 0)
            {
                var sources = new List<AccessRightSource>();
                foreach (var item in sourceInfo)
                {
                    var source = new AccessRightSource { Description = item.Field<string>("Description"), DisplayCode = item.Field<string>("Displaycode"), IsActive = item.Field<string>("Status") == "Y", Name = item.Field<string>("Name") };
                    sources.Add(source);
                }
                publisher.Code = sourceInfo[0].Field<string>("AccessCode");
                publisher.Sources = sources;
            }
        }

        /// <summary>
        /// Gets the user access.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="accessCode">The publisher data.</param>
        private static void GetUserAccess(int codeId, Model.BusinessModel.AccessRights.AccessCode publisher, DataTable accessCode)
        {
            var hasAccess = accessCode.AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x.Field<bool>("HasAccess")).ToList();
            if (hasAccess.HasItem())
            {
                publisher.HasAccess = hasAccess.Exists(x => x);
            }
        }

        /// <summary>
        /// Gets the site access.
        /// </summary>
        /// <param name="accessCodeData">The access code data.</param>
        /// <param name="item">The item.</param>
        /// <param name="intenalKnowhowAccessCodesDetails">The intenal knowhow access codes details.</param>
        /// <param name="subSiteMappings">The sub site mappings.</param>
        /// <param name="codeId">The code identifier.</param>
        /// <returns>
        /// Returns Sub site access
        /// </returns>
        private static SubSiteAccess GetSiteAccess(DataSet accessCodeData, DataRow item, IDictionary<int, ICollection<string>> intenalKnowhowAccessCodesDetails, ICollection<SiteAccessCodeMappingDTO> subSiteMappings, int codeId)
        {
            var subSiteAccessItem = item;
            var subSiteAccess = accessCodeData.Tables["SiteInformation"].AsEnumerable().Where(x => x.Field<int>("SiteID") == subSiteAccessItem.Field<int>("SiteID")).Select(x => x).FirstOrDefault();
            SubSiteAccess subSite = null;
            if (subSiteAccess != null)
            {
                subSite = new SubSiteAccess();
                var subSiteInfo = subSiteAccess;
                subSite.SubSiteId = subSiteInfo.Field<int>("SiteID");
                subSite.SubSiteCode = subSiteInfo.Field<string>("Code");
                subSite.HasAccess = intenalKnowhowAccessCodesDetails.HasItem() && intenalKnowhowAccessCodesDetails.ContainsKey(codeId) ? HasInternalKnowhowAccess(intenalKnowhowAccessCodesDetails, codeId, subSite.SubSiteCode) : HasSubSiteAccess(accessCodeData, subSiteAccessItem.Field<int>("SiteID"), codeId);
                if (subSiteMappings.HasItem())
                {
                    var subSiteMapping = subSiteMappings.FirstOrDefault(x => x.AccessCodeID == codeId && x.Code == subSiteInfo.Field<string>("Code"));
                    if (subSiteMapping != null)
                    {
                        subSite.IsDefault = true;
                    }
                }

            }
            return subSite;
        }

        /// <summary>
        /// add internal access code.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="internalAccessCodes">The internal access codes details.</param>
        private static void AddInternalAccessCode(DataSet accessCodes, IDictionary<int, ICollection<string>> internalAccessCodes)
        {
            if (internalAccessCodes != null && internalAccessCodes.HasItem())
            {
                foreach (var internalAccessCode in internalAccessCodes)
                {
                    if (internalAccessCode.Value.HasItem())
                    {
                        foreach (string subSiteCode in internalAccessCode.Value)
                        {
                            DataRow[] subSites;
                            if (subSiteCode == InternalKnowhowAccessAllowType.All)
                            {
                                subSites = accessCodes.Tables["SiteInformation"].AsEnumerable().Select(x => x).ToArray();
                            }
                            else
                            {
                                var site = subSiteCode;
                                subSites = accessCodes.Tables["SiteInformation"].AsEnumerable().Where(x => x.Field<string>("Code") == site).Select(x => x).ToArray();
                            }
                            if (subSites.HasItem())
                            {
                                foreach (var subSite in subSites)
                                {
                                    var internalAccessCodeItem = internalAccessCode;
                                    var subSiteItem = subSite;
                                    var tempCompanyAccessCodes = accessCodes.Tables["CompanyAccessCode"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == internalAccessCodeItem.Key && x.Field<int>("SiteID") == subSiteItem.Field<int>("SiteID")).Select(x => x).ToArray();
                                    if (!tempCompanyAccessCodes.HasItem())
                                    {
                                        var newRow = accessCodes.Tables["CompanyAccessCode"].NewRow();
                                        newRow["AccessCodeID"] = internalAccessCodeItem.Key;
                                        newRow["SiteID"] = subSite.Field<int>("SiteID");
                                        accessCodes.Tables["CompanyAccessCode"].Rows.Add(newRow);
                                    }
                                }
                            }
                        }
                    }
                }
                accessCodes.Tables["CompanyAccessCode"].AcceptChanges();
            }
        }

        /// <summary>
        /// Gets the internal know how access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="internalAccessCodes">The internal access codes.</param>
        /// <param name="companyInternalKnowHowAccessCodes">The internal access codes details.</param>
        /// <param name="userIntenalKnowHowAccessCodes">The intenal knowhow access codes details.</param>
        /// <param name="intenalKnowhowAccessCodeIds">The intenal knowhow access code ids.</param>
        private void GetInternalKnowHowAccessCodes(int companyId, int userId, out ICollection<int> internalAccessCodes, out IDictionary<int, ICollection<string>> companyInternalKnowHowAccessCodes, out IDictionary<int, ICollection<string>> userIntenalKnowHowAccessCodes, out ICollection<int> intenalKnowhowAccessCodeIds)
        {
            internalAccessCodes = new Collection<int>();
            intenalKnowhowAccessCodeIds = new Collection<int>();
            var intenalAccessCodeIds = _internalKnowhowAccessCodeProvider.GetAccessCodes(companyId, null, true);
            if (intenalAccessCodeIds.HasItem())
            {
                var internalCodes = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodeIds(intenalAccessCodeIds);
                if (internalCodes.HasData())
                {
                    intenalKnowhowAccessCodeIds = internalCodes.Tables[0].AsEnumerable().Select(x => x.Field<int>("AccessCodeID")).ToList();
                }
            }
            userIntenalKnowHowAccessCodes = _internalKnowhowAccessCodeProvider.GetAccessCodesWithSubSite(companyId, userId);
            companyInternalKnowHowAccessCodes = _internalKnowhowAccessCodeProvider.GetAccessCodesWithSubSite(companyId, null);
            if (companyInternalKnowHowAccessCodes.HasItem())
            {
                internalAccessCodes = companyInternalKnowHowAccessCodes.Select(x => x.Key).ToList();
            }
        }

        /// <summary>
        /// Determines whether subsite has internal knowhow access or not.
        /// </summary>
        /// <param name="intenalKnowhowAccessCodesDetails">The intenal knowhow access codes details.</param>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="subSite">The sub site.</param>
        /// <returns>Return true when subSite has internal knowhow access  </returns>
        private static bool HasInternalKnowhowAccess(IDictionary<int, ICollection<string>> intenalKnowhowAccessCodesDetails, int codeId, string subSite)
        {
            var internalAccess = false;
            if (intenalKnowhowAccessCodesDetails.HasItem() && intenalKnowhowAccessCodesDetails.ContainsKey(codeId))
            {
                var subSites = intenalKnowhowAccessCodesDetails[codeId];
                if (subSites.Any(x => x.Contains(InternalKnowhowAccessAllowType.All) || x.Contains(subSite)))
                {
                    internalAccess = true;
                }
            }
            return internalAccess;
        }

        /// <summary>
        /// Determines whether subsite has access or not..
        /// </summary>
        /// <param name="accessCodeData">The access code data.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="codeId">The code identifier.</param>
        /// <returns>Return true when subSite has access</returns>
        private static bool HasSubSiteAccess(DataSet accessCodeData, int subSiteId, int codeId)
        {
            var hasAccess = false;
            var userAccessCodes = accessCodeData.Tables["UserAccessCode"].AsEnumerable().Where(x => x.Field<int>("SiteID") == subSiteId && x.Field<int>("AccessCodeID") == codeId).Select(x => x).FirstOrDefault();
            if (userAccessCodes != null)
            {
                hasAccess = userAccessCodes.Field<bool>("IsAccess");
            }
            else
            {
                var companyAccessCode = accessCodeData.Tables["AccessCodes"].AsEnumerable().Where(x => x["SiteID"] != DBNull.Value && x.Field<int>("AccessCodeID") == codeId && x.Field<int>("SiteID") == subSiteId).Select(x => x).FirstOrDefault();
                if (companyAccessCode != null)
                {
                    hasAccess = companyAccessCode.Field<bool>("HasAccess");
                }
            }
            return hasAccess;
        }

        #endregion
    }
}