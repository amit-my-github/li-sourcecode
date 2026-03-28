using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert Writer test class
    /// </summary>
    [TestClass]
    public class AlertWriterRequestAuthorizationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertWriterRequestAuthorization _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>

        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertWriterRequestAuthorization(subSiteCode, _mockAlertAuthorization.Object, _mockDossierAuthorization.Object, _mockAlertRepository.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test is verifying dossier authorization access condition.
        /// Expectation: Returns status should be no access.
        /// </summary>
        [TestMethod]
        public void SaveAlertAuthorizeDossierAccessTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Dossier,
                UserId = 1,
                SearchInformation = new SearchInformation { DossierId = 1 }
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test is verifying alert max limit reach condition.
        /// Expectation: Returns status should be MaxLimitReached.
        /// </summary>
        [TestMethod]
        public void MaxLimitReachedTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic
            };
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsCountByUserId(It.IsAny<int>())).Returns(1001);

            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying edit search profile no access condition test.
        /// Expectation:Expected result status should be No Access.
        /// </summary>
        [TestMethod]
        public void AlertNoAccessTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                UserId = 1,
                IsEditSearchProfile = true
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);


            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying edit mode test.
        /// Expectation: Expected result status should be valid.
        /// </summary>
        [TestMethod]
        public void EditAlertTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                UserId = 1,
                IsEdit = true
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);


            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying edit mode alert no access condition test.
        /// Expectation: Expected result status should be duplicate name.
        /// </summary>
        [TestMethod]
        public void EditAlertNoAccessTest()
        {
            //Arrange 
            var request = new SaveAlertRequest
            {
                Name = "Alert-1",
                Remarks = "This is tested",
                SearchType = SearchType.Basic,
                UserId = 1,
                IsEdit = true
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);


            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying duplicate name condition in edit search profile test.
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void SearchProfileDuplicateNameTest()
        {
            //Arrange
            var alertInformation = new AlertDTO
            {
                SearchType = SearchType.Basic,
                Name = "Alert-x"
            };
            var request = new SaveAlertRequest
            {
                ExcludedFilters = new List<string> { "IssuingInstitution_HF:0|000_Europese Parlement" },
                Name = "Alert-1",
                Frequency = "D",
                IsEditSearchProfile = true,
                SearchType = SearchType.Basic,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                Id = 1
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockAlertRepository.Setup(x => x.IsAlertExist(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertInformation(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInformation);
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying edit search profile test.
        /// Expectation: Expected response should be valid.
        /// </summary>
        [TestMethod]
        public void SearchProfileTest()
        {
            //Arrange
            var request = new SaveAlertRequest
            {
                ExcludedFilters = new List<string> { "IssuingInstitution_HF:0|000_Europese Parlement" },
                Name = "Alert-1",
                Frequency = "D",
                IsEditSearchProfile = true,
                SearchType = SearchType.Basic,
                UserId = 1,
                SearchInformation = new SearchInformation(),
                Id = 1
            };
            request.Filters.AddRange(new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" });
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.AuthorizeRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual, "Response status should be same");
        }

        #endregion

    }
}
