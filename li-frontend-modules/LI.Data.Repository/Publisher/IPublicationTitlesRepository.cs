using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{
	/// <summary>
	/// Interface for the publication titles.
	/// </summary>
	public interface IPublicationTitlesRepository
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
		/// Gets the publication title details by publisher identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		/// <param name="isSubSiteCodeMapping">if set to <c>true</c> [is sub site code mapping].</param>
		/// <param name="ids">The ids.</param>
		/// <returns>
		/// Returns result set of publication title
		/// </returns>
		DataSet GetPublicationTitleDetailsByPublisher(int companyId, int subSiteId, bool isSubSiteCodeMapping, ICollection<int> ids);


		/// <summary>
		/// Gets the publication title details by publisher.
		/// </summary>
		/// <param name="ids">The ids.</param>
		/// <param name="accessCodeIds">The access code ids.</param>
		/// <returns>
		/// Returns result set of publication title
		/// </returns>
		DataSet GetPublicationTitleDetailsByPublisher(ICollection<int> ids, ICollection<int> accessCodeIds);

		/// <summary>
		/// Gets the export data.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="subSiteId">The sub site identifier.</param>
		/// <returns>
		/// Returns publication data for export
		/// </returns>
		DataSet GetExportData(int id, int subSiteId);

		/// <summary>
		/// Gets the names of the publication.
		/// </summary>
		/// <param name="ids">The ids.</param>
		/// <returns>
		/// Returns publication names
		/// </returns>
		ICollection<string> GetPublicationNames(ICollection<int> ids);

		/// <summary>
		/// Gets the publication display codes.
		/// </summary>
		/// <param name="ids">The ids.</param>
		/// <returns>
		/// Returns publication display codes
		/// </returns>
		ICollection<string> GetPublicationDisplayCodes(ICollection<int> ids);

		/// <summary>
		/// Gets the publication titles by company identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="publisherId">The publisher identifier.</param>
		/// <returns>
		/// Returns publication titles.
		/// </returns>
		DataSet GetPublicationTitlesByCompanyId(int companyId, int publisherId);

		/// <summary>
		/// Gets the publications.
		/// </summary>
		/// <returns>Return publications title</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		ICollection<PublicationTitleDTO> GetPublications();

		/// <summary>
		/// Gets the content of the publication titles for current.
		/// </summary>
		/// <param name="publicationTitleId">The publication title identifier.</param>
		/// <returns></returns>
		ICollection<string> GetPublicationTitlesForCurrentContent(ICollection<int> publicationTitleId);

		/// <summary>
		/// Gets the unique publication titles by publisher.
		/// </summary>
		/// <param name="publicationIds">The publication ids.</param>
		/// <param name="accessCodeId">The access code identifier.</param>
		/// <param name="displayCode">The display code.</param>
		/// <returns>
		/// Returns Data set
		/// </returns>
		DataSet GetUniquePublicationTitlesByPublisher(ICollection<int> publicationIds, int accessCodeId, string displayCode);

		/// <summary>
		/// Gets the publication titles details.
		/// </summary>
		/// <param name="publisherIds">The publisher ids.</param>
		/// <returns>
		/// Returns publication titles details.
		/// </returns>
		DataSet GetPublicationTitlesDetails(ICollection<int> publisherIds);

		/// <summary>
		/// Gets the decaf access code count.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <param name="siteId">The site identifier.</param>
		/// <returns>
		/// Returns the count of decaf access code
		/// </returns>
		int GetDecafAccessCodeCount(int companyId, int userId, int siteId);

		/// <summary>
		/// Gets the library collection publication titles.
		/// </summary>
		/// <param name="publisherId">The publisher identifier.</param>
		/// <returns>
		/// Returns library collection publication titles
		/// </returns>
		ICollection<string> GetLibraryCollectionPublicationTitles(int publisherId);

		/// <summary>
		/// Gets the library collection publication titles.
		/// </summary>
		/// <param name="publisherName">Name of the publisher.</param>
		/// <returns>
		/// Returns library collection publication titles
		/// </returns>
		ICollection<PublicationTitleDTO> GetLibraryCollectionPublicationTitles(string publisherName);

        /// <summary>
        /// Gets the library collection publication titles.
        /// </summary>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        /// <returns>
        /// Returns library collection publication titles
        /// </returns>
        ICollection<PublicationTitleDTO> GetLibraryCollectionPublicationTitles(ICollection<int> publicationTitleIds);

        /// <summary>
        /// Gets the library collection publication titles.
        /// </summary>
        /// <param name="publicationTitleId">The publication title identifier.</param>
        /// <returns>
        /// Returns library collection publication titles
        /// </returns>
        PublicationTitleDTO GetLibraryCollectionPublicationTitlesById(int publicationTitleId);

		/// <summary>
		/// Gets the publication titles data.
		/// </summary>
		/// <param name="publisherIds">The publisher ids.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="publicationTitleId">The publication title identifier.</param>
		/// <param name="subSiteId">The subSite identifier.</param>
		/// <returns>
		/// Returns publication tiles data.
		/// </returns>
		DataSet GetPublicationTitlesData(ICollection<int> publisherIds, int companyId, int publicationTitleId, int subSiteId);

		/// <summary>
		/// Gets the name of the publication.
		/// </summary>
		/// <param name="publicationId">The publication identifier.</param>
		/// <returns>
		/// Returns publication name.
		/// </returns>
		string GetPublicationName(int publicationId);

		#endregion
	}
}