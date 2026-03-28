using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Archive dossier cleaner test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ArchiveDossierCleanerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IArchiveDossierCleaner _target;

        /// <summary>
        /// The mock delete dossier manager
        /// </summary>
        private Mock<IDeleteDossierManager> _mockDeleteDossierManager;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDeleteDossierManager = new Mock<IDeleteDossierManager>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _target = new ArchiveDossierCleaner(SubSiteCode.DefaultSubSiteCode, _mockDossierRepository.Object, _mockDeleteDossierManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "Cleanup" method for clean-up the archive dossiers.
        /// Expectation: Response should be Success.
        /// </summary>
        [TestMethod]
        public void CleanupArchiveDossierTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetArchiveDossiersFromPastYears()).Returns(Dossiers);
            _mockDeleteDossierManager.SetupSequence(x => x.DeleteDossiers(It.IsAny<DeleteDossierRequest>())).Returns(ResponseStatus.Success).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.Cleanup();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test "Cleanup" method clean-up the archive dossiers with exception handling.
        /// Expectation: Should throw Exception type exception.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ExceptionHandlingTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            var innerException = new Exception("Test");
            _mockDossierRepository.Setup(x => x.GetArchiveDossiersFromPastYears()).Returns(Dossiers);
            _mockDeleteDossierManager.SetupSequence(x => x.DeleteDossiers(It.IsAny<DeleteDossierRequest>())).Returns(ResponseStatus.Success).Throws(new Exception("", innerException));

            //Act
            var actual = _target.Cleanup();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test "Cleanup" method for clean-up the archive dossiers when no data is there.
        /// Expectation: Response status should be no data found.
        /// </summary>
        [TestMethod]
        public void CleanupWithNoDataTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoDataFound;
            _mockDossierRepository.Setup(x => x.GetArchiveDossiersFromPastYears()).Returns(new List<DossierDTO>());

            //Act
            var actual = _target.Cleanup();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        private static ICollection<DossierDTO> Dossiers => new List<DossierDTO>
        {
            new DossierDTO
            {
                ID = 1984,
                Name = "Test1 Dossier",
                UserID = 1

            },
            new DossierDTO
            {
                ID = 1985,
                Name = "Test2 Dossier",
                UserID = 1
            },
            new DossierDTO
            {
                ID = 1986,
                Name = "Test3 Dossier",
                UserID = 1
            }
            , new DossierDTO
            {
                ID = 1987,
                Name = "Test4 Dossier",
                UserID = 2
            }
        };

        #endregion
    }
}
