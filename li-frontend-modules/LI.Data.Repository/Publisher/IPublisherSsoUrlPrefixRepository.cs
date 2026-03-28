using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publisher sso URL prefix repository.
    /// </summary>
    public interface IPublisherSsoUrlPrefixRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publisher sso URL prefix list.
        /// </summary>
        /// <param name="ssoIds">The sso ids.</param>
        /// <returns>
        /// Returns publisher sso Url prefix List
        /// </returns>
        ICollection<PublisherSSOURLPrefix> GetPublisherSsoUrlPrefixList(List<long> ssoIds);

        /// <summary>
        /// Deletes the URL prefix by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void Delete(long ssoId);

        /// <summary>
        /// Gets the sso URL prefix by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Publisher ssourl prefixes.
        /// </returns>
        ICollection<PublisherSSOURLPrefix> GetSsoUrlPrefixBySsoId(long ssoId);

        /// <summary>
        /// Adds the publisher sso prefixes.
        /// </summary>
        /// <param name="urlPrefix">The URL prefixes.</param>
        void Add(List<PublisherSSOURLPrefix> urlPrefix);

        /// <summary>
        /// Determines whether URL prefix exist.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        /// <returns>returns true if url prefix is true otherwise false.</returns>
        bool IsUrlPrefixExist(List<PublisherSSOURLPrefix> urlPrefix);

        #endregion
    }
}
