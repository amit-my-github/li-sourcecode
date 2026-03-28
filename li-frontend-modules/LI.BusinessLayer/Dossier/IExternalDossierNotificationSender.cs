using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the external dossier notification sender.
    /// </summary>
    public interface IExternalDossierNotificationSender : IBusinessBase
    {


        /// <summary>
        /// Sends the status change notification to user.
        /// </summary>
        /// <param name="sharedId">The shared identifier.</param>
        /// <param name="approvalStatus">The approval status.</param>
        /// <param name="globalPlaceholders">The global placeholders.</param>
        /// <returns>
        /// Returns status whether mail sent to user or not 
        /// </returns>
        bool SendStatusChangeNotificationToUser(long sharedId, string approvalStatus, Dictionary<string, string> globalPlaceholders);
    }
}   