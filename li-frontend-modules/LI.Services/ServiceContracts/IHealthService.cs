using LI.Services.DataContracts;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LI.Services.ServiceContracts
{
    /// <summary>
    /// Interface for health service
    /// </summary>
    [ServiceContract]
    public interface IHealthService
    {
        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns>
        /// Return wcf service dependencies information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [OperationContract]
        [WebGet(ResponseFormat = WebMessageFormat.Json, UriTemplate = "GetStatus")]
        HealthStatus GetStatus();
    }
}
