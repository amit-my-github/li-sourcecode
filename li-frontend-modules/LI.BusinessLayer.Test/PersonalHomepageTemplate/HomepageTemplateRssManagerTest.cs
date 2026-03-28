using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using RssToolkit.Rss;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepageTemplate
{
    /// <summary>
    /// Rss template manager test class
    /// </summary>
    [TestClass]
    public class HomepageTemplateRssManagerTest:TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHomepageTemplateRssManager _target;

        /// <summary>
        /// The mock rss link repository
        /// </summary>
        private Mock<IHomepageTemplateRssRepository> _mockHomepageTemplateRssRepository;

        /// <summary>
        /// The mock rss link repository
        /// </summary>
        private Mock<IRssFeedDownloader> _mockRssFeedDownloader;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateRssRepository = new Mock<IHomepageTemplateRssRepository>();
            _mockHomepageTemplateRssRepository.SetupAllProperties();
            _mockRssFeedDownloader = new Mock<IRssFeedDownloader>();
            _target = new HomepageTemplateRssManager(SubSiteCode.LegalIntelligence, _mockHomepageTemplateRssRepository.Object, _mockRssFeedDownloader.Object)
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
        /// Scenario: When user enter URL to add new Rss feed
        /// Expectation: Result should not be null and return success after saving
        /// </summary>
        [TestMethod]
        public void SaveRssFeedTemplateTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedTemplateRequest {  FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", MaxFeed = 5, Id = 0, HomepageTemplateId = 250};
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepageTemplateRssRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockHomepageTemplateRssRepository.Setup(x => x.Save(It.IsAny<Data.Entity.HomepageTemplateRssFeed>())).Verifiable();

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: User wants save the custom link but total count increased to the maximum allowed limit
        /// Expectation: Result should not be null and returns rssMaximumLimitReached as status
        /// </summary>
        [TestMethod]
        public void SaveRssFeedMaximumLimitReachedTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedTemplateRequest { FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", MaxFeed = 5, Id = 0 , HomepageTemplateId = 250 };
            _mockHomepageTemplateRssRepository.Setup(x => x.GetRssFeedsCount(It.IsAny<int>())).Returns(ConfigurationParameter.MaximumCustomLinksOnHomepage);

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.RssMaximumLimitReached, actual);
        }

        /// <summary>
        /// Scenario: When user enter URL to add new Rss feed and the same URL already exist
        /// Expectation: Result should not be null and return RSS feed URL already exist
        /// </summary>
        [TestMethod]
        public void SaveRssFeedIsUrlExistTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedTemplateRequest {  FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx",  MaxFeed = 5,  Id = 0,HomepageTemplateId = 250};
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Returns(RssDocument);
            _mockHomepageTemplateRssRepository.Setup(x => x.IsUrlAlreadyExist(It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.RssFeedUrlAlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: When loading Rss feeds document and exception occur
        /// Expectation: Result should not be null and return Error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SaveRssFeedDocumentExceptionTest()
        {
            //Arrange
            var homepageRssFeedRequest = new HomepageRssFeedTemplateRequest { FeedUrl = "feed://www.abc.com/rss/latestcontentall.aspx", MaxFeed = 5, Id = 0 };
            _mockRssFeedDownloader.Setup(x => x.Download(It.IsAny<string>())).Throws(new Exception());

            //Act
            var actual = _target.Save(homepageRssFeedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InError, actual);
        }

        /// <summary>
        /// Scenario: User wants to get all the saved rss links
        /// Expectation: Result should not be null and returns all the rss links
        /// </summary>
        [TestMethod]
        public void GetHomepageTemplateRssListListTest()
        {
            //Arrange
            const int homepageTemplateId = 114754;
            _mockHomepageTemplateRssRepository.Setup(x => x.GetRssFeeds(It.IsAny<int>())).Returns(HomepageTemplateRssLinks);

            //Act
            var actual = _target.GetRssFeeds(homepageTemplateId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HomepageTemplateRssLinks.ElementAt(0).Id, actual.ElementAt(0).Id);
            Assert.AreEqual(HomepageTemplateRssLinks.ElementAt(0).Name, actual.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: User clicks on delete button for rss feed delete in personal home page.
        /// Expectation: Rss feed must be deleted
        /// </summary>
        [TestMethod]
        public void DeleteRssFeedTest()
        {
            // Arrange
            var expectedStatus = ResponseStatus.Success;
            var homepageRssFeedDelete = new HomepageRssFeedTemplateRequest { Id = 1, MaxFeed = 1,  Name = "New", FeedUrl = "https://timesofindia.indiatimes.com/rssfeedstopstories.cms" };
            _mockHomepageTemplateRssRepository.Setup(x => x.Delete(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Delete(homepageRssFeedDelete);

            //Assert
            Assert.AreEqual(actual, expectedStatus);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the homepage rss links.
        /// </summary>
        /// <value>
        /// The homepage rss links.
        /// </value>
        private static ICollection<HomepageTemplateRssFeedDTO> HomepageTemplateRssLinks
        {
            get
            {
                return new List<HomepageTemplateRssFeedDTO>
                {
                    new HomepageTemplateRssFeedDTO {Id = 1, HomepageTemplateId = 156, Name = "ABC", FeedUrl = "https://www.abc.com"},
                    new HomepageTemplateRssFeedDTO {Id = 1, HomepageTemplateId=5, Name = "XYZ", FeedUrl = "https://www.xyz.com"}
                };
            }
        }

        /// <summary>
        /// Gets the RSS document.
        /// </summary>
        /// <value>
        /// The RSS document.
        /// </value>
        private static RssDocument RssDocument
        {
            get
            {
                return new RssDocument
                {
                    Version = "2.0",
                    Channel = new RssChannel
                    {
                        Title = "C-Sharpcorner Latest Content",
                        Description = "Watch latest content from C# Corner",
                        Link = "",
                        PubDate = DateTime.Now.ToShortDateString(),
                        Items = new List<RssItem>
                        {
                            new RssItem {Description = "PowerShell To Replace The Old Content Type With New One", Title = "PowerShell To Replace The Old Content Type With New One", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc1.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "WebPart Creation Using SharePoint Framework", Title = "WebPart Creation Using SharePoint Framework", PubDate = DateTime.Now.AddDays(-1).ToShortDateString(), Link = "http://www.abc2.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Concept Of Factories In Object Oriented Programming", Title = "Concept Of Factories In Object Oriented Programming", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc3.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Web Services Using Query String Parameter ", Title = "Web Services Using Query String Parameter ", PubDate = DateTime.Now.AddDays(1).ToShortDateString(), Link = "http://www.abc4.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Apple Announces Machine Learning API - Core ML", Title = ">Apple Announces Machine Learning API - Core ML", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc5.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"},
                            new RssItem {Description = "Look At NuGet Packages In VS 2017", Title = "Look At NuGet Packages In VS 2017", PubDate = DateTime.Now.ToShortDateString(), Link = "http://www.abc6.com/Blogs/powershell-to-replace-the-old-content-type-with-new-one"}
                        }
                    }
                };
            }
        }
        #endregion
    }
}
