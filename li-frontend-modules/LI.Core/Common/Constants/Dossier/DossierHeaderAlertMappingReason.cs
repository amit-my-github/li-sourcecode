namespace LI.Core.Common.Constants.Dossier
{
    /// <summary>
    /// Dossier header mapping reason class
    /// </summary>
    public static class DossierHeaderAlertMappingReason
    {
        #region Constants

        /// <summary>
        /// The company cleanup service
        /// </summary>
        public const string CompanyCleanupService = "Cleanup service - Hard delete companies";

        /// <summary>
        /// The user cleanup service
        /// </summary>
        public const string UserCleanupService = "Cleanup service - Hard delete users";

        /// <summary>
        /// The unlink alert
        /// </summary>
        public const string UnlinkAlert = "User unlinked the alert";

        /// <summary>
        /// The remove newsletter
        /// </summary>
        public const string RemoveNewsletter = "User removed newsletter from alert";

        /// <summary>
        /// The alert deleted
        /// </summary>
        public const string AlertDeleted = "User deleted the alert";

        /// <summary>
        /// The dossier deleted
        /// </summary>
        public const string DossierDeleted = "User deleted the dossier";

        /// <summary>
        /// The sub dossier rename
        /// </summary>
        public const string SubDossierRename = "User renamed the subdossier";

        /// <summary>
        /// The modify sub dossier
        /// </summary>
        public const string ModifySubDossier = "User modified(created/moved/deleted) the subdossier";


        /// <summary>
        /// The mapped sub dossier deleted
        /// </summary>
        public const string MappedSubDossierDeleted = "User deleted the subdossier mapped with alert";

        /// <summary>
        /// The overwrite alert
        /// </summary>
        public const string OverwriteAlert = "User has overwrite the alert";

        /// <summary>
        /// The sharing alert changes
        /// </summary>
        public const string SharingAlertChanges = "User made changes in alert sharing";

        /// <summary>
        /// The remove mapped dossier/sub dossier
        /// </summary>
        public const string RemoveMappedDossierSubDossier = "User removed the mapped dossier/subdossier";

        #endregion
    }
}
