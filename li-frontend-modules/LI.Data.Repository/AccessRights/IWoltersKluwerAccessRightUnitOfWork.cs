using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AccessRights
{
    /// <summary>
    /// Interface for the access right unit of work.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    public interface IWoltersKluwerAccessRightUnitOfWork
	{
		#region Properties

		/// <summary>
		/// Gets the application user repository.
		/// </summary>
		/// <value>
		/// The application user repository.
		/// </value>
		IAppUserRepository AppUserRepository { get; }

		/// <summary>
		/// Gets the company access repository.
		/// </summary>
		/// <value>
		/// The company access repository.
		/// </value>
		ICompanyAccessRepository CompanyAccessRepository { get; }
				
		/// <summary>
		/// The company repository
		/// </summary>
		ICompanyRepository CompanyRepository { get; }

		/// <summary>
		/// Gets or sets the company site access repository.
		/// </summary>
		/// <value>
		/// The company site access repository.
		/// </value>
		ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

		/// <summary>
		/// Gets the excluded publisher codes repository.
		/// </summary>
		/// <value>
		/// The excluded publisher codes repository.
		/// </value>
		IExcludedPublisherCodesRepository ExcludedPublisherCodesRepository { get; }
		
		/// <summary>
		/// Gets the publication title code repository.
		/// </summary>
		/// <value>
		/// The publication title code repository.
		/// </value>
		IPublicationTitleCodeRepository PublicationTitleCodeRepository { get; }

		/// <summary>
		/// Gets the pub title contract repository.
		/// </summary>
		/// <value>
		/// The pub title contract repository.
		/// </value>
		IPubTitleContractRepository PublicationTitleContractRepository { get; }
		
		/// <summary>
		/// Gets the publication title repository.
		/// </summary>
		/// <value>
		/// The publication title repository.
		/// </value>
		IPublicationTitleRepository PublicationTitleRepository { get; }

		/// <summary>
		/// Gets the publisher contract repository.
		/// </summary>
		/// <value>
		/// The publisher contract repository.
		/// </value>
		IPublisherContractRepository PublisherContractRepository { get; }

		/// <summary>
		/// Gets the site access code mapping repository.
		/// </summary>
		/// <value>
		/// The site access code mapping repository.
		/// </value>
		ISiteAccessCodeMappingRepository SiteAccessCodeMappingRepository { get; }
				
		/// <summary>
		/// Gets the user access repository.
		/// </summary>
		/// <value>
		/// The user access repository.
		/// </value>
		IUserAccessRepository UserAccessRepository { get; }
		
		/// <summary>
		/// Sets the database connection string.
		/// </summary>
		/// <param name="connectionString">The connection string.</param>
		void SetDatabaseConnectionString(string connectionString);

		#endregion
	}
}