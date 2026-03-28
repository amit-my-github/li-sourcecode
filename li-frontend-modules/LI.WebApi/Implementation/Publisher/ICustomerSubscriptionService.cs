using LI.WebApi.Models.Version2.Publisher;

namespace LI.WebApi.Implementation.Publisher
{
    /// <summary>
    /// Interface for the customer subscription service.
    /// </summary>
    public interface ICustomerSubscriptionService : IImplementationBase
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance is authorized.
        /// </summary>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        string IsAuthorized();

        /// <summary>
        /// Gets the customers.
        /// </summary>
        /// <returns>
        /// Returns customers.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        CustomerSubscriptionResponse GetCustomers();

        /// <summary>
        /// Gets the publication titles by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publication titles.
        /// </returns>
        PublicationSubscriptionResponse GetPublicationTitlesByCompanyId(int companyId);

        #endregion
    }
}