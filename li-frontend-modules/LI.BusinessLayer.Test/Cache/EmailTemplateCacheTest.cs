using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Email template cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class EmailTemplateCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmailTemplateCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock email template repository
        /// </summary>
        private Mock<IEmailTemplateRepository> _mockEmailTemplateRepository;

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
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockEmailTemplateRepository = new Mock<IEmailTemplateRepository>();
            _target = new EmailTemplateCache(SubSiteCode.DefaultSubSiteCode, _mockCustomCacheClient.Object, _mockEmailTemplateRepository.Object)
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
        /// Scenario: Test "GetTemplate" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetTemplateTest()
        {
            //Arrange
            const string name = "name1";
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<EmailTemplateDTO>>(It.IsAny<string>())).Returns((ICollection<EmailTemplateDTO>)null);
            _mockEmailTemplateRepository.Setup(x => x.GetTemplates()).Returns(new List<EmailTemplateDTO>
            {
                new EmailTemplateDTO
                {
                    ID = 1,
                    Name = "name1",
                    Value = "value1",
                    Subject = "subject1",
                    CultureCode = CultureCode.DutchNetherlands
                }
            });
            
            //Act
            var actual = _target.GetTemplate(name, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull("name1", actual.Name);
        }

        /// <summary>
        /// Scenario: Test "Expire" method
        /// Expectation: SetExpired method should be invoked. 
        ///</summary>
        [TestMethod]
        public void ExpireTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Verifiable();
            
            //Act
            _target.Expire();

            //Assert
            _mockCustomCacheClient.Verify();
        }

        #endregion
    }
}