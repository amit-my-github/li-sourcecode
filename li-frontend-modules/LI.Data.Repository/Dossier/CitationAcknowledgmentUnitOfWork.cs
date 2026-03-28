using LI.Data.Repository.Citation;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
	/// <summary>
	/// Citation acknowledgment unit of work
	/// </summary>
	/// <seealso cref="ICitationAcknowledgmentUnitOfWork" />
	/// <seealso cref="CitationAcknowledgmentUnitOfWork" />
	public class CitationAcknowledgmentUnitOfWork : ICitationAcknowledgmentUnitOfWork
	{
		#region Member variables

		/// <summary>
		/// Gets the dossier document repository.
		/// </summary>
		/// <value>
		/// The dossier document repository.
		/// </value>
		private readonly IDossierDocRepository _dossierDocRepository;

		/// <summary>
		/// Gets the citation acknowledgment repository.
		/// </summary>
		/// <value>
		/// The citation acknowledgment repository.
		/// </value>
		private readonly ICitationAcknowledgmentRepository _citationAcknowledgmentRepository;

		/// <summary>
		/// Gets the application user repository.
		/// </summary>
		/// <value>
		/// The application user repository.
		/// </value>
		private readonly IAppUserRepository _appUserRepository;

		/// <summary>
		/// The dossier repository
		/// </summary>
		private readonly IDossierRepository _dossierRepository;

		/// <summary>
		/// The company repository
		/// </summary>
		private readonly ICompanyRepository _companyRepository;

		#endregion

		#region Properties

		/// <summary>
		/// Gets the dossier document repository.
		/// </summary>
		/// <value>
		/// The dossier document repository.
		/// </value>
		public IDossierDocRepository DossierDocRepository => _dossierDocRepository;

		/// <summary>
		/// Gets the citation acknowledgment repository.
		/// </summary>
		/// <value>
		/// The citation acknowledgment repository.
		/// </value>
		public ICitationAcknowledgmentRepository CitationAcknowledgmentRepository => _citationAcknowledgmentRepository;

		/// <summary>
		/// Gets the application user repository.
		/// </summary>
		/// <value>
		/// The application user repository.
		/// </value>
		public IAppUserRepository AppUserRepository => _appUserRepository;

		/// <summary>
		/// Gets the dossier repository.
		/// </summary>
		/// <value>
		/// The dossier repository.
		/// </value>
		public IDossierRepository DossierRepository => _dossierRepository;

		/// <summary>
		/// Gets the company repository.
		/// </summary>
		/// <value>
		/// The company repository.
		/// </value>
		public ICompanyRepository CompanyRepository => _companyRepository;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CitationAcknowledgmentUnitOfWork" /> class.
		/// </summary>
		/// <param name="dossierDocRepository">The dossier document repository.</param>
		/// <param name="citationAcknowledgmentRepository">The citation acknowledgment repository.</param>
		/// <param name="appUserRepository">The application user repository.</param>
		/// <param name="dossierRepository">The dossier repository.</param>
		/// <param name="companyRepository">The company repository.</param>
		public CitationAcknowledgmentUnitOfWork(IDossierDocRepository dossierDocRepository, ICitationAcknowledgmentRepository citationAcknowledgmentRepository, IAppUserRepository appUserRepository, IDossierRepository dossierRepository, ICompanyRepository companyRepository)
		{
			_dossierDocRepository = dossierDocRepository;
			_citationAcknowledgmentRepository = citationAcknowledgmentRepository;
			_appUserRepository = appUserRepository;
			_dossierRepository = dossierRepository;
			_companyRepository = companyRepository;
		}

		#endregion
	}
}
