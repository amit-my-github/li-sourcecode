using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Remove sharing notification helper test class
    /// </summary>
    [TestClass]
    public class RemoveSharingNotificationHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IRemoveSharingNotificationHelper _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockSharedDossierRepository.SetupAllProperties();
            _target = new RemoveSharingNotificationHelper("LI", _mockDossierRepository.Object, _mockSharedDossierRepository.Object)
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
        /// Scenario: Get data for mail to shared users
        /// Expectation: Result should not null and data should be as expected
        ///</summary>
        [TestMethod]
        public void GetDataForMailtoSharedUsersTest()
        {
            //Arrange
            const string expectedOwnerEmail = "test@dossier.comx";
            const string expectedOwnerName = "TestUser";
            const string expectedDossierName = "TestDossier";
            _mockDossierRepository.Setup(x => x.GetDossierOwnerInformation(It.IsAny<long>())).Returns(new AppUser { Email = "test@dossier.comx", FullName = "TestUser" });
            _mockDossierRepository.Setup(x => x.GetDossierName(It.IsAny<long>())).Returns("TestDossier");
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUserEmailList(It.IsAny<long>())).Returns(new List<string> { "test@shared.comx", "test@shared1.comx" });

            //Act
            var actual = _target.GetDataForMailToSharedUsers(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDossierName, actual.DossierName, "Dossier names are not equal");
            Assert.AreEqual(expectedOwnerEmail, actual.OwnerEmail, "Owner emails are not equal");
            Assert.AreEqual(expectedOwnerName, actual.OwnerName, "Owner names are not equal");
            Assert.AreEqual(2, actual.SharedUserList.Count, "Shared user counts are not equal");
        }

        /// <summary>
        /// Scenario: Get data for mail to shared users with dossierId zero 
        /// Expectation: Result should not null and data should be as expected
        ///</summary>
        [TestMethod]
        public void GetDataForMailtoSharedUsersWithDossierIdZeroTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetDossierOwnerInformation(It.IsAny<long>())).Returns(new AppUser { Email = "test@dossier.comx", FullName = "TestUser" });
            _mockDossierRepository.Setup(x => x.GetDossierName(It.IsAny<long>())).Returns("TestDossier");
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUserEmailList(It.IsAny<long>())).Returns(new List<string> { "test@shared.comx", "test@shared1.comx" });

            //Act
            var actual = _target.GetDataForMailToSharedUsers(0);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

    }
}