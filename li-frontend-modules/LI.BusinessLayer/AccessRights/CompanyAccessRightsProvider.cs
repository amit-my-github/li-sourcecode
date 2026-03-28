using LI.BusinessLayer.AccessCode;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessRights;
using LI.Model.BusinessModel.AccessRights;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Company access rights provider class
    /// </summary>
    public class CompanyAccessRightsProvider : BusinessBase, ICompanyAccessRightsProvider
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly IInternalKnowhowAccessCodeProvider _internalKnowhowAccessCodeProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CompanyAccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="internalKnowhowAccessCodeProvider">The internal knowhow access code provider.</param>
        public CompanyAccessRightsProvider(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, IInternalKnowhowAccessCodeProvider internalKnowhowAccessCodeProvider)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _internalKnowhowAccessCodeProvider = internalKnowhowAccessCodeProvider;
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
        /// <returns>
        /// Returns publishers based on user identifier
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishers(int id)
        {
            var publishersInvoice = new List<AccessRightDetailDTO>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var publishersContract = new List<int>();
            var publishers = GetPublishersRelatedDetails(id);
            if (publishers.HasData("Publisher"))
            {
                var publisherIds = publishers.Tables["Publisher"].AsEnumerable().Select(x => x.Field<int>("PublisherID")).ToList();
                if (publisherIds.HasItem())
                {
                    publishersInvoice = (List<AccessRightDetailDTO>)_accessRightUnitOfWork.AccessRightsDetailRepository.GetPublishersInvoiceByCompany(id, publisherIds);
                }
                publishersContract = (List<int>)_accessRightUnitOfWork.PublisherContractRepository.GetContractByCompany(id);
            }
            return publishers.HasData() ? ConvertToPublisherModel(publishersInvoice, publishers, publishersContract) : new List<AccessRightPublisher>();
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information on publisher identifier
        /// </returns>
        public ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodes(int? id, int companyId, string searchText)
        {
            var accessCodeItems = new List<Model.BusinessModel.AccessRights.AccessCode>();
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var accessCodes = GetAccessCodeRelatedDetails(id, companyId, searchText);
            var subSiteMappings = _accessRightUnitOfWork.SiteAccessCodeMappingRepository.GetSiteAccessCodeMapping();
            IDictionary<int, ICollection<string>> companyInternalKnowHowAccessCodes = null;
            if (_accessRightUnitOfWork.CompanyRepository.GetAccessCodeRelatedSettings(companyId).EnableEnhancedInternalKnowHowAccess)
            {
                companyInternalKnowHowAccessCodes = _internalKnowhowAccessCodeProvider.GetAccessCodesWithSubSite(companyId, null);
            }
            if (accessCodes.HasData("Publisher"))
            {
                var accessCodeIds = accessCodes.Tables["Publisher"].AsEnumerable().Select(x => x.Field<int>("AccessCodeID")).Distinct().ToList();
                foreach (var accessCodeId in accessCodeIds)
                {
                    var publisher = new Model.BusinessModel.AccessRights.AccessCode();
                    var codeId = accessCodeId;
                    publisher.Id = accessCodeId;
                    if (companyInternalKnowHowAccessCodes != null && companyInternalKnowHowAccessCodes.ContainsKey(codeId))
                    {
                        publisher.InternalKnowhowAccessCode = true;
                        publisher.Code = accessCodes.Tables["Publisher"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x.Field<string>("AccessCode")).FirstOrDefault();
                        publisher.SubSites = GetInternalSubSiteAccess(companyInternalKnowHowAccessCodes[codeId], accessCodes.Tables["SiteInformation"]);
                        publisher.HasAccess = true;
                    }
                    else
                    {
                        if (accessCodes.Tables["PublisherContract"].HasRow())
                        {
                            GetContract(publisher, accessCodes.Tables["PublisherContract"], codeId);
                        }
                        GetSources(codeId, publisher, accessCodes);
                        if (accessCodes.HasData("AccessCodes"))
                        {
                            GetCompanyAccess(codeId, publisher, accessCodes);
                        }
                        if (accessCodes.HasData("SiteInformation"))
                        {
                            publisher.SubSites = GetSubSiteAccess(codeId, accessCodes, subSiteMappings);
                        }
                    }

                    accessCodeItems.Add(publisher);
                }
            }
            return accessCodeItems;
        }

        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile
        /// </returns>
        public ICollection<AccessRightProfile> GetProfilesByPublisher(int? id)
        {
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var accessRightProfile = _accessRightUnitOfWork.AccessRightsProfileRepository.GetProfilesByPublisher(id);
            return accessRightProfile != null ? accessRightProfile.Select(item => new AccessRightProfile { Id = item.ID, Name = item.ProfileName }).ToList() : new List<AccessRightProfile>();
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns deviated access codes
        /// </returns>
        public ICollection<string> UserDeviationAccessCodes(ICollection<int> accessCodeIds)
        {
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            if (accessCodeIds != null && accessCodeIds.Count > 0)
            {
                var accessCodes = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCode(accessCodeIds);
                if (accessCodes.HasData())
                {
                    return accessCodes.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).ToList();
                }
            }
            return Enumerable.Empty<string>().ToList();
        }

        /// <summary>
        /// Gets the company access rights data by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns those access code which assigned to particular company
        /// </returns>
        public ICollection<CompanyAccessCode> GetCompanyAccessRightsDataByCompany(int id)
        {
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var companyAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccessRightsDataByCompany(id);
            return companyAccessCodes.HasData() ? (from DataRow item in companyAccessCodes.Tables[0].Rows select new CompanyAccessCode { Id = item.Field<int>("AccessCodeID"), SubSiteId = item.Field<int>("SiteID") }).ToList() : new List<CompanyAccessCode>();
        }

        /// <summary>
        /// Gets the access right profile details.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns profile details
        /// </returns>
        public ICollection<AccessRightProfileDetail> AccessRightProfiles(ICollection<int> profileIds)
        {
            ICollection<AccessRightProfileDetail> profileDetails = null;
            _accessRightUnitOfWork.SetDatabaseConnectionString(Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var profiles = profileIds.HasItem() ? _accessRightUnitOfWork.AccessRightsProfileDetailRepository.AccessRightProfiles(profileIds) : null;
            if (profiles != null && profiles.HasItem())
            {
                profileDetails = AutoMapper.Mapper.Map<List<AccessRightsProfileDetail>, List<AccessRightProfileDetail>>(profiles.ToList());
            }
            return profileDetails;
        }

        /// <summary>
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns contact email address
        /// </returns>
        public string GetContactEmailAddress(int companyId)
        {
            var contactEmailAddress = string.Empty;
            if (companyId > 0)
            {
                contactEmailAddress = _accessRightUnitOfWork.AccessRightsDetailRepository.GetContactEmailAddress(companyId);
            }
            return contactEmailAddress;
        }

        /// <summary>
        /// Gets the publishers related details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set that contain publisher details
        /// </returns>
        private DataSet GetPublishersRelatedDetails(int companyId)
        {
            var publishers = new DataSet { Locale = CultureInfo.InvariantCulture };
            var resultSet = _accessRightUnitOfWork.PublisherRepository.GetPublishersByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "Publisher";
            publishers.Tables.Add(resultSet);

            resultSet = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodesCount(companyId).Tables[0].Copy();
            resultSet.TableName = "AccessCodeCount";
            publishers.Tables.Add(resultSet);

            resultSet = _accessRightUnitOfWork.CompanyAccessRepository.GetMappedAccessCodesCountByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "MappedAccessCodeCount";
            publishers.Tables.Add(resultSet);

            resultSet = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "SiteInformation";
            publishers.Tables.Add(resultSet);

            return publishers;
        }

        /// <summary>
        /// Gets access code related details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns result set that contain access code details
        /// </returns>
        private DataSet GetAccessCodeRelatedDetails(int? id, int companyId, string searchText)
        {
            var accessCodes = new DataSet { Locale = CultureInfo.InvariantCulture };
            var resultSet = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodesByPublisher(id, companyId, searchText).Tables[0].Copy();
            resultSet.TableName = "Publisher";
            accessCodes.Tables.Add(resultSet);

            resultSet = _accessRightUnitOfWork.CompanyAccessRepository.GetAccessCodesByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "AccessCodes";
            accessCodes.Tables.Add(resultSet);

            resultSet = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "SiteInformation";
            accessCodes.Tables.Add(resultSet);

            resultSet = _accessRightUnitOfWork.PublicationTitleContractRepository.GetPublicationTitleContractByCompany(companyId).Tables[0].Copy();
            resultSet.TableName = "PublisherContract";
            accessCodes.Tables.Add(resultSet);

            return accessCodes;
        }

        /// <summary>
        /// Converts to publisher model.
        /// </summary>
        /// <param name="publishersInvoice">The publishers invoice.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="publishersContract">The publishers contract.</param>
        /// <returns>
        /// Returns strongly type list of publishers
        /// </returns>
        private ICollection<AccessRightPublisher> ConvertToPublisherModel(ICollection<AccessRightDetailDTO> publishersInvoice, DataSet publishers, ICollection<int> publishersContract)
        {
            var publisherItems = new List<AccessRightPublisher>();
            var accessCodeCount = 0;
            var mappedAccessCodeCount = 0;
            var ids = new List<int>();
            if (publishers.HasData("Publisher"))
            {
                var kluwerPublisherIds = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.KluwerPublisherIds, SubSiteCode);
                if (!string.IsNullOrWhiteSpace(kluwerPublisherIds))
                {
                    ids = kluwerPublisherIds.Split(',').Select(int.Parse).ToList();
                }
                foreach (DataRow drItem in publishers.Tables["Publisher"].Rows)
                {
                    var id = drItem.Field<int>("PublisherID");
                    var publisher = new AccessRightPublisher { Id = id, Name = drItem.Field<string>("Name"), IsActive = drItem.Field<string>("IsActive") == "Y" };
                    if (publishersContract != null && publishersContract.Count > 0 && publishersContract.Contains(id))
                    {
                        publisher.IsContractDefined = true;
                    }
                    if (publishers.HasData("AccessCodeCount"))
                    {
                        accessCodeCount = publishers.Tables["AccessCodeCount"].AsEnumerable().Where(dr => dr.Field<int>("PublisherID") == id).Select(dr => dr.Field<int>("AccessCount")).FirstOrDefault();
                        publisher.AccessCount = accessCodeCount;
                    }
                    if (publishers.HasData("MappedAccessCodeCount"))
                    {
                        mappedAccessCodeCount = publishers.Tables["MappedAccessCodeCount"].AsEnumerable().Where(dr => dr.Field<int>("PublisherID") == id).Select(dr => dr.Field<int>("AccessCount")).FirstOrDefault();
                    }
                    if (publishers.HasData("SiteInformation"))
                    {
                        publisher.SubSiteCount = publishers.Tables["SiteInformation"].Rows.Count;
                    }
                    publisher.AccessStatus = GetAccessStatus(accessCodeCount, mappedAccessCodeCount);
                    if (string.Equals(publisher.Name, PublisherName.Praktizijnsbibliotheek, StringComparison.OrdinalIgnoreCase))
                    {
                        publisher.IsShowContactEmailAddress = true;
                    }
                    var accessRightsDetails = GetInvoice(id, publishersInvoice);
                    if (accessRightsDetails != null)
                    {
                        publisher.Remark = accessRightsDetails.Remarks;
                        publisher.InvoicingMethod = accessRightsDetails.InvoicingMethod;
                        if (string.Equals(publisher.Name, PublisherName.Praktizijnsbibliotheek, StringComparison.OrdinalIgnoreCase))
                        {
                            publisher.ContactEmailAddress = accessRightsDetails.ContactEmailAddress;
                        }
                    }
                    if (ids.Any())
                    {
                        publisher.IsValidForSyncRights = ids.Contains(id);
                    }
                    publisherItems.Add(publisher);
                }
            }
            return publisherItems;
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
            string status = AccessRightAccessStatus.PartialAccess;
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
        /// Gets the invoice
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="publishersInvoice">The publishers invoice.</param>
        /// <returns>
        /// Returns publisher
        /// </returns>
        private static AccessRightDetailDTO GetInvoice(int id, ICollection<AccessRightDetailDTO> publishersInvoice)
        {
            return publishersInvoice != null && publishersInvoice.Count > 0 ? publishersInvoice.Where(x => x.PublisherID == id).Select(x => x).FirstOrDefault() : null;
        }

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="subSiteMappings">The sub site mappings.</param>
        /// <returns>
        /// Returns sub site list
        /// </returns>
        private static ICollection<SubSiteAccess> GetSubSiteAccess(int codeId, DataSet publisherData, ICollection<SiteAccessCodeMappingDTO> subSiteMappings)
        {
            var subSites = new List<SubSiteAccess>();
            var ids = new List<int>();
            var hasSubSiteAccess = publisherData.Tables["AccessCodes"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x).ToList();
            foreach (DataRow subSiteItem in publisherData.Tables["SiteInformation"].Rows)
            {
                var subSite = new SubSiteAccess { SubSiteCode = subSiteItem.Field<string>("Code"), SubSiteId = subSiteItem.Field<int>("SiteID") };
                if (hasSubSiteAccess.Find(x => x.Field<int>("SiteID") == subSite.SubSiteId && x.Field<bool>("IsExcluded")) != null)
                {
                    ids.Add(subSite.SubSiteId);
                }
                if (subSiteMappings.HasItem())
                {
                    subSite.IsDefault = subSiteMappings.FirstOrDefault(x => x.AccessCodeID == codeId && x.Code == subSite.SubSiteCode) != null;
                }
                if (hasSubSiteAccess.HasItem())
                {
                    subSite.HasAccess = hasSubSiteAccess.Find(x => x.Field<int>("SiteID") == subSite.SubSiteId) != null;
                    subSite.IsExclude = hasSubSiteAccess.Exists(y => y.Field<bool>("IsExcluded")) && hasSubSiteAccess.Exists(x => x.Field<int>("SiteID") == subSite.SubSiteId);
                }
                subSites.Add(subSite);
            }
            if (ids.HasItem())
            {
                foreach (var item in subSites.Where(item => !ids.Contains(item.SubSiteId)))
                {
                    item.IsDefault = false;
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
            var sources = new List<AccessRightSource>();
            var sourceInfo = publisherData.Tables["Publisher"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x).ToArray();
            if (sourceInfo.Length > 0)
            {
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
        /// Gets the company access.
        /// </summary>
        /// <param name="codeId">The code identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="publisherData">The publisher data.</param>
        private static void GetCompanyAccess(int codeId, Model.BusinessModel.AccessRights.AccessCode publisher, DataSet publisherData)
        {
            var companyAccess = publisherData.Tables["AccessCodes"].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == codeId).Select(x => x).FirstOrDefault();
            if (companyAccess != null)
            {
                publisher.HasAccessToAll = companyAccess.Field<bool>("IsAccessToAllUsers");
                publisher.IsExcluded = companyAccess.Field<bool>("IsExcluded");
                publisher.HasAccess = !publisher.IsExcluded;
            }
        }

        /// <summary>
        /// Gets the contract.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="publicationTitleContract">The publisher data.</param>
        /// <param name="accesCodeId">The acces code identifier.</param>
        private static void GetContract(Model.BusinessModel.AccessRights.AccessCode publisher, DataTable publicationTitleContract, int accesCodeId)
        {
            var contract = publicationTitleContract.AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == accesCodeId).Select(x => x).FirstOrDefault();
            if (contract != null)
            {
                publisher.ContractStartDate = contract.Field<DateTime?>("StartDate");
                publisher.ContractEndDate = contract.Field<DateTime?>("EndDate");
            }
        }

        /// <summary>
        /// Gets the internal sub site access.
        /// </summary>
        /// <param name="internalAccessCode">The internal access code.</param>
        /// <param name="subSiteAccess">The sub site access.</param>
        /// <returns>
        /// Returns sub site list
        /// </returns>
        private static ICollection<SubSiteAccess> GetInternalSubSiteAccess(ICollection<string> internalAccessCode, DataTable subSiteAccess)
        {
            var subSites = new List<SubSiteAccess>();
            if (internalAccessCode.HasItem() && subSiteAccess.HasRow())
            {
                foreach (string siteAccess in internalAccessCode)
                {
                    if (siteAccess == InternalKnowhowAccessAllowType.All)
                    {
                        subSites.AddRange(from DataRow subSite in subSiteAccess.Rows select new SubSiteAccess { IsDefault = true, HasAccess = true, SubSiteCode = subSite.Field<string>("Code"), SubSiteId = subSite.Field<int>("SiteID") });
                    }
                    else
                    {
                        var access = siteAccess;
                        var subSite = subSiteAccess.AsEnumerable().Where(x => x.Field<string>("Code") == access).Select(x => x).FirstOrDefault();
                        if (subSite != null)
                        {
                            var site = new SubSiteAccess { IsDefault = true, HasAccess = true, SubSiteCode = subSite.Field<string>("Code"), SubSiteId = subSite.Field<int>("SiteID") };
                            subSites.Add(site);
                        }
                    }
                }
            }
            return subSites;
        }

        #endregion
    }
}