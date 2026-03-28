using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Dossier
{
	/// <summary>
	/// Dossier permalink test class
	/// </summary>
	[TestClass]
	public class DossierPermalinkTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private IDossierPermalink _target;

		/// <summary>
		/// The dossier identifier
		/// </summary>
		private const long DossierId = 1;

		/// <summary>
		/// The subdossier identifier
		/// </summary>
		private const long SubDossierId = 1;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the test context.
		/// </summary>
		/// <value>
		/// The test context.
		/// </value>
		[CLSCompliant(false)]
		public TestContext TestContext { get; set; }

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Use TestInitialize to run code before running each test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_target = new DossierPermalink(SubSiteCode.LegalIntelligence)
			{
				UiCultureCode = CultureCode.DutchNetherlands
			};
		}

		/// <summary>
		/// Use TestCleanup to run code after running each test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Get permalink for dossier with dossierId
		/// Expectation: Result permalink should not be null
		/// </summary>
		[TestMethod]
		public void GetDossierPermalinkTest()
		{
			//Arrange 
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
			const string expectedPermalink = "https://localhost/LIWeb/dossiers/1";

			//Act
			var actualPermalink = _target.GetDossierPermalink(DossierId);

			//Assert
			Assert.AreEqual(expectedPermalink, actualPermalink);
		}

		/// <summary>
		/// Scenario: Get permalink for dossier note  with uuid
		/// Expectation: Result permalink should not be null
		/// </summary>
		[TestMethod]
		public void GetDossierNotePermalinkTest()
		{
			//Arrange 
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
			const string uuId = "b421793e-5e5a-4d66-9afc-84d727b883dc";
			const string expectedPermalink = "https://localhost/LIWeb/permalink?dnid=b421793e-5e5a-4d66-9afc-84d727b883dc";

			//Act
			var actualPermalink = _target.GetDossierNotePermalink(uuId);

			//Assert
			Assert.AreEqual(expectedPermalink, actualPermalink);
		}

		/// <summary>
		/// Scenario: Get permalink for sub dossier with dossierId and subDossierId
		/// Expectation: Result permalink should not be null
		/// </summary>
		[TestMethod]
		public void GetSubDossierPermalinkTest()
		{
			//Arrange 
			const string expectedPermalink = "dossiers/1?subdossierid=1";

			//Act
			var actualPermalink = _target.GetSubDossierPermalink(DossierId, SubDossierId);

			//Assert
			Assert.AreEqual(expectedPermalink, actualPermalink);
		}

		/// <summary>
		/// Scenario: Get permalink for document by passing document url
		/// Expectation: Result permalink should not be null
		/// </summary>
		[TestMethod]
		public void GetDocumentPermalinkTest()
		{
			//Arrange 
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
			const string documentUrl = "documents/10201255?srcfrm=Dossiers";
			const string expectedPermalink = "https://localhost/LIWeb/documents/10201255?srcfrm=Dossiers";

			//Act
			var actualPermalink = _target.GetDocumentPermalink(documentUrl);

			//Assert
			Assert.AreEqual(expectedPermalink, actualPermalink);
		}

		/// <summary>
		/// Scenario: Get permalink for citation 
		/// Expectation: Result permalink should not be null
		/// </summary>
		[TestMethod]
		public void GetCitationPermalinkTest()
		{
			//Arrange 
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
			const string citationId = "4477gh-533g-332sss-ytor4-tww56";
			const string expectedPermalink = "https://localhost/LIWeb/dossiers?citationid=4477gh-533g-332sss-ytor4-tww56";

			//Act
			var actualPermalink = _target.GetCitationPermalink(citationId);

			//Assert
			Assert.AreEqual(expectedPermalink, actualPermalink);
		}

		#endregion
	}
}