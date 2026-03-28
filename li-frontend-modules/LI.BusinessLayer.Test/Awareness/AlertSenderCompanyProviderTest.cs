using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert sender company provider test class
    /// </summary>
    [TestClass]
    public class AlertSenderCompanyProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSenderCompanyProvider _target;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _target = new AlertSenderCompanyProvider(SubSiteCode.LegalIntelligence, _mockCompanySiteAccessRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: Method to get company site access detail. 
        /// Expectation: Result should not be null and should match with expectation. 
        ///</summary>
        [TestMethod]
        public void GetCompanySiteAccessByCompanyIdTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccess);

            //Act
            var actual = _target.GetCompanySiteAccessByCompanyId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(1, actual.ElementAt(0).Id);
            Assert.AreEqual("LI", actual.ElementAt(0).Name);
            Assert.AreEqual(2, actual.ElementAt(1).Id);
            Assert.AreEqual("PI", actual.ElementAt(1).Name);
        }

        #endregion

        #region Test Data
        
        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        private static List<CompanySiteAccessDTO> CompanySiteAccess
        {
            get
            {
                return new List<CompanySiteAccessDTO>
                {
                    new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
                    new CompanySiteAccessDTO { ID = 2, SiteID =2, SiteName = "PI"}
                };
            }
        }

        #endregion
    }
}