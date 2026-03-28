using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Archive dossier cleaner class
    /// </summary>
    public class ArchiveDossierCleaner : BusinessBase, IArchiveDossierCleaner
    {
        #region Member variables

        /// <summary>
        /// The delete dossier manager
        /// </summary>
        private readonly IDeleteDossierManager _deleteDossierManager;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        #endregion

        #region Constructors & Finalizers 

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveDossierCleaner" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="deleteDossierManager">The delete dossier manager.</param>
        public ArchiveDossierCleaner(string subSiteCode, IDossierRepository dossierRepository, IDeleteDossierManager deleteDossierManager)
        {
            _dossierRepository = dossierRepository;
            _deleteDossierManager = deleteDossierManager;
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
            _deleteDossierManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _deleteDossierManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Clean up the archived dossiers.
        /// </summary>
        /// <returns>
        /// Returns response status.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string Cleanup()
        {
            var isException = false;
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var archivedDossiers = _dossierRepository.GetArchiveDossiersFromPastYears();
            if (archivedDossiers.HasItem())
            {
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} archived dossiers found to proceed for clean-up.", archivedDossiers.Count));
                var dossiers = PrepareDeleteDossierRequests(archivedDossiers);
                foreach (var request in dossiers)
                {
                    try
                    {
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "UserId: {0} and dossier Ids: {1}", request.UserId, string.Join(",", request.SelectedDossiers.Select(x => x.DossierId).ToArray())));
                        _deleteDossierManager.DeleteDossiers(request);
                    }
                    catch (Exception exception)
                    {
                        isException = true;
                        ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Error occured for UserId: {0} and dossier Ids: {1} Error Message:{2}", request.UserId, string.Join(",", request.SelectedDossiers.Select(x => x.DossierId).ToArray()), exception.ToString()));
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No archive dossiers found to proceed for clean-up.");
                return ResponseStatus.NoDataFound;
            }
            return !isException ? ResponseStatus.Success : ResponseStatus.Failure;
        }

        /// <summary>
        /// Prepares the delete dossier requests.
        /// </summary>
        /// <param name="archivedDossiers">The archived dossiers.</param>
        /// <returns>Returns the delete dossier request data</returns>
        private static ICollection<DeleteDossierRequest> PrepareDeleteDossierRequests(ICollection<Data.Entity.DTO.DossierDTO> archivedDossiers)
        {
            var deleteDossierRequest = new List<DeleteDossierRequest>();
            var dossiers = archivedDossiers.GroupBy(x => x.UserID).ToList();
            foreach (var archivedDossier in dossiers)
            {
                var request = new DeleteDossierRequest
                {
                    IsSendNotificationEmailToSharedUsers = false,
                    UserId = archivedDossier.Key
                };
                foreach (var item in archivedDossier)
                {
                    request.SelectedDossiers.Add(new DeleteDossierData { DossierId = item.ID, DossierName = item.Name });
                }
                deleteDossierRequest.Add(request);
            }
            return deleteDossierRequest.OrderBy(x => x.UserId).ToList();
        }

        #endregion
    }
}
