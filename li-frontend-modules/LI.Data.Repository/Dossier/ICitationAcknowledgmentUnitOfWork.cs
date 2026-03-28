using LI.Data.Repository.Citation;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
	/// <summary>
	/// Citation acknowledgment unit of work
	/// </summary>
	public interface ICitationAcknowledgmentUnitOfWork
	{
		#region Properties

		/// <summary>
		/// Gets the dossier document repository.
		/// </summary>
		/// <value>
		/// The dossier document repository.
		/// </value>
		IDossierDocRepository DossierDocRepository { get; }

		/// <summary>
		/// Gets the citation acknowledgment repository.
		/// </summary>
		/// <value>
		/// The citation acknowledgment repository.
		/// </value>
		ICitationAcknowledgmentRepository CitationAcknowledgmentRepository { get; }

		/// <summary>
		/// Gets the application user repository.
		/// </summary>
		/// <value>
		/// The application user repository.
		/// </value>
		IAppUserRepository AppUserRepository { get; }

		/// <summary>
		/// Gets the dossier repository.
		/// </summary>
		/// <value>
		/// The dossier repository.
		/// </value>
		IDossierRepository DossierRepository { get; }

		/// <summary>
		/// Gets the company repository.
		/// </summary>
		/// <value>
		/// The company repository.
		/// </value>
		ICompanyRepository CompanyRepository { get; }

		#endregion
	}
}
