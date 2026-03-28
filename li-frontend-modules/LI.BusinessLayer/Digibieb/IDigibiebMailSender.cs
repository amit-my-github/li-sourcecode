using LI.Model.BusinessModel.General;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the digibieb mail sender.
    /// </summary>
    public interface IDigibiebMailSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the mail to customer.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="digibiebBook">The digibieb book.</param>
        /// <param name="emailTemplate">The email template.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        void SendMailtoCustomer(string email, DigibiebBookEmail digibiebBook, EmailTemplate emailTemplate, string publisherName);

        /// <summary>
        /// Sends the mail to publisher.
        /// </summary>
        /// <param name="publisherEmail">The publisher email.</param>
        /// <param name="digibiebBook">The digibieb book.</param>
        /// <param name="emailTemplate">The email template.</param>
        void SendMailtoPublisher(string publisherEmail, DigibiebBookEmail digibiebBook, EmailTemplate emailTemplate);

        /// <summary>
        /// Sends the report to publisher.
        /// </summary>
        /// <param name="publisherEmail">The publisher email.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="monthlySaleReport">The CSV attachment.</param>
        void SendReportToPublisher(string publisherEmail, string cultureCode, byte[] monthlySaleReport);

        #endregion
    }
}
