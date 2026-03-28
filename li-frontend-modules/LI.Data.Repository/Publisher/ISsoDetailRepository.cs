using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the sso detail repository.
    /// </summary>
    public interface ISsoDetailRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publisher sso list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns the publisher sso list
        /// </returns>
        ICollection<SSODetail> GetPublisherSsoList(int startOffset, int pageSize);

        /// <summary>
        /// Gets the total publisher sso.
        /// </summary>
        /// <returns>
        /// Returns total publisher sso count
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetTotalPublisherSso();

        /// <summary>
        /// Deletes the specified sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void Delete(long ssoId);

        /// <summary>
        /// Gets the publisher sso by identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Sso detail
        /// </returns>
        SSODetail GetPublisherSsoById(long ssoId);

        /// <summary>
        /// Edits the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void Edit(SSODetail requestData);

        /// <summary>
        /// Adds the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void Add(SSODetail requestData);

        /// <summary>
        /// Determines whether is publisher sso exist.
        /// </summary>
        /// <param name="ssoName">Name of the sso.</param>
        /// <returns>Returns true if exists; otherwise false</returns>
        bool IsPublisherSsoExist(string ssoName);

        /// <summary>
        /// Gets the publisher sso information.
        /// </summary>
        /// <returns>Return sso details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SsoDetailDTO> GetPublisherSsoInformation();

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns the publisher sso URL details
        /// </returns>
        ICollection<SsoDetailDTO> GetPublisherSsoUrlDetails(long ssoId);

        #endregion
    }
}