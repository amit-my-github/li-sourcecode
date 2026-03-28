using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using ContentApiPublisherAccess = LI.Data.Entity.ContentApiPublisherAccess;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Content Api Access Rights Management Test Class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ContentApiAccessRightsManagementTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IContentApiAccessRightsManagement _target;

        /// <summary>
        /// The mock content API whitelisted ip address repository
        /// </summary>
        private Mock<IContentApiWhitelistedIpAddressRepository> _mockContentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The mock content API publisher access repository
        /// </summary>
        private Mock<IContentApiPublisherAccessRepository> _mockContentApiPublisherAccessRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockContentApiPublisherAccessRepository = new Mock<IContentApiPublisherAccessRepository>();
            _mockContentApiWhitelistedIpAddressRepository = new Mock<IContentApiWhitelistedIpAddressRepository>();
            InitializeTest();
            _target = new ContentApiAccessRightsManagement(SubSiteCode.LegalIntelligence, _mockContentApiWhitelistedIpAddressRepository.Object, _mockContentApiPublisherAccessRepository.Object)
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
        /// Scenario: The test method is verifying null request test.  
        /// Expectation: Expected result should be invalid response. 
        /// </summary>
        [TestMethod]
        public void SaveIpAddressAccessNullRequestTest()
        {
            //Act
            var actual = _target.SaveIpAddressAccess(null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentApiResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: The test method is verifying null request test.  
        /// Expectation: Expected result should be invalid response. 
        /// </summary>
        [TestMethod]
        public void SavePublisherAccessNullRequestTest()
        {
            //Act
            var actual = _target.SavePublisherAccess(null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentApiResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: The test method is verifying duplicate ip entry in database.  
        /// Expectation: Expected result should be true in response. 
        /// </summary>
        [TestMethod]
        public void DuplicateApiIpAccessCheckTest()
        {
            //Arrange
            var request = new ContentApiIpAddress
            {
                CompanyId = 1,
                IpAddress = "192.168.10.1"
            };
            _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.DuplicateApiIpAccessCheck(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.DuplicateApiIpAccessCheck(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual);
        }


        /// <summary>
        /// Scenario: The test method is verifying content api ip access saving functionality.  
        /// Expectation: Expected result should be successful in response. 
        /// </summary>
        [TestMethod]
        public void SaveIpAddressAccessTest()
        {
            //Arrange 
            var request = new SaveContentApiIpAddressAccessRequest { CompanyId = 1 };
            request.IpAddress.AddRange(new List<string>
            {
                "192.168.10.1","192.168.10.2"
            });
            _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.DeleteIpAddress(It.IsAny<int>())).Verifiable();
            _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.SaveIpAddress(It.IsAny<List<ContentApiWhitelistedIpAddress>>())).Verifiable();

            //Act
            var actual = _target.SaveIpAddressAccess(request);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentApiResponseStatus.Success, actual);
            _mockContentApiWhitelistedIpAddressRepository.Verify(x => x.DeleteIpAddress(It.IsAny<int>()), Times.Once);
            _mockContentApiWhitelistedIpAddressRepository.Verify(x => x.SaveIpAddress(It.IsAny<List<ContentApiWhitelistedIpAddress>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: The test method is verifying content api publisher access saving functionality.  
        /// Expectation: Expected result should be successful in response. 
        /// </summary>
        [TestMethod]
        public void SavePublisherAccessTest()
        {
            //Arrange 
            var request = new SaveContentApiPublisherAccessRequest { CompanyId = 1 };
            request.Publishers.AddRange(new List<string>
            {
                "Publisher-1","Publisher-2"
            });
            _mockContentApiPublisherAccessRepository.Setup(x => x.DeletePublishers(It.IsAny<int>())).Verifiable();
            _mockContentApiPublisherAccessRepository.Setup(x => x.SavePublishers(It.IsAny<List<ContentApiPublisherAccess>>())).Verifiable();

            //Act
            var actual = _target.SavePublisherAccess(request);
            
            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentApiResponseStatus.Success, actual);
            _mockContentApiPublisherAccessRepository.Verify(x => x.DeletePublishers(It.IsAny<int>()), Times.Once);
            _mockContentApiPublisherAccessRepository.Verify(x => x.SavePublishers(It.IsAny<List<ContentApiPublisherAccess>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: The test method is verifying content api publisher access removing functionality.  
        /// Expectation: Expected result should be access removed successfully in response. 
        /// </summary>
        [TestMethod]
        public void RemovePublisherAccessTest()
        {
            //Arrange 
            var request = new SaveContentApiPublisherAccessRequest { CompanyId = 1 };
            _mockContentApiPublisherAccessRepository.Setup(x => x.DeletePublishers(It.IsAny<int>())).Verifiable();
            
            //Act
            var actual = _target.SavePublisherAccess(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentApiResponseStatus.ContentApiPublisherAccessRemovedSuccessfully, actual);
            _mockContentApiPublisherAccessRepository.Verify(x => x.DeletePublishers(It.IsAny<int>()), Times.Once);
            
        }

        /// <summary>
        /// Scenario: The test method is verifying content api ip access removing functionality.  
        /// Expectation: Expected result should be access removed successfully in response. 
        /// </summary>
        [TestMethod]
        public void RemoveIpAddressAccessTest()
        {
            //Arrange 
            var request = new SaveContentApiIpAddressAccessRequest { CompanyId = 1 };
           _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.DeleteIpAddress(It.IsAny<int>())).Verifiable();
           
            //Act
            var actual = _target.SaveIpAddressAccess(request);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ContentApiResponseStatus.ContentApiIpAccessRemovedSuccessfully, actual);
            _mockContentApiWhitelistedIpAddressRepository.Verify(x => x.DeleteIpAddress(It.IsAny<int>()), Times.Once);
        }

        #endregion
    }
}
