using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Citation;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Citation
{
	/// <summary>
	/// Citation email sender test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class CitationEmailSenderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private ICitationEmailSender _target;

		/// <summary>
		/// The mock citation acknowledgment repository
		/// </summary>
		private Mock<ICitationAcknowledgmentRepository> _mockCitationAcknowledgmentRepository;

		/// <summary>
		/// The mock web dav request handler
		/// </summary>
		private Mock<IDossierPermalink> _mockDossierPermalink;

		/// <summary>
		/// The mock mail manager
		/// </summary>
		private Mock<IMailManager> _mockMailManager;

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
		/// Initializes the test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockCitationAcknowledgmentRepository = new Mock<ICitationAcknowledgmentRepository>();
			_mockDossierPermalink = new Mock<IDossierPermalink>();
			_mockMailManager = new Mock<IMailManager>();
			_mockMailManager.SetupAllProperties();
			_target = new CitationEmailSender(SubSiteCode.LegalIntelligence, _mockCitationAcknowledgmentRepository.Object, _mockDossierPermalink.Object, _mockMailManager.Object)
			{
				UiCultureCode = CultureCode.DutchNetherlands
			};
		}

		/// <summary>
		/// Clean up the test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test "SendMail" method with happy flow
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void SendMailTest()
		{
			//Arrange
			var citationAcknowledgement = new CitationAcknowledgment
			{
				Id = 1,
				UserId = 114907,
				UniqueId = "abh2345k-dj45-ju98-y88u-28df0ba06b8e",
				DossierName = "Citation Dossier",
				Status = CitationAcknowledgmentStatus.Pending,
				DateAdded = DateTime.Now,
				UiCultureCode = CultureCode.EnglishUnitedStates,
				WantToCreateDossier = true
			};
			MailData actualMailData = null;
			_mockDossierPermalink.Setup(x => x.GetDossierPermalink(It.IsAny<long>())).Returns("https://localhost/liweb/dossiers/1001");
			_mockDossierPermalink.Setup(x => x.GetCitationPermalink(It.IsAny<string>())).Returns("https://localhost/liweb/dossiers?citationid=45645hrh-34343-frr-3fr3-3fe3d");
			_mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { actualMailData = data; }).Returns(true);
			_mockCitationAcknowledgmentRepository.Setup(x => x.UpdateEmailSentOn(It.IsAny<long>())).Verifiable();

			//Act
			_target.SendMail(citationAcknowledgement,"test@gc.com", 4, 45, Core.Common.Constants.Template.CitationExtractionEmailNotification);

			//Assert
			Assert.IsNotNull(actualMailData);
			Assert.AreEqual("test@gc.com", actualMailData.ToEmail);
			Assert.AreEqual(6, _mockMailManager.Object.TemplatePlaceholders.Count);
			Assert.AreEqual("Citation Dossier", _mockMailManager.Object.TemplatePlaceholders[Core.Common.Constants.Placeholder.DossierName]);
			Assert.AreEqual("4", _mockMailManager.Object.TemplatePlaceholders[Core.Common.Constants.Placeholder.DocumentsCount]);
			Assert.AreEqual(CultureCode.EnglishUnitedStates, _mockMailManager.Object.UiCultureCode);
			_mockDossierPermalink.Verify(x => x.GetDossierPermalink(It.IsAny<long>()), Times.Once);
			_mockDossierPermalink.Verify(x => x.GetCitationPermalink(It.IsAny<string>()), Times.Once);
			_mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
			_mockCitationAcknowledgmentRepository.Verify(x => x.UpdateEmailSentOn(It.IsAny<long>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "SendNoCitationsFoundMail" method with happy flow
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void SendNoCitationsFoundMailTest()
		{
			//Arrange
			MailData actualMailData = null;
			_mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { actualMailData = data; }).Returns(true);


			//Act
			_target.SendNoCitationsFoundMail("test@gc.com", CultureCode.EnglishUnitedStates);

			//Assert
			Assert.IsNotNull(actualMailData);
			Assert.AreEqual("test@gc.com", actualMailData.ToEmail);
			Assert.AreEqual(1, _mockMailManager.Object.TemplatePlaceholders.Count);
			Assert.AreEqual(CultureCode.EnglishUnitedStates, _mockMailManager.Object.UiCultureCode);
			_mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
		}

		#endregion
	}
}
