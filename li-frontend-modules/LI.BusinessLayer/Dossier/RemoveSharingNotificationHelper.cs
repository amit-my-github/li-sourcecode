using LI.Data.Repository.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Remove sharing notification helper class
    /// </summary>
    public class RemoveSharingNotificationHelper : BusinessBase, IRemoveSharingNotificationHelper
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveSharingNotificationHelper" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        public RemoveSharingNotificationHelper(string subSiteCode, IDossierRepository dossierRepository, ISharedDossierRepository sharedDossierRepository)
        {
            _dossierRepository = dossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the data for mail to shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Data for mail to shared users of dossier
        /// </returns>
        public RemoveSharingNotificationData GetDataForMailToSharedUsers(long dossierId)
        {
            RemoveSharingNotificationData data = null;
            if (dossierId > 0)
            {
                data = new RemoveSharingNotificationData
                {
                    DossierName = _dossierRepository.GetDossierName(dossierId),
                    SharedUserList = _sharedDossierRepository.GetDossierSharedUserEmailList(dossierId)
                };
                var dossierOwnerInformation = _dossierRepository.GetDossierOwnerInformation(dossierId);
                data.OwnerEmail = dossierOwnerInformation.Email;
                data.OwnerName = dossierOwnerInformation.FullName;
            }
            return data;
        }

        #endregion
    }
}