using RabbitMQ.Client;

namespace LI.BusinessLayer.Messaging.Core
{
    /// <summary>
    /// Interface for the connection factory.
    /// </summary>
    public interface IConnectionFactory
    {
        /// <summary>
        /// Gets connection factory instance.
        /// </summary>
        /// <returns>Returns connection factory</returns>
#pragma warning disable CS3002 // Return type is not CLS-compliant
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ConnectionFactory GetFactory();
#pragma warning restore CS3002 // Return type is not CLS-compliant
    }
}
