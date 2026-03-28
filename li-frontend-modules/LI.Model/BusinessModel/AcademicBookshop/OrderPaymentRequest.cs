namespace LI.Model.BusinessModel.AcademicBookshop
{
    /// <summary>
    /// Order payment request class
    /// </summary>
    public class OrderPaymentRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the bank code.
        /// </summary>
        /// <value>
        /// The bank code.
        /// </value>
        public string BankCode { get; set; }

        #endregion
    }
}