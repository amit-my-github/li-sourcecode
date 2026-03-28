using LI.Model.BusinessModel.Publisher;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the publisher contract report provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPublisherContractReportProvider : IBusinessBase
    {

        /// <summary>
        /// Exports the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        byte[] Export(PublisherContractReportRequest requestData);

    }
}