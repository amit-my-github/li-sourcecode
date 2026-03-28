using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the publication title repository.
    /// </summary>
    public interface IPublicationTitleRepository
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
        /// Gets the publication titles with publisher.
        /// </summary>
        /// <returns>
        /// Returns publication titles
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublicationTitleDTO> GetPublicationTitlesWithPublisher();

        /// <summary>
        /// Gets the access code public source mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access code public source mapping
        /// </returns>
        DataSet GetAccessCodePublicSourceMapping(int companyId, int? subSiteId);

        /// <summary>
        /// Gets the excluded sources identifier.
        /// </summary>
        /// <returns>
        /// Returns excluded sources id.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetExcludedSourcesId();

        /// <summary>
        /// Gets the public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns public source data.</returns>
        DataSet GetPublicSources(int subSiteId, int companyId);

        /// <summary>
        /// Gets all public sources data.
        /// </summary>
        /// <returns>Returns all public sources data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetAllPublicSourcesData();

        /// <summary>
        /// Gets the company publication access detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company publication access detail
        /// </returns>
        ICollection<CompanyAccessDTO> GetCompanyPublicationAccessDetail(int publisherId);

        /// <summary>
        /// Gets the company free publication access detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company free publication access detail
        /// </returns>
        ICollection<ExcludedPublicSourceDTO> GetCompanyFreePublicationAccessDetail(int publisherId);

        /// <summary>
        /// Gets the display codes for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns display code list.
        /// </returns>
        ICollection<string> GetDisplayCodesForAutoComplete(string prefix);

        /// <summary>
        /// Gets the publication titles by access code ids.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns publication title by access code ids.
        /// </returns>
        DataSet GetPublicationTitlesByAccessCodeIds(ICollection<int> accessCodeIds);

        /// <summary>
        /// Gets the company publication access for publisher admin.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns company publication access for publisher admin
        /// </returns>
        ICollection<CompanyAccessDTO> GetCompanyPublicationAccessForPublisherAdmin(int publisherId);

        /// <summary>
        /// Gets the publication title access detail.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>
        /// Publication title access details
        /// </returns>
        ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetail(ICollection<int> publisherIds);

        #endregion
    }
}
