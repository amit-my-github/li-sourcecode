using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;
namespace LI.BusinessLayer.Company
{
	/// <summary>
	/// Company management class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	public class CompanyManagement : BusinessBase, ICompanyManagement
	{
		#region Member variables

		/// <summary>
		/// The company unit of work
		/// </summary>
		private readonly ICompanyUnitOfWork _companyUnitOfWork;

		/// <summary>
		/// The custom filter adjustment
		/// </summary>
		private readonly ICustomFilterAdjustment _customFilterAdjustment;

		/// <summary>
		/// The self service email suffix
		/// </summary>
		private readonly ISelfServiceEmailSuffix _selfServiceEmailSuffix;

		/// <summary>
		/// The access code cache
		/// </summary>
		private readonly IAccessCodeCache _accessCodeCache;

		/// <summary>
		/// The company logger
		/// </summary>
		private readonly ICompanyLogger _companyLogger;

		/// <summary>
		/// The maximum recently viewed company count
		/// </summary>
		private const int MaximumRecentlyViewedCompanyCount = 5;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CompanyManagement" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="companyUnitOfWork">The company unit of work.</param>
		/// <param name="customFilterAdjustment">The custom filter adjustment.</param>
		/// <param name="selfServiceEmailSuffix">The self service email suffix.</param>
		/// <param name="accessCodeCache">The access code cache.</param>
		/// <param name="companyLogger">The company logger.</param>
		public CompanyManagement(string subSiteCode, ICompanyUnitOfWork companyUnitOfWork, ICustomFilterAdjustment customFilterAdjustment, ISelfServiceEmailSuffix selfServiceEmailSuffix, IAccessCodeCache accessCodeCache, ICompanyLogger companyLogger)
		{
			_companyUnitOfWork = companyUnitOfWork;
			_customFilterAdjustment = customFilterAdjustment;
			_selfServiceEmailSuffix = selfServiceEmailSuffix;
			_accessCodeCache = accessCodeCache;
			_companyLogger = companyLogger;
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
			_customFilterAdjustment.SubSiteCode = subSiteCode;
			_selfServiceEmailSuffix.SubSiteCode = subSiteCode;
			_accessCodeCache.SubSiteCode = subSiteCode;
			_companyLogger.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_customFilterAdjustment.UiCultureCode = uiCultureCode;
			_selfServiceEmailSuffix.UiCultureCode = uiCultureCode;
			_accessCodeCache.UiCultureCode = uiCultureCode;
			_companyLogger.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Gets the company name by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns company name
		/// </returns>
		public string GetCompanyNameById(int id)
		{
			return _companyUnitOfWork.CompanyRepository.GetCompanyNameById(id);
		}

		/// <summary>
		/// Deletes the companies.
		/// </summary>
		/// <param name="removeCompanyRequest">The remove company request.</param>
		/// <returns>
		/// Returns status of operation.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		public string DeleteCompanies(RemoveCompanyRequest removeCompanyRequest)
		{
			if (removeCompanyRequest != null)
			{
				_companyUnitOfWork.CompanyRepository.DeleteCompanies(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageAwarenessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageAwarenessRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageDossierRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.RecentSearchRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.RecentSearchRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateAwarenessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateAwarenessRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageRssFeedRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageRssFeedRepository.DeleteRssFeedsByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateRssRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateRssRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateCustomLinkRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateCustomLinkRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateDossierRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateSourceRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateSourceRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.ShareHomepageTemplateDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.ShareHomepageTemplateDepartmentRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.ShareHomepageTemplateIndividualRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.ShareHomepageTemplateIndividualRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateRepository.DeleteTemplateSourceByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateWidgetPositionRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageTemplateWidgetPositionRepository.DeleteTemplateWidgetPositionByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageTemplateRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyLogger.LogForMultipleDeleteUser(removeCompanyRequest.CompanyIds, removeCompanyRequest.LoggedInUserId);
				_companyUnitOfWork.AppUserRepository.DeleteUsersByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.AccessRightsDetailsRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				if (removeCompanyRequest.LoggedInUserId.HasValue)
				{
					_companyUnitOfWork.RecentlyViewedCompanyRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds, removeCompanyRequest.LoggedInUserId.Value);
				}
				_companyUnitOfWork.CompanyAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.CompanyAccessRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.UserAccessRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.CustomerEmailSuffixRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.CustomerIpRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.SharedDossierRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.PreSelectionProfilesRepository.UpdateByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.CompanySsoSamlDataRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_selfServiceEmailSuffix.DeleteSelfServiceEmailSuffix(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.FeatureUserAccessRepository.DeleteFeatureCompanyAndUserAccessByCompanyIds(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.FeatureRoleAccessRepository.DeleteFeatureRoleAccessByCompanyIds(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageWidgetPositionRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageWidgetPositionRepository.DeleteWidgetPositionByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageBronnenRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageBronnenRepository.DeleteBronnenByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.CustomLinkRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.CustomLinkRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageKnowhowFilterRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageKnowhowFilterRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.SourceAccessRightsChangeRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyUnitOfWork.HomepageLibraryCatalogRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				_companyUnitOfWork.HomepageLibraryCatalogRepository.DeleteByCompanyId(removeCompanyRequest.CompanyIds);
				_companyLogger.LogForDeleteCompanies(removeCompanyRequest.CompanyIds, removeCompanyRequest.LoggedInUserId);
				return ResponseStatus.Success;
			}
			return null;
		}

		/// <summary>
		/// Gets the company data.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="loggedInUserId">The logged in user identifier.</param>
		/// <returns>
		/// Returns company data by company id.
		/// </returns>
		public CompanyDetails GetCompanyData(int companyId, int loggedInUserId)
		{
			var companyDetails = _companyUnitOfWork.CompanyRepository.GetCompanyData(companyId);
			var companyData = Mapper.Map<Data.Entity.Company, CompanyDetails>(companyDetails);
			if (companyData != null)
			{
				AddUpdateRecentlyViewedCompany(companyId, loggedInUserId);
				companyData.PrimaryContact = new CompanyContactDetail
				{
					Name = companyDetails.ConPerName,
					FunctionArea = companyDetails.PriContPerFunction,
					PhoneNo = companyDetails.PhoneNo,
					EmailAddress = companyDetails.PriContPerEmailAdd,
					Address = companyDetails.Address,
					Postcode = companyDetails.Postcode,
					City = companyDetails.City
				};
				companyData.ActualUsers = _companyUnitOfWork.AppUserRepository.GetUserCountByCompany(companyId);
				companyData.FreeUsers = _companyUnitOfWork.AppUserRepository.GetFreeUserCountByCompany(companyId);
				companyData.CompanyOptions = Mapper.Map<Data.Entity.Company, CompanyOption>(companyDetails);
				companyData.SelfServiceEmailSuffixes.AddRange(_selfServiceEmailSuffix.GetEmailSuffixes(companyId));
				companyData.CompanySubSiteAccess.AddRange(Mapper.Map<ICollection<Data.Entity.CompanySiteAccess>, ICollection<CompanySubSiteAccess>>(_companyUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessData(companyId)));
				companyData.CompanyLanguageAccesses.AddRange(GetCompanyLanguageAccesses(companyId));
				var segment = GetCustomerSegments();
				if (segment != null && segment.Count > 0)
				{
					companyData.CustomerSegmentsGroup.AddRange(segment);
				}
				foreach (var item in companyData.CompanySubSiteAccess)
				{
					item.IsLogoExists = _companyUnitOfWork.CompanyRepository.IsCompanyLogoExist(companyId, item.SubSiteId);
				}
				companyData.PublisherId = companyData.PublisherId == -1 ? null : companyData.PublisherId;
				companyData.BillingInformation = new BillingInformation
				{
					Address = companyDetails.InvoiceAddress,
					Postcode = companyDetails.InvoicePostCode,
					City = companyDetails.InvoiceCity,
					EmailAddress = companyDetails.InvoiceEmailAddress
				};
			}
			return companyData;
		}

		/// <summary>
		/// Gets the company site access data.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns site ids
		/// </returns>
		public ICollection<int> GetCompanyDataSiteIds(int companyId)
		{
			var subSiteIds = _companyUnitOfWork.CompanyRepository.GetCompanyDataSiteIds(companyId);
			return subSiteIds;
		}

		/// <summary>
		/// Deletes the company logo.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string DeleteCompanyLogo(int companyId, int subSiteId)
		{
			var status = _companyUnitOfWork.CompanyRepository.DeleteCompanyLogo(companyId, subSiteId);
			_companyUnitOfWork.CompanyRepository.UpdateModifiedOn(companyId);
			return status ? ResponseStatus.Success : ResponseStatus.NotFound;
		}

		/// <summary>
		/// Updates the specified company detail.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <returns>
		/// Returns status of operation.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		public CompanyEditResponse Update(CompanyDetails companyDetail)
		{
			string status = IsValidate(companyDetail, false);
			string companyStatus = string.Empty;
			if (companyDetail != null && companyDetail.Id.HasValue && companyDetail.Id.Value > 0 && string.IsNullOrWhiteSpace(status))
			{
				var companyData = Mapper.Map<CompanyDetails, Data.Entity.Company>(companyDetail);
				companyData.ModifiedOn = DateTime.Now;
				companyData.CustomerSegmentId = companyDetail.CustomerSegmentId;
				if (companyData.IsInternalCompany.HasValue && companyData.IsInternalCompany.Value)
				{
					companyData.EnableNpsFeedbackCampaign = false;
				}
				companyData.IsAllowNpsFeedbackCampaign = companyData.EnableNpsFeedbackCampaign;
				var companyDetailHistory = _companyUnitOfWork.CompanyRepository.GetCompanyData(companyDetail.Id.Value);
				if (!companyDetailHistory.IsAllowNpsFeedbackCampaign && companyDetailHistory.EnableNpsFeedbackCampaign)
				{
					companyData.IsAllowNpsFeedbackCampaign = companyDetailHistory.IsAllowNpsFeedbackCampaign;
				}
				if (_companyUnitOfWork.CompanyRepository.Update(companyData))
				{
					DeleteUserRole(companyData);
					if (companyDetailHistory.IsAllowAccountDeactivation && !companyDetail.CompanyOptions.IsAllowAccountDeactivation)
					{
						_companyUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
						_companyUnitOfWork.AppUserRepository.UpdateValidStatusForDeactivatedUserForCompany(companyDetail.Id.Value);
					}
					if (companyDetailHistory.AllowToLoginViaAutoLoginToken && !companyDetail.CompanyOptions.AllowToLoginViaAutoLoginToken)
					{
						_companyUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
						_companyUnitOfWork.AppUserRepository.UpdateUserAutoLogOnTokenStatus(companyDetail.Id.Value);
					}
					if (companyDetail.LoggedInUserId.HasValue)
					{
						string changesMade = "edit Company : " + UsageLoggingControlCharacters.Linefeed + "[CompanyID] = " + companyDetail.Id.Value.ToString(CultureInfo.InvariantCulture) + " by " + GetUserEmailOrAlternativeId(companyDetail.LoggedInUserId.Value, companyDetail.Id.Value);
						_companyLogger.CompanyLogging(false, changesMade, companyDetail, companyDetailHistory);
					}
					if (!companyDetailHistory.Contract_End.Equals(companyData.Contract_End))
					{
						var knowhowDetails = _companyUnitOfWork.KnowhowCustomerIntegrationRepository.GetDataByCompanyId(companyData.CompID);
						if (knowhowDetails.Count > 0)
						{
							companyStatus = CompanyUtility.GetCompanyStatus(companyData.Contract_Start, companyData.Contract_End, DateTime.Now);
							if (companyDetailHistory.Contract_End > DateTime.Now && companyStatus.Equals(CompanyStatus.Valid))
							{
								companyStatus = "";
							}
							if (companyStatus.Equals(CompanyStatus.Expired))
							{
								_companyUnitOfWork.KnowhowCustomerIntegrationRepository.DeactivateKnowhowStatus(companyData.CompID);
							}
						}
					}
					ManageCompanyLanguageAccesses(companyDetail.CompanyLanguageAccesses, companyDetail.Id.Value);
					UpdateSelfServiceEmailSuffix(companyDetail);
					DeleteRemovedSubsites(companyDetail.Id.Value, companyDetail.CompanySubSiteAccess);
					var companySiteAccess = Mapper.Map<ICollection<CompanySubSiteAccess>, ICollection<Data.Entity.CompanySiteAccess>>(companyDetail.CompanySubSiteAccess);
					_companyUnitOfWork.CompanySiteAccessRepository.Update(companySiteAccess, companyDetail.Id.Value);
					UpdateCompanyLogo(companyDetail.CompanySubSiteAccess, companyDetail.Id.Value);
					_companyUnitOfWork.CompanySiteAccessRepository.Delete(companySiteAccess, companyDetail.Id.Value);
					_accessCodeCache.ExpireCompanyAccessCodeCache(companyDetail.Id.Value);
					_accessCodeCache.ExpireCompanyFreeAccessCodeCache(companyDetail.Id.Value);
					_accessCodeCache.ExpireAccessCodePublicSourceMappingCache(companyDetail.Id.Value);
					_accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(companyDetail.Id.Value);
					_accessCodeCache.ExpireCompanyExcludedAccessCodeCache(companyDetail.Id.Value);
					return new CompanyEditResponse { CompanyId = companyDetail.Id.Value, CompanyStatus = companyStatus, Status = ResponseStatus.Success };
				}
				return new CompanyEditResponse { CompanyId = companyDetail.Id.Value, Status = ResponseStatus.Failure };
			}
			return new CompanyEditResponse { Status = status };
		}

		/// <summary>
		/// Adds the specified company detail.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <returns>
		/// Returns status of operation.
		/// </returns>
		public CompanyEditResponse Add(CompanyDetails companyDetail)
		{
			string status = IsValidate(companyDetail, true);
			if (companyDetail != null && string.IsNullOrWhiteSpace(status))
			{
				int nextCompanyId = _companyUnitOfWork.CompanyRepository.GetNextCompanyId();
				if (nextCompanyId > 0)
				{
					var companyData = Mapper.Map<CompanyDetails, Data.Entity.Company>(companyDetail);
					companyData.CompID = nextCompanyId;
					companyData.MarkDeleted = "N";
					companyData.DateAdded = DateTime.Now;
					companyData.CustomerSegmentId = companyDetail.CustomerSegmentId;
					companyData.SAPIdContactPerson = companyDetail.SapIdContactPerson;
					companyData.EnableHelpDeskChatAtCompanyLevel = companyDetail.CompanyOptions.EnableHelpdeskChat;
					if (companyData.IsInternalCompany.HasValue && companyData.IsInternalCompany.Value)
					{
						companyDetail.CompanyOptions.EnableNpsFeedbackCampaign = false;
					}
					companyData.IsAllowNpsFeedbackCampaign = companyDetail.CompanyOptions.EnableNpsFeedbackCampaign;
					int companyId = _companyUnitOfWork.CompanyRepository.Add(companyData);
					companyDetail.Id = companyId;
					if (companyDetail.CompanyLanguageAccesses.HasItem())
					{
						foreach (var companyLanguageAccess in companyDetail.CompanyLanguageAccesses)
						{
							companyLanguageAccess.CompanyId = companyDetail.Id.Value;
						}
					}
					if (companyDetail.CompanyOptions.IsAllowSelfService)
					{
						_selfServiceEmailSuffix.SaveSelfServiceEmailSuffix(companyId, (List<string>)companyDetail.SelfServiceEmailSuffixes, true);
					}
					string changeString = _companyLogger.ChangesMadeForAddCompany(companyDetail);
					_companyLogger.CompanyLogging(true, changeString, companyDetail, null);
					var companySiteAccess = Mapper.Map<ICollection<CompanySubSiteAccess>, ICollection<Data.Entity.CompanySiteAccess>>(companyDetail.CompanySubSiteAccess);
					_companyUnitOfWork.CompanySiteAccessRepository.Add(companySiteAccess, companyDetail.Id.Value);
					foreach (var item in companyDetail.CompanySubSiteAccess)
					{
						if (item.LogoImage != null && !string.IsNullOrWhiteSpace(item.LogoImageContentType))
						{
							_companyUnitOfWork.CompanyRepository.UpdateCompanyLogo(new Data.Entity.CompanyData { CompID = companyDetail.Id.Value, LogoImage = item.LogoImage, LogoImageContentType = item.LogoImageContentType, SiteID = item.SubSiteId });
						}
					}
					_companyUnitOfWork.CompanyLanguageAccessRepository.Add(Mapper.Map<ICollection<CompanyLanguageAccess>, ICollection<Data.Entity.CompanyLanguageAccess>>(companyDetail.CompanyLanguageAccesses));
					return new CompanyEditResponse { CompanyId = companyDetail.Id.Value, Status = ResponseStatus.Success };
				}
			}
			return new CompanyEditResponse { Status = status };
		}

		/// <summary>
		/// Determines whether the specified company detail is validate.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <param name="isNewCompany">if set to <c>true</c> is new company.</param>
		/// <returns>Returns status string or empty.</returns>
		private string IsValidate(CompanyDetails companyDetail, bool isNewCompany)
		{
			string status = string.Empty;
			double numberOfDays = companyDetail.ContractEndDate.HasValue ? (companyDetail.ContractEndDate.Value - companyDetail.ContractStartDate).TotalDays : 0;
			if (numberOfDays < 0)
			{
				status = ResponseStatus.InvalidDate;
			}
			else if (!companyDetail.CompanySubSiteAccess.HasItem())
			{
				status = ResponseStatus.SelectAtleastOneSubSite;
			}
			else if (!string.IsNullOrWhiteSpace(HelpdeskValidation(companyDetail, out string helpdeskStatus)))
			{
				status = helpdeskStatus;
			}
			else if (!string.IsNullOrWhiteSpace(CompanyOptionValidation(companyDetail, out string companyOptionStatus)))
			{
				status = companyOptionStatus;
			}
			else if (companyDetail.IsPublisher.HasValue && companyDetail.IsPublisher.Value && companyDetail.PublisherId == 0)
			{
				status = ResponseStatus.PublisherRequired;
			}
			else if (companyDetail.IsPublisher.HasValue && companyDetail.IsPublisher.Value && companyDetail.PublisherId.HasValue && companyDetail.PublisherId.Value > 0 && _companyUnitOfWork.CompanyRepository.IsPublisherExistForCompany(companyDetail.PublisherId.Value, companyDetail.Id))
			{
				status = ResponseStatus.PublisherAlreadyExist;
			}
			else if (companyDetail.MaxUsers == 0)
			{
				status = ResponseStatus.InvalidMaxUser;
			}
			else if (companyDetail.IsAllowAccessToPublisherSubscriptionApi && !string.IsNullOrWhiteSpace(companyDetail.WhitelistedIpAddressForPublisherSubscriptionApi))
			{
				var ipAddresses = companyDetail.WhitelistedIpAddressForPublisherSubscriptionApi.Split(';');
				if (Array.Exists(ipAddresses, ipAddress => !IsValidIpAddress(ipAddress)))
				{
					status = ResponseStatus.InvalidIpAddress;
				}
			}
			else
			{
				status = ValidateSapId(companyDetail, status);
			}
			if (!isNewCompany)
			{
				status = UpdateCompanyValidation(companyDetail, status);
			}
			if (isNewCompany)
			{
				status = AddCompanyValidation(companyDetail, status);
			}
			return status;
		}

		/// <summary>
		/// Validates the Sap identifier.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <param name="status">The status</param>
		/// <returns>Returns the status.</returns>
		private static string ValidateSapId(CompanyDetails companyDetail, string status)
		{
			if (string.IsNullOrWhiteSpace(companyDetail.PilotType) && !companyDetail.CompanyOptions.IsInternalCompany && string.IsNullOrWhiteSpace(companyDetail.SapId) && string.Equals(companyDetail.CompanyType, CompanyType.Regular, StringComparison.OrdinalIgnoreCase))
			{
				status = ResponseStatus.SapIdRequired;
			}
			return status;
		}

		/// <summary>
		/// Helpdesks the validation.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <param name="helpdeskStatus">The helpdesk status.</param>
		/// <returns>Returns status string or empty.</returns>
		private static string HelpdeskValidation(CompanyDetails companyDetail, out string helpdeskStatus)
		{
			helpdeskStatus = string.Empty;
			if (companyDetail.IsHelpdesk.HasValue && companyDetail.IsHelpdesk.Value && string.IsNullOrWhiteSpace(companyDetail.HelpdeskEmail))
			{
				helpdeskStatus = ResponseStatus.HelpdeskEmailRequired;
			}
			else if (companyDetail.IsHelpdesk.HasValue && companyDetail.IsHelpdesk.Value && string.IsNullOrWhiteSpace(companyDetail.FeedbackText))
			{
				helpdeskStatus = ResponseStatus.HelpdeskFeedbackTextRequired;
			}
			return helpdeskStatus;
		}

		/// <summary>
		/// Companies the option validation.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <param name="companyOptionStatus">The company option status.</param>
		/// <returns>Returns status string or empty.</returns>
		private string CompanyOptionValidation(CompanyDetails companyDetail, out string companyOptionStatus)
		{
			companyOptionStatus = string.Empty;
			if (companyDetail.CompanyOptions.IsAllowSelfService && string.IsNullOrWhiteSpace(companyDetail.SelfServiceEmailSuffixes.ToSeparateString(", ")))
			{
				companyOptionStatus = ResponseStatus.SelfServiceEmailSuffixRequired;
			}
			else if (companyDetail.CompanyOptions.IsAllowSelfService && companyDetail.SelfServiceEmailSuffixes.HasItem() && !DomainValidation(companyDetail.SelfServiceEmailSuffixes))
			{
				companyOptionStatus = ResponseStatus.InvalidDomainAddress;
			}
			else if (companyDetail.CompanyOptions.IsAllowSelfService && companyDetail.SelfServiceEmailSuffixes.HasItem() && _selfServiceEmailSuffix.IsExistEmailSuffixExist((List<string>)companyDetail.SelfServiceEmailSuffixes, companyDetail.Id ?? 0))
			{
				companyOptionStatus = ResponseStatus.SelfServiceEmailSuffixExist;
			}
			else if (!string.IsNullOrWhiteSpace(companyDetail.PilotType) && companyDetail.CompanyOptions.IsSendUserMailsForPilot && !companyDetail.SendUserMailsAfterDays.HasValue)
			{
				companyOptionStatus = ResponseStatus.SendUserMailingRequired;
			}
			else if (!string.IsNullOrWhiteSpace(companyDetail.PilotType) && companyDetail.CompanyOptions.IsSendUserMailsForPilot && companyDetail.SendUserMailsAfterDays.HasValue && companyDetail.SendUserMailsAfterDays == 0)
			{
				companyOptionStatus = ResponseStatus.SendUserMailingRequired;
			}
			return companyOptionStatus;
		}

		/// <summary>
		/// Updates the company validation.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <param name="status">The status.</param>
		/// <returns>Returns status string or empty.</returns>
		private string UpdateCompanyValidation(CompanyDetails companyDetail, string status)
		{
			if (companyDetail.Id.HasValue && _companyUnitOfWork.CompanyRepository.IsCompanyExist(companyDetail.Id.Value, companyDetail.Name))
			{
				status = ResponseStatus.Duplicate;
			}
			if (companyDetail.Id.HasValue && !_companyUnitOfWork.CompanyRepository.SkipUserLimitCheck(companyDetail.Id.Value) && companyDetail.MaxUsers < _companyUnitOfWork.AppUserRepository.GetUserCountByCompany(companyDetail.Id.Value))
			{
				status = ResponseStatus.MaxLimitReached;
			}
			else if (companyDetail.Id.HasValue && _companyUnitOfWork.CompanyRepository.IsAlumniTypeExist(companyDetail.Id.Value) && string.Equals(companyDetail.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase))
			{
				status = ResponseStatus.AlumniTypeAlreadyExists;
			}
			return status;
		}

		/// <summary>
		/// Adds the company validation.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		/// <param name="status">The status.</param>
		/// <returns></returns>
		private string AddCompanyValidation(CompanyDetails companyDetail, string status)
		{
			//Unique company name
			if (_companyUnitOfWork.CompanyRepository.IsCompanyExistForAdd(companyDetail.Name))
			{
				status = ResponseStatus.Duplicate;
			}
			else if (_companyUnitOfWork.CompanyRepository.IsAlumniTypeExist(companyDetail.Id.GetValueOrDefault()) && string.Equals(companyDetail.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase))
			{
				status = ResponseStatus.AlumniTypeAlreadyExists;
			}
			return status;
		}

		/// <summary>
		/// Gets the user email or alternative identifier.
		/// </summary>
		/// <param name="loggedInUserId">The logged in user identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>Returns user or alternative user id.</returns>
		private string GetUserEmailOrAlternativeId(int loggedInUserId, int companyId)
		{
			string returnValue = string.Empty;
			var userDetails = _companyUnitOfWork.AppUserRepository.GetBasicInformation(loggedInUserId);
			if (IsEmailAddressExistsForUser(companyId, userDetails) && !string.IsNullOrWhiteSpace(userDetails.Email))
			{
				returnValue = userDetails.Email;
			}
			else if (!string.IsNullOrWhiteSpace(userDetails.AlternativeUserID))
			{
				returnValue = userDetails.AlternativeUserID;
			}
			return returnValue;
		}

		/// <summary>
		/// Determines whether email address exists for user for the specified company identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="userDetails">The user details.</param>
		/// <returns>
		///  True, if email address exists for user for the specified company identifier; otherwise, false.
		/// </returns>
		private bool IsEmailAddressExistsForUser(int companyId, AppUserDTO userDetails)
		{
			bool isEmailExistsForUser = true;
			var companyDetails = _companyUnitOfWork.CompanyRepository.GetCompanyData(userDetails.CompID);
			if (companyDetails != null && string.Equals(companyDetails.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase))
			{
				var customerSsoDetails = _companyUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
				if (customerSsoDetails != null && customerSsoDetails.UseAlternativeUserIdentification.HasValue && customerSsoDetails.UseAlternativeUserIdentification.Value)
				{
					isEmailExistsForUser = !string.IsNullOrWhiteSpace(userDetails.Email) && userDetails.IsEmailVerified.HasValue && userDetails.IsEmailVerified.Value;
				}
			}
			return isEmailExistsForUser;
		}

		/// <summary>
		/// Determines whether is valid ip address the specified ip address.
		/// </summary>
		/// <param name="ipAddress">The ip address.</param>
		/// <returns>Returns true if valid ip address else false.</returns>
		private static bool IsValidIpAddress(string ipAddress)
		{
			var ipAddressRegex = new Regex(IpAddressRegex.IpAddress, RegexOptions.None, TimeSpan.FromSeconds(60));
			return ipAddressRegex.IsMatch(ipAddress);
		}

		/// <summary>
		/// Domains the validation.
		/// </summary>
		/// <param name="selfServiceDomains">The self service domains.</param>
		/// <returns>Returns true if valid domain address else false.</returns>
		private static bool DomainValidation(IEnumerable<string> selfServiceDomains)
		{
			var regexDomain = new Regex(DomainRegex.Default, RegexOptions.None, TimeSpan.FromSeconds(60));
			var regexSpace = new Regex("^\\s+$", RegexOptions.None, TimeSpan.FromSeconds(60));
			bool valid = false;
			var emailsuffix = selfServiceDomains.Where(x => !regexSpace.IsMatch(x)).ToList();
			if (emailsuffix.Count > 0)
			{
				foreach (string item in emailsuffix)
				{
					valid = regexDomain.IsMatch(item.Trim());
					if (!valid) return false;
				}
			}
			return valid;
		}

		/// <summary>
		/// Adds the update recently viewed company.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="loggedInUserId">The logged in user identifier.</param>
		private void AddUpdateRecentlyViewedCompany(int companyId, int loggedInUserId)
		{
			var recentlyViewedCompanies = _companyUnitOfWork.RecentlyViewedCompanyRepository.GetAll(loggedInUserId);
			if (recentlyViewedCompanies.HasItem())
			{
				var lastRecentlyViewedCompany = _companyUnitOfWork.RecentlyViewedCompanyRepository.GetLastViewedCompany(companyId, loggedInUserId);
				if (recentlyViewedCompanies.Count >= MaximumRecentlyViewedCompanyCount)
				{
					if (lastRecentlyViewedCompany != null)
					{
						_companyUnitOfWork.RecentlyViewedCompanyRepository.Update(companyId, loggedInUserId);
					}
					else
					{
						_companyUnitOfWork.RecentlyViewedCompanyRepository.UpdateLastViewedCompany(companyId, loggedInUserId);
					}
				}
				else
				{
					if (lastRecentlyViewedCompany != null)
					{
						_companyUnitOfWork.RecentlyViewedCompanyRepository.Update(companyId, loggedInUserId);
					}
					else
					{
						_companyUnitOfWork.RecentlyViewedCompanyRepository.Add(companyId, loggedInUserId);
					}
				}
			}
			else
			{
				_companyUnitOfWork.RecentlyViewedCompanyRepository.Add(companyId, loggedInUserId);
			}
		}

		/// <summary>
		/// Gets the sub site access by company identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns sub-site access list by company id.
		/// </returns>
		public ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId)
		{
			var subSites = _companyUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyId);
			return Mapper.Map<ICollection<CompanySiteAccessDTO>, ICollection<SubSiteInformation>>(subSites);
		}

		/// <summary>
		/// Determines whether given company is authorized for sync access rights or not.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		///  Returns true if given company is authorized for sync access rights else false.
		/// </returns>
		public bool IsValidCompanyForSyncRights(int companyId)
		{
			return _companyUnitOfWork.CompanyRepository.IsCompanyValidForSyncAccessRights(companyId, ApplicationConfigurationManager.GetKey<int>(ConfigKeys.KluwerSsoDetailsId, SubSiteCode));
		}

		/// <summary>
		/// Deletes the removed subsites.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="companySubSiteAccess">The company sub site access.</param>
		private void DeleteRemovedSubsites(int companyId, ICollection<CompanySubSiteAccess> companySubSiteAccess)
		{
			var companyDataHistory = _companyUnitOfWork.CompanyRepository.GetCompanyDataByCompanyId(companyId);
			if (companyDataHistory != null)
			{
				var subsiteIds = companyDataHistory.Select(x => x.SiteID).ToList();
				var requestedIds = companySubSiteAccess.Select(x => x.SubSiteId).ToList();
				var removedSubsiteIds = subsiteIds.Where(m => !requestedIds.Contains(m)).ToList();
				if (removedSubsiteIds.Any())
				{
					foreach (var subsiteId in removedSubsiteIds)
					{
						_companyUnitOfWork.CompanyRepository.DeleteCompanyData(companyId, subsiteId);
					}
				}
			}
		}


		/// <summary>
		/// Updates the company logo.
		/// </summary>
		/// <param name="companySubSiteAccess">The company sub site access.</param>
		/// <param name="companyId">The company identifier.</param>
		private void UpdateCompanyLogo(ICollection<CompanySubSiteAccess> companySubSiteAccess, int companyId)
		{
			var siteAccessDetail = _companyUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessData(companyId);
			var siteIds = siteAccessDetail.Select(x => x.SiteID).ToList();
			companySubSiteAccess = companySubSiteAccess.Where(x => siteIds.Contains(x.SubSiteId)).ToList();
			foreach (var item in companySubSiteAccess.Where(item => item.LogoImage != null && item.LogoImageContentType != null))
			{
				_companyUnitOfWork.CompanyRepository.UpdateCompanyLogo(new Data.Entity.CompanyData { CompID = companyId, LogoImage = item.LogoImage, LogoImageContentType = item.LogoImageContentType, SiteID = item.SubSiteId });
				_companyUnitOfWork.CompanyRepository.UpdateModifiedOn(companyId);
			}
		}

		/// <summary>
		/// Gets the customer segment.
		/// </summary>
		/// <returns>Returns customer segments</returns>
		public ICollection<CustomerSegment> GetCustomerSegments()
		{
			var segment = _companyUnitOfWork.CustomerSegmentRepository.GetCustomerSegment();
			return segment != null && segment.Count > 0
				? segment.Select(x => new CustomerSegment
				{
					Id = x.Id,
					Name = x.Name,
					CustomerSegmentUnitName = x.CustomerSegmentUnitName
				}).ToList()
				: new List<CustomerSegment>();
		}

		/// <summary>
		/// Gets the company unique identifier by company identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns uniqueId
		/// </returns>
		public string GetCompanyUniqueIdById(int id)
		{
			var uniqueId = "";
			if (id > 0)
			{
				uniqueId = _companyUnitOfWork.CompanyRepository.GetCompanyUniqueIdById(id);
				if (string.IsNullOrWhiteSpace(uniqueId))
				{
					uniqueId = Guid.NewGuid().ToString();
					_companyUnitOfWork.CompanyRepository.UpdateUniqueId(id, uniqueId);
				}
			}
			return uniqueId;
		}

		/// <summary>
		/// Determines whether is content API access enable for the specified company.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// true indicate content API access enable for the specified company.
		/// </returns>
		public bool IsContentApiAccessEnable(int companyId)
		{
			return _companyUnitOfWork.CompanyRepository.IsContentApiAccessEnable(companyId);
		}

		/// <summary>
		/// Gets the helpdesk email.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns helpdesk email.
		/// </returns>
		public string GetHelpdeskEmail(int companyId)
		{
			var helpdeskEmail = string.Empty;
			var helpdeskDetails = _companyUnitOfWork.CompanyRepository.GetHelpdeskDetails(companyId);
			if (helpdeskDetails.IsHelpdesk.HasValue && helpdeskDetails.IsHelpdesk.Value)
			{
				helpdeskEmail = helpdeskDetails.HelpdeskEmail;
			}
			return helpdeskEmail;
		}

		/// <summary>
		/// Saves the billing information.
		/// </summary>
		/// <param name="billingInformation">The billing information.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		public string SaveBillingInformation(BillingInformation billingInformation)
		{
			var status = ResponseStatus.NotFound;
			if (billingInformation != null)
			{
				var billingInfo = _companyUnitOfWork.CompanyRepository.GetBillingInformation(billingInformation.CompanyId);
				var isUpdated = _companyUnitOfWork.CompanyRepository.UpdateBillingInformation(new Data.Entity.Company { CompID = billingInformation.CompanyId, InvoiceAddress = billingInformation.Address, InvoicePostCode = billingInformation.Postcode, InvoiceCity = billingInformation.City, InvoiceEmailAddress = billingInformation.EmailAddress });
				if (isUpdated)
				{
					status = ResponseStatus.Success;
					if (billingInfo != null)
					{
						var oldBillingInfo = new Data.Entity.Company { InvoiceAddress = billingInfo.InvoiceAddress, InvoicePostCode = billingInfo.InvoicePostCode, InvoiceCity = billingInfo.InvoiceCity, InvoiceEmailAddress = billingInfo.InvoiceEmailAddress };
						if (_companyLogger.ValidateBillingInformationChange(oldBillingInfo, billingInformation))
						{
							var companyName = _companyUnitOfWork.CompanyRepository.GetCompanyNameById(billingInformation.CompanyId);
							_companyLogger.LogChangesMadeInBillingInformation(companyName, null, billingInformation);
						}
					}
				}
			}
			return status;
		}

		/// <summary>
		/// Deletes the user role.
		/// </summary>
		/// <param name="companyData">The company data.</param>
		private void DeleteUserRole(Data.Entity.Company companyData)
		{
			var userRoles = new List<string>();
			if (!companyData.IsAllowAccessToLibraryCatalog)
			{
				userRoles.AddRange(new List<string> { UserRole.LibraryCatalogAdministrator, UserRole.LibraryCatalogPublicPageAdministrator });
			}
			if (!companyData.IsAllowInternalContent)
			{
				userRoles.Add(UserRole.InternalContentAdministrator);
			}
			if (!companyData.IsAllowAccessToContentApi)
			{
				userRoles.Add(UserRole.ContentApiUser);
			}
			_companyUnitOfWork.AppUserRoleRepository.DeleteUserRoleByCompanyId(companyData.CompID, userRoles);
		}

		/// <summary>
		/// Updates the self service email suffix.
		/// </summary>
		/// <param name="companyDetail">The company detail.</param>
		private void UpdateSelfServiceEmailSuffix(CompanyDetails companyDetail)
		{
			if (companyDetail?.Id != null && companyDetail.Id.Value > 0)
			{
				if (companyDetail.CompanyOptions.IsAllowSelfService)
				{
					_selfServiceEmailSuffix.SaveSelfServiceEmailSuffix(companyDetail.Id.Value, (List<string>)companyDetail.SelfServiceEmailSuffixes, false);
				}
				else
				{
					_selfServiceEmailSuffix.DeleteSelfServiceEmailSuffix(new List<int> { companyDetail.Id.Value });
				}
			}
		}

		/// <summary>
		/// Gets the company language accesses.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>returns the company language accesses</returns>
		private ICollection<CompanyLanguageAccess> GetCompanyLanguageAccesses(int companyId)
		{
			var companyLanguageAccesses = _companyUnitOfWork.CompanyLanguageAccessRepository.GetCompanyLanguageAccesses(companyId);
			var companyLanguageAccessList = new List<CompanyLanguageAccess>();
			if (companyLanguageAccesses.HasItem())
			{
				companyLanguageAccesses.Each(x => x.Name = $"{x.Name} / {x.CultureCode}");
				companyLanguageAccessList.AddRange(Mapper.Map<ICollection<CompanyLanguageAccessDTO>, ICollection<CompanyLanguageAccess>>(companyLanguageAccesses));
			}
			return companyLanguageAccessList;
		}

		/// <summary>
		/// Manages the company language accesses.
		/// </summary>
		/// <param name="companyLanguageAccesses">The company language accesses.</param>
		/// <param name="companyId">The company identifier.</param>
		private void ManageCompanyLanguageAccesses(ICollection<CompanyLanguageAccess> companyLanguageAccesses, int companyId)
		{
			if (companyLanguageAccesses.HasItem())
			{
				foreach (var companyLanguageAccess in companyLanguageAccesses)
				{
					companyLanguageAccess.CompanyId = companyId;
				}
				_companyUnitOfWork.CompanyLanguageAccessRepository.Update(Mapper.Map<ICollection<CompanyLanguageAccess>, ICollection<Data.Entity.CompanyLanguageAccess>>(companyLanguageAccesses));
				_companyUnitOfWork.CompanyLanguageAccessRepository.Delete(Mapper.Map<ICollection<CompanyLanguageAccess>, ICollection<Data.Entity.CompanyLanguageAccess>>(companyLanguageAccesses), companyId);
			}
		}

		#endregion
	}
}

