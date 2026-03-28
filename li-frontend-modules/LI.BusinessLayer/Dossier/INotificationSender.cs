using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;


namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Interface for the notification sender.
    /// </summary>
    public interface INotificationSender : IBusinessBase
    {

        /// <summary>
        /// Sends the sharing assigned notification email.
        /// </summary>
        /// <param name="assignedNotificationEmailInfo">The send sharing assigned notification email.</param>
        /// <param name="email">The email.</param>
        void SendSharingAssignedNotificationEmail(SendSharingAssignedNotificationEmail assignedNotificationEmailInfo, string email);

        /// <summary>
        /// Sends the sharing removed notification email.
        /// </summary>
        /// <param name="notificationInfo">The notification info.</param>
        /// <param name="emailAddress">The emailAddress.</param>
        void SendSharingRemovedNotificationEmail(SendSharingRemovedNotificationEmail notificationInfo, string emailAddress);

        /// <summary>
        /// Sends the external company dossier sharing mail.
        /// </summary>
        /// <param name="externalCompanyDossierSharingInfo">The external company dossier sharing information.</param>
        /// <returns>
        /// Returns eresponse status
        /// </returns>
        string SendExternalCompanyDossierSharingMail(ExternalCompanyDossierSharing externalCompanyDossierSharingInfo);

        /// <summary>
        /// Sends the remove white list user domain mail.
        /// </summary>
        /// <param name="removeWhitelistSendMailData">The remove white list send mail data.</param>
        /// <returns></returns>
        bool SendRemoveWhitelistUserDomainMail(SendExternalDossierWhitelistRemoveData removeWhitelistSendMailData);

        /// <summary>
        /// Approvals the notification mail.
        /// </summary>
        /// <param name="approvalNotificationInfo">The approval notification information.</param>
        /// <param name="approver">The approver.</param>
        /// <param name="approvalStatus">The approval status.</param>
        void ApprovalNotificationMail(ExternalCompanyDossierSharing approvalNotificationInfo, string approver, string approvalStatus);

    }
}