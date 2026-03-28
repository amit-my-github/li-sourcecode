using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher sso list provider test class
    /// </summary>
    [TestClass]
    public class PublisherSsoListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoListProvider _target;

        /// <summary>
        /// The mock sso detail repository
        /// </summary>
        private Mock<ISsoDetailRepository> _mockSsoDetailRepository;

        /// <summary>
        /// The mock publisher sso URL prefix repository
        /// </summary>
        private Mock<IPublisherSsoUrlPrefixRepository> _mockPublisherSsoUrlPrefixRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSsoDetailRepository = new Mock<ISsoDetailRepository>();
            _mockSsoDetailRepository.SetupAllProperties();
            _mockPublisherSsoUrlPrefixRepository = new Mock<IPublisherSsoUrlPrefixRepository>();
            _mockPublisherSsoUrlPrefixRepository.SetupAllProperties();
            _target = new PublisherSsoListProvider(SubSiteCode.LegalIntelligence, _mockSsoDetailRepository.Object, _mockPublisherSsoUrlPrefixRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: tests publisher sso list display.
        /// Expectation: returns publisher sso list.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoListTest()
        {
            //Arrange
            _mockSsoDetailRepository.Setup(x => x.GetPublisherSsoList(It.IsAny<int>(), It.IsAny<int>())).Returns(SsoData);
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.GetPublisherSsoUrlPrefixList(It.IsAny<List<long>>())).Returns(SsoUrlPrefixData);
            _mockSsoDetailRepository.Setup(x => x.GetTotalPublisherSso()).Returns(PublisherSsoResponseData.TotalResult);
            
            //Act
            var actual = _target.GetPublisherSsoList(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.PublisherSsoList.Count, PublisherSsoResponseData.PublisherSsoList.Count);
            Assert.AreEqual(actual.TotalResult, PublisherSsoResponseData.TotalResult);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher sso response data.
        /// </summary>
        /// <value>
        /// The publisher sso response data.
        /// </value>
        public static PublisherSsoListResponse PublisherSsoResponseData
        {
            get
            {
                var ssoList = new List<PublisherSsoListItem>();
                var urlPrefixlist = new List<string> { "https", "http" };
                var publisherSso = new PublisherSsoListItem
                {
                    Id = 1,
                    Name = "test",
                    Protocol = PublisherSsoRequestProtocol.HttpGet,
                    Status = true,
                    UrlPrefixes = urlPrefixlist,
                };
                ssoList.Add(publisherSso);
                var publisherSso1 = new PublisherSsoListItem
                {
                    Id = 2,
                    Name = "test2",
                    Protocol = PublisherSsoRequestProtocol.HttpPost,
                    Status = true,
                    UrlPrefixes = urlPrefixlist,
                };
                ssoList.Add(publisherSso1);
                var publisherSsolist = new PublisherSsoListResponse
                {
                    TotalResult = 2
                };
                publisherSsolist.PublisherSsoList.AddRange(ssoList);
                return publisherSsolist;
            }
        }

        /// <summary>
        /// Gets the sso Url prefix data.
        /// </summary>
        /// <value>
        /// The sso Url prefix data.
        /// </value>
        private static List<Data.Entity.PublisherSSOURLPrefix> SsoUrlPrefixData
        {
            get
            {
                return new List<Data.Entity.PublisherSSOURLPrefix>
                {
                    new Data.Entity.PublisherSSOURLPrefix {ID = 1 ,DocURLPrefix = "localhost",SSOID = 1},
                    new Data.Entity.PublisherSSOURLPrefix {ID = 2 ,DocURLPrefix = "localhost1",SSOID = 1},
                };
            }

        }

        /// <summary>
        /// Gets the sso data.
        /// </summary>
        /// <value>
        /// The sso data.
        /// </value>
        private static List<Data.Entity.SSODetail> SsoData
        {
            get
            {
                return new List<Data.Entity.SSODetail>
                {
                    new Data.Entity.SSODetail {ID = 1, Name = "test sso", Enabled = true, PublisherSSOURLPrefixes =SsoUrlPrefixData},
                    new Data.Entity.SSODetail {ID = 2, Name = "test sso1", Enabled = true, PublisherSSOURLPrefixes =SsoUrlPrefixData},
                };

            }
        }

        #endregion
    }
}
