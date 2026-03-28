using LI.BusinessLayer.AcademicBookshop.Data;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the academic bookshop mail sender.
    /// </summary>
    public interface IBookshopMailSender : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Sends the order confirmation mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        void SendOrderConfirmationMail(BookshopOrderDetails bookshopOrderDetails);

        /// <summary>
        /// Sends the payment confirmation mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        void SendPaymentConfirmationMail(BookshopOrderDetails bookshopOrderDetails);

        /// <summary>
        /// Sends the payment failed email.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        void SendPaymentFailedEmail(BookshopOrderDetails bookshopOrderDetails);

        /// <summary>
        /// Sends the incomplete order mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        void SendIncompleteOrderMail(BookshopOrderDetails bookshopOrderDetails);

        /// <summary>
        /// Sends the book order report.
        /// </summary>
        /// <param name="toEmails">To emails.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="ccEmails">Cc emails.</param>
        /// <param name="templateKey">The template key.</param>
        /// <returns>
        /// <c>true</c> if success; otherwise, <c>false</c>.
        /// </returns>
        bool SendBookOrderReport(string toEmails, string cultureCode, byte[] reportData, string fileName, string ccEmails, string templateKey);

        #endregion
    }
}