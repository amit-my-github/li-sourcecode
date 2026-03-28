using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Book contract management test class
    /// </summary>
    [TestClass]
    public class BookCollectionAccessManagerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookCollectionAccessManager _target;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The book contract unit of work
        /// </summary>
        private IBookContractUnitOfWork _bookContractUnitOfWork;

        /// <summary>
        /// The mock library collection access repository
        /// </summary>
        private Mock<ILibraryCollectionAccessRepository> _mockLibraryCollectionAccessRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock library book collection access manager
        /// </summary>
        private Mock<ILibraryBookCollectionAccessManager> _mockLibraryBookCollectionAccessManager;

        /// <summary>
        /// The mock library access rights manager
        /// </summary>
        private Mock<ILibraryAccessRightsManager> _mockLibraryAccessRightsManager;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockLibraryCollectionAccessRepository = new Mock<ILibraryCollectionAccessRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _bookContractUnitOfWork = new BookContractUnitOfWork(_mockBookContractRepository.Object, _mockAccessCodeRepository.Object, _mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockBookLicenseRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanyRepository.Object, _mockLibraryCollectionAccessRepository.Object, _mockAppUserRepository.Object);
            _mockLibraryAccessRightsManager = new Mock<ILibraryAccessRightsManager>();
            _mockLibraryBookCollectionAccessManager = new Mock<ILibraryBookCollectionAccessManager>();
            InitializeTest();
            _target = new BookCollectionAccessManager(SubSiteCode.LegalIntelligence, _bookContractUnitOfWork, _mockLibraryBookCollectionAccessManager.Object, _mockLibraryAccessRightsManager.Object)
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
        /// Scenario: Test method to apply book contract.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyLibraryBookCollectionAccessTest()
        {
            //Arrange

            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 1 });
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(LibraryCollectionsAccess);
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(new List<Data.Entity.BookContract>());

            //Act
            var actual = _target.ApplyLibraryBookCollectionAccess();


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: The test method is verifying exception handling case.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void LibraryBookCollectionAccessExceptionHandlingTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 1 });
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>
            {
                new LibraryCollectionAccessDTO {License = 10, PublicationTitleId = 1, SiteId = 1, CompanyId = 1, Publisher = "BJu"},
                new LibraryCollectionAccessDTO {License = 20, PublicationTitleId = 1, SiteId = 1, CompanyId = 2, Publisher = "BJu"}
            });
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(new List<Data.Entity.BookContract>());
            _mockLibraryBookCollectionAccessManager.Setup(x => x.SaveCollectionWiseBooks(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<LibraryCollectionAccess>(), It.IsAny<string>(), It.IsAny<SaveCompanyAccessRightRequest>())).Throws(new Exception());

            //Act
            var actual = _target.ApplyLibraryBookCollectionAccess();


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        #endregion

        #region Test Data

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
                License = 1,
                PublicationTitleId = 1,
                SiteId = 1,
                CompanyId = 1,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 1,
                SiteId = 2,
                CompanyId = 1,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 1,
                SiteId = 3,
                CompanyId = 1,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 2,
                SiteId = 1,
                CompanyId = 1,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 2,
                SiteId = 2,
                CompanyId = 1,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 2,
                SiteId = 3,
                CompanyId = 1,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 1,
                SiteId = 1,
                CompanyId = 2,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 1,
                SiteId = 2,
                CompanyId = 2,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 1,
                SiteId = 3,
                CompanyId = 2,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 2,
                SiteId = 1,
                CompanyId = 2,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 2,
                SiteId = 2,
                CompanyId = 2,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 2,
                SiteId = 3,
                CompanyId = 2,
                Publisher = "BJu"
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 3,
                SiteId = 1,
                Publisher = "BJu",
                CompanyId = 3
            },
            new LibraryCollectionAccessDTO
            {
                License = 1,
                PublicationTitleId = 4,
                SiteId = 3,
                Publisher = "BJu",
                CompanyId = 3
            }
        };

        #endregion
    }
}