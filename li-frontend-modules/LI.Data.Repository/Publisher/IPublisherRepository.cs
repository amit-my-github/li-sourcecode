using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Publisher repository interface.
    /// </summary>
    public interface IPublisherRepository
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
        /// Gets the publication titles.
        /// </summary>
        /// <returns>Returns the publication titles.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<PublicationTitleDTO> GetPublicationTitles();

        /// <summary>
        /// Gets publisher by company Identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the publisher data based on company identifier.</returns>
        PublisherDTO GetPublisherByCompanyId(int companyId);

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns Publisher dto
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<Entity.Publisher> GetPublishers();

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set of publisher based on companyid
        /// </returns>
        DataSet GetPublishers(int companyId);

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>
        /// Returns result set of publisher based on company identifier 
        /// </returns>
        DataSet GetPublishersByCompany(int id);

        /// <summary>
        /// Gets publisher by user Identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the publisher data based on user identifier.
        /// </returns>
        PublisherDTO GetPublisherByUserId(int userId);

        /// <summary>
        /// Gets all publishers.
        /// </summary>
        /// <returns>
        /// Returns List of publishers
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublisherDTO> GetAllPublishers();

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>Returns publisher name</returns>
        string GetPublisherName(int? publisherId);

        /// <summary>
        /// Gets the publisher name for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns publisher name list.
        /// </returns>
        ICollection<string> GetPublisherNameForAutoComplete(string prefix);

        /// <summary>
        /// Gets the unique access codes.
        /// </summary>
        /// <returns>
        /// Returns unique access codes.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetUniqueAccessCodes();

        /// <summary>
        /// Gets the publishers for academic bookshop.
        /// </summary>
        /// <returns>Returns the publishers for academic bookshop.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetPublishersForAcademicBookshop();

        #endregion
    }
}

