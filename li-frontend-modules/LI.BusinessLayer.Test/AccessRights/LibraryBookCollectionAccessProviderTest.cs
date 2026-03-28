using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Library Book Collection Access Provider Test Class
    /// </summary>
    [TestClass]
    public class LibraryBookCollectionAccessProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock library collection access repository
        /// </summary>
        private Mock<ILibraryCollectionAccessRepository> _mockLibraryCollectionAccessRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookCollectionAccessProvider _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockLibraryCollectionAccessRepository = new Mock<ILibraryCollectionAccessRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            var libraryBookCollectionUnitOfWork = new LibraryBookCollectionUnitOfWork(_mockLibraryCollectionAccessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockPublicationTitlesRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new LibraryBookCollectionAccessProvider(subSiteCode, libraryBookCollectionUnitOfWork)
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
        /// Scenario: Test method is verifying the access details library book collection for specific company.
        /// Expectation: Expected response result should contain book collection access details.
        ///</summary>
        [TestMethod]
        public void GetGetLibraryBookCollectionAccessTest()
        {
            //Arrange            
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetLibraryBookCollectionAccess(It.IsAny<int>(), It.IsAny<string>())).Returns(LibraryCollectionsAccess);
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitles(It.IsAny<string>())).Returns(LibraryCollectionPublicationTitles);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySubSiteAccess);

            const int companyId = 1;
            const string publisher = "Kluwer";

            //Act 
            var actual = _target.GetLibraryBookCollectionAccess(companyId, publisher);

            //Assert
            Assert.IsNotNull(actual, "Should not be null");
            Assert.AreEqual(5, actual.Count, "Should not be zero");
            Assert.AreEqual(1, actual.ElementAt(0).PublicationTitleId, "Id should be same");
            Assert.AreEqual(true, actual.ElementAt(0).IsAccess, "Access should be same");
            Assert.AreEqual(200, actual.ElementAt(0).License, "Access should be same");
            Assert.AreEqual("Arbeidsrecht", actual.ElementAt(0).Name, "Name should be same");
            Assert.AreEqual("DIGIBIEBCOLL_BJU_BP_ARBR", actual.ElementAt(0).AccessCode, "Access Code should be same");
            Assert.IsTrue(actual.ElementAt(0).IsPublicationTitleActive);
            Assert.AreEqual(3, actual.ElementAt(0).SubSiteAccesses.Count, "Sub-Site count should be same");
            Assert.AreEqual(true, actual.ElementAt(0).SubSiteAccesses.ElementAt(0).HasAccess, "Access should be same");
            Assert.AreEqual(true, actual.ElementAt(0).SubSiteAccesses.ElementAt(1).HasAccess, "Access should be same");
            Assert.AreEqual(true, actual.ElementAt(0).SubSiteAccesses.ElementAt(2).HasAccess, "Access should be same");
            Assert.AreEqual(2, actual.ElementAt(1).PublicationTitleId, "Id should be same");
            Assert.AreEqual(true, actual.ElementAt(1).IsAccess, "Access should be same");
            Assert.AreEqual(150, actual.ElementAt(1).License, "Access should be same");
            Assert.AreEqual("Burgerlijk Procesrecht", actual.ElementAt(1).Name, "Name should be same");
            Assert.AreEqual("DIGIBIEBCOLL_BJU_BP_BUR", actual.ElementAt(1).AccessCode, "Access Code should be same");
            Assert.IsTrue(actual.ElementAt(1).IsPublicationTitleActive);
            Assert.AreEqual(3, actual.ElementAt(1).SubSiteAccesses.Count, "Sub-Site count should be same");
            Assert.AreEqual(true, actual.ElementAt(1).SubSiteAccesses.ElementAt(2).HasAccess, "Access should be same");
            Assert.AreEqual(3, actual.ElementAt(2).PublicationTitleId, "Id should be same");
            Assert.AreEqual(false, actual.ElementAt(2).IsAccess, "Access should be same");
            Assert.AreEqual(4, actual.ElementAt(3).PublicationTitleId, "Id should be same");
            Assert.AreEqual(false, actual.ElementAt(3).IsAccess, "Access should be same");
            Assert.AreEqual(5, actual.ElementAt(4).PublicationTitleId, "Id should be same");
            Assert.AreEqual(true, actual.ElementAt(4).IsAccess, "Access should be same");
            Assert.AreEqual(350, actual.ElementAt(4).License, "License should be same");
            Assert.AreEqual(true, actual.ElementAt(4).SubSiteAccesses.ElementAt(0).HasAccess, "Access should be same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library collection publication titles.
        /// </summary>
        /// <value>
        /// The library collection publication titles.
        /// </value>
        private static ICollection<PublicationTitleDTO> LibraryCollectionPublicationTitles => new List<PublicationTitleDTO>
        {
            new PublicationTitleDTO
            {
                Status = ActiveStatus.Yes,
                AccessCode = "DIGIBIEBCOLL_BJU_BP_ARBR",
                Name = "DIGIBIEB collectie Arbeidsrecht",
                ID = 1
            },
            new PublicationTitleDTO
            {
                Status = ActiveStatus.Yes,
                AccessCode = "DIGIBIEBCOLL_BJU_BP_BUR",
                Name = "DIGIBIEB collectie Burgerlijk Procesrecht",
                ID = 2
            },
            new PublicationTitleDTO
            {
                Status = ActiveStatus.Yes,
                AccessCode = "DIGIBIEBCOLL_BJU_BP_FR",
                Name = "DIGIBIEB collectie Financieel recht",
                ID = 3
            },
            new PublicationTitleDTO
            {
                Status = ActiveStatus.Yes,
                AccessCode = "DIGIBIEBCOLL_BJU_BP_GZHR",
                Name = "DIGIBIEB collectie Gezondheidsrecht",
                ID = 4
            },
            new PublicationTitleDTO
            {
                Status = ActiveStatus.Yes,
                AccessCode = "DIGIBIEBCOLL_BJU_BP_INTR",
                Name = "DIGIBIEB collectie Internationaal Recht",
                ID = 5
            }
        };

        /// <summary>
        /// Gets the library collections access.
        /// </summary>
        /// <value>
        /// The library collections access.
        /// </value>
        private static ICollection<LibraryCollectionAccessDTO> LibraryCollectionsAccess => new List<LibraryCollectionAccessDTO>
        {
            new LibraryCollectionAccessDTO
            {
                License = 200,
                PublicationTitleId = 1,
                SiteId = 1
            },
            new LibraryCollectionAccessDTO
            {
                License = 200,
                PublicationTitleId = 1,
                SiteId = 2
            },
            new LibraryCollectionAccessDTO
            {
                License = 200,
                PublicationTitleId = 1,
                SiteId = 3
            },
            new LibraryCollectionAccessDTO
            {
                License = 150,
                PublicationTitleId = 2,
                SiteId = 3
            },
            new LibraryCollectionAccessDTO
            {
                License = 350,
                PublicationTitleId = 5,
                SiteId = 1
            }
        };

        /// <summary>
        /// Gets the company sub site access.
        /// </summary>
        /// <value>
        /// The company sub site access.
        /// </value>
        private static ICollection<CompanySiteAccessDTO> CompanySubSiteAccess => new List<CompanySiteAccessDTO>
        {
            new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
            new CompanySiteAccessDTO { ID = 2, SiteID =2, SiteName = "PI"},
            new CompanySiteAccessDTO { ID = 3, SiteID =3, SiteName = "PI"}

        };


        #endregion
    }
}
