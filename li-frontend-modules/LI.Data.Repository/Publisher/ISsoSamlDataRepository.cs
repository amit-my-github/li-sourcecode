using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the sso saml data repository.
    /// </summary>
    public interface ISsoSamlDataRepository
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
        /// Deletes the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void Delete(long ssoId); 

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details
        /// </returns>
        ICollection<SSOSAMLData> GetSsoSamlBySsoId(long ssoId);

        /// <summary>
        /// Adds the publisher sso smal data.
        /// </summary>
        /// <param name="ssoSamlDataList">The sso saml data.</param>
        void Add(ICollection<SSOSAMLData> ssoSamlDataList);

        /// <summary>
        /// Gets the saml data.
        /// </summary>
        /// <returns>
        /// Returns sso saml data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetSamlData();

        #endregion
    }
}
