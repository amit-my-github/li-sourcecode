using AutoMapper;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Class for the external dossier email domain white list management.
    /// </summary>
    public class ExternalDossierEmailDomainWhitelistManagement : BusinessBase, IExternalDossierEmailDomainWhitelistManagement
    {
        #region Member variables

        /// <summary>
        /// The external dossier email domain white list repository
        /// </summary>
        private readonly IExternalDossierEmailDomainWhitelistRepository _externalDossierEmailDomainWhitelistRepository;

        /// <summary>
        /// The notification sender
        /// </summary>
        private readonly INotificationSender _notificationSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalDossierEmailDomainWhitelistManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="externalDossierEmailDomainWhitelistRepository">The external dossier email domain whitelist repository.</param>
        /// /// <param name="notificationSender">The notification sender.</param>
        public ExternalDossierEmailDomainWhitelistManagement(string subSiteCode, IExternalDossierEmailDomainWhitelistRepository externalDossierEmailDomainWhitelistRepository, INotificationSender notificationSender)
        {
            _externalDossierEmailDomainWhitelistRepository = externalDossierEmailDomainWhitelistRepository;
            _notificationSender = notificationSender;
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
            _notificationSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _notificationSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified external dossier email domain whitelists.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelists">The external dossier email domain whitelists.</param>
        /// <returns> Returns response status.</returns>
        public string Save(ICollection<ExternalDossierEmailDomainWhitelist> externalDossierEmailDomainWhitelists)
        {
            var externalDossierEmailDomainWhitelistData = Mapper.Map<ICollection<ExternalDossierEmailDomainWhitelist>, ICollection<Data.Entity.ExternalDossierEmailDomainWhitelist>>(externalDossierEmailDomainWhitelists);
            var status = _externalDossierEmailDomainWhitelistRepository.Save(externalDossierEmailDomainWhitelistData);
            return status ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Deletes the specified external dossier email domain whitelist.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelist">The external dossier email domain whitelist.</param>
        /// <returns> Returns response status.</returns>
        public string Delete(ExternalDossierEmailDomainWhitelist externalDossierEmailDomainWhitelist)
        {
            if (externalDossierEmailDomainWhitelist == null)
            {
                return ResponseStatus.NotFound;
            }
            var externalSharedDossierData = _externalDossierEmailDomainWhitelistRepository.GetExternalSharedDossierData(externalDossierEmailDomainWhitelist.CompanyId);
            if (externalSharedDossierData != null && externalSharedDossierData.Count > 0)
            {
                var externalSharedDossierWhitelistData = Mapper.Map<ICollection<DossierDTO>, ICollection<SendExternalDossierWhitelistRemoveData>>(externalSharedDossierData);
                foreach (var externalSharedDossier in externalSharedDossierWhitelistData)
                {
                    var userEmail = _externalDossierEmailDomainWhitelistRepository.DeleteExternalSharedDossier(externalDossierEmailDomainWhitelist.Id ?? 0, externalSharedDossier.SharedDossierId);
                    if (!string.IsNullOrWhiteSpace(userEmail))
                    {
                        externalSharedDossier.GlobalPlaceholders = externalDossierEmailDomainWhitelist.SendExternalDossierWhitelistRemoveData.GlobalPlaceholders;
                        externalSharedDossier.UserEmail = userEmail;
                        externalSharedDossier.CompanyName = externalDossierEmailDomainWhitelist.SendExternalDossierWhitelistRemoveData.CompanyName;
                        _notificationSender.SendRemoveWhitelistUserDomainMail(externalSharedDossier);
                    }
                }
                var status = _externalDossierEmailDomainWhitelistRepository.Delete(externalDossierEmailDomainWhitelist.Id ?? 0);
                return status ? ResponseStatus.Success : ResponseStatus.NotFound;
            }
            return ResponseStatus.NotFound;
        }

        #endregion
    }
}
