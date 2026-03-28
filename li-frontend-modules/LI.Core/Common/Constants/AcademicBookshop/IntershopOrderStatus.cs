namespace LI.Core.Common.Constants.AcademicBookshop
{
    /// <summary>
    /// Intershop order status
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public static class IntershopOrderStatus
    {
        #region Constants

        /// <summary>
        /// The pending status set when order is created but not paid.
        /// </summary>
        public const string Pending = "pending";

        /// <summary>
        /// The new status set when order is created, paid but waiting for send to SAP.
        /// </summary>
        public const string New = "new";

        /// <summary>
        /// The in progress set when order created, paid and sent to SAP successfully
        /// </summary>
        public const string InProgress = "in progress";

        /// <summary>
        /// The manual intervention needed
        /// </summary>
        public const string ManualInterventionNeeded  = "manual intervention needed";

        /// <summary>
        /// The export failed
        /// </summary>
        public const string ExportFailed = "export failed";

        /// <summary>
        /// The payment canceled
        /// </summary>
        public const string PaymentCanceled  = "payment canceled";

        #endregion
    }
}
