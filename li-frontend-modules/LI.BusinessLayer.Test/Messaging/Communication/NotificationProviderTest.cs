using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Messaging.Communication;
using LI.Data.Entity;
using LI.Data.Repository.Messaging.Communication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Messaging.Communication
{
	/// <summary>
	/// Notification provider test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class NotificationProviderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private INotificationProvider _target;

		/// <summary>
		/// The mock notification repository
		/// </summary>
		private Mock<INotificationRepository> _mockNotificationRepository;

		/// <summary>
		/// The mock dossier permalink
		/// </summary>
		private Mock<IDossierPermalink> _mockDossierPermalink;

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
			_mockNotificationRepository = new Mock<INotificationRepository>();
			_mockDossierPermalink = new Mock<IDossierPermalink>();
			_target = new NotificationProvider(SubSiteCode.LegalIntelligence, _mockNotificationRepository.Object, _mockDossierPermalink.Object)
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
		/// Scenario: Test GetNotificationsByUser method. 
		/// Expectation: Result should not be null and as expected.
		///</summary>
		[TestMethod]
		public void GetNotificationsByUserTest()
		{
			//Arrange
			_mockNotificationRepository.Setup(x => x.GetNotificationsByUser(It.IsAny<int>())).Returns(new List<Notification>
			{
				new Notification
				{
					Id = 1,
					NotificationType = NotificationType.News,
					UserId = 1,
					DateAdded = DateTime.Now.AddHours(-2)
				},
				new Notification
				{
					Id = 2,
					NotificationType = NotificationType.News,
					UserId = 1,
					DateAdded = DateTime.Now.AddHours(-1)
				},
				new Notification
				{
					Id = 3,
					NotificationType = "DUMMY",
					UserId = 1,
					DateAdded = DateTime.Now.AddHours(-1)
				},
				new Notification
				{
					Id = 4,
					NotificationType = NotificationType.CitationDossier,
					Data = "{\"DossierId\":1,\"DossierName\":\"D1\"}",
					UserId = 1,
					DateAdded = DateTime.Now.AddHours(-1)
				}
			});
			_mockNotificationRepository.Setup(x => x.MarkAsNotified(It.IsAny<ICollection<long>>())).Verifiable();
			_mockDossierPermalink.Setup(x => x.GetDossierPermalink(It.IsAny<long>())).Returns("https://localhost/LIWeb/dossiers/1");
			const int userId = 1;

			//Act
			var actual = _target.GetNotificationsByUser(userId, true);

			//Assert
			Assert.AreEqual(2, actual.Count);
			Assert.AreEqual(MessageType.Redirect, actual.ElementAt(0).MessageType);
			Assert.AreEqual("https://localhost/LIWeb/personalhome", actual.ElementAt(0).RedirectUrl);
			Assert.AreEqual(MessageType.Redirect, actual.ElementAt(1).MessageType);
			Assert.AreEqual("https://localhost/LIWeb/dossiers/1", actual.ElementAt(1).RedirectUrl);
			_mockNotificationRepository.Verify(x => x.MarkAsNotified(It.IsAny<ICollection<long>>()), Times.Once);
		}

		#endregion
	}
}