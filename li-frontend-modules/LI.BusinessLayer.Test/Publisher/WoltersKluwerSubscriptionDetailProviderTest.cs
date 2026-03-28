using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Wolters kluwer Subscription Detail Provider Class test
    /// </summary>
    [TestClass]
    public class WoltersKluwerSubscriptionDetailProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubscriptionDetailProvider _target;

        /// <summary>
        /// The mock publisher code mapping provider
        /// </summary>
        private Mock<IPublisherCodeMappingProvider> _mockPublisherCodeMappingProvider;

        /// <summary>
        /// The mock subscription service invoker
        /// </summary>
        private Mock<ISubscriptionClient> _mockSubscriptionClient;

        /// <summary>
        /// The mock company sso repository
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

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
            _mockPublisherCodeMappingProvider = new Mock<IPublisherCodeMappingProvider>();
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockSubscriptionClient = new Mock<ISubscriptionClient>();
            _target = new WoltersKluwerSubscriptionDetailProvider(SubSiteCode.LegalIntelligence, _mockCompanySsoRepository.Object, _mockPublisherCodeMappingProvider.Object, _mockSubscriptionClient.Object)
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
        /// Scenario: Test to get wolters kluwer publications subscription with invalid request data.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionDetailsNullTest()
        {
            //Act
            var actual = _target.Provide(0, 0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test to get kluwer publication code.
        /// Expectation: Expected result count should be same.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionDetailsToDisplayTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns("1");
            _mockSubscriptionClient.Setup(x => x.GetSubscription(It.IsAny<string>())).Returns(WoltersKluwerSubscriptionClientTest.GetSubscription());
            _mockPublisherCodeMappingProvider.Setup(x => x.GetAllPublisherCodeMapping()).Returns(GetPublicationTitlesRequest());

            //Act
            var actual = _target.Provide(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
        }

        /// <summary>
        /// Scenario: Test to get wolters kluwer publications subscription.
        /// Expectation: Expected result count should be same.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionDetailsTest()
        {
            //Arrange
            _mockSubscriptionClient.Setup(x => x.GetSubscription(It.IsAny<string>())).Returns(WoltersKluwerSubscriptionClientTest.GetSubscription());
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns("1");
            _mockPublisherCodeMappingProvider.Setup(x => x.GetAllPublisherCodeMapping()).Returns(GetPublicationTitlesRequest());
            var expectedPublicationTitleCode = new[] { "PRD-10025143", "PRD-10292400", "PRD-10306398", "PRD-10309090",  "PRD-96062700" };


            //Act
            var actual = _target.Provide(2, "2");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.SubscriptionCodes.Count);
            CollectionAssert.AreEqual(expectedPublicationTitleCode, actual.SubscriptionCodes.Select(x => x.Code).ToArray());
        }

        /// <summary>
        /// Scenario: Test to get wolters kluwer publication codes with no mapping.
        /// Expectation: Expected result count should be 0.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionWithNoMappingTest()
        {
            //Arrange
            _mockSubscriptionClient.Setup(x => x.GetSubscription(It.IsAny<string>())).Returns(WoltersKluwerSubscriptionClientTest.GetSubscription());
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns("1");
            _mockPublisherCodeMappingProvider.Setup(x => x.GetAllPublisherCodeMapping()).Returns((Dictionary<string, ICollection<PublicationTitleDTO>>)null);

            //Act
            var actual = _target.Provide(2, "2");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.SubscriptionCodes.Count);
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <returns>Return publication titles</returns>
        private static Dictionary<string, ICollection<PublicationTitleDTO>> GetPublicationTitlesRequest()
        {
            var publicationTitles = new Dictionary<string, ICollection<PublicationTitleDTO>>
            {
                {
                    "PRD-10025143",
                    new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO {AccessCodeID = 237, ID = 337, Name = "VS 08 - Nederlands Internationaal Belastingrecht", Displaycode = "VS 08 - Nederlands Internationaal Belastingrecht"}
                    }
                },
                {
                    "PRD-96062700",
                    new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO {AccessCodeID = 320, ID = 459, Name = "VS 01 - Algemeen deel", Displaycode = "VS 01 - Algemeen deel"}
                    }
                },
                {
                    "PRD-10292400",
                    new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO {AccessCodeID = 1310, ID = 1738, Name = "Juridisch-Economisch Lexicon EN-NL", Displaycode = "Juridisch-Economisch Lexicon EN-NL"}
                    }
                },
                {
                    "PRD-10306398",
                    new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO {AccessCodeID = 2347, ID = 2916, Name = "Warendorf's Dutch Civil and Commercial Legislation", Displaycode = "Warendorf's Dutch Civil and Commercial Legislation"}
                    }
                },
                {
                    "PRD-10309090",
                    new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO {AccessCodeID = 2711, ID = 3554, Name = "Asser 10-III Internationaal vermogensrecht", Displaycode = "Asser 10-III Internationaal vermogensrecht"}
                    }
                }
            };
            return publicationTitles;
        }
    }

    #endregion
}