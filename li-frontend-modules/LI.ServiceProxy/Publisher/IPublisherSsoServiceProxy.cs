using LI.Model.BusinessModel.Publisher;
namespace LI.ServiceProxy.Publisher
{
    /// <summary>
    /// Interface for the publisher sso service proxy.
    /// </summary>
    public interface IPublisherSsoServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the publisher sso list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns Publisher sso list response
        /// </returns>
        PublisherSsoListResponse GetPublisherSsoList(int startOffset);

        /// <summary>
        /// Deletes the publisher sso.
        /// </summary>
        /// <param name="id">The sso identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        string DeletePublisherSso(long id);

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Publisher sso
        /// </returns>
        PublisherSso GetPublisherSso(long id);

        /// <summary>
        /// Saves the specified sso data.
        /// </summary>
        /// <param name="ssoData">The sso data.</param>
        /// <returns>Return publisher sso response.</returns>
        SavePublisherSsoResponse Save(PublisherSso ssoData);

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <returns>
        /// Returns publisher sso URL details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        PublisherSso GetPublisherSsoUrlDetails();

        #endregion
    }
}
