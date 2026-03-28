namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    ///Company Cleanup Dossier class
    /// </summary>
    public class CompanyCleanupDetail
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the type of the name.
        /// </summary>
        /// <value>
        /// The type of the name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the old owner userId.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int OldOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the  old owner email.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string OldOwnerEmail { get; set; }

        /// <summary>
        /// Gets or sets the new owner userId.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int NewUserId { get; set; }

        /// <summary>
        /// Gets or sets the new owner email.
        /// </summary>
        /// <value>
        /// The type of the email.
        /// </value>
        public string NewOwnerEmail { get; set; }
    }
}
