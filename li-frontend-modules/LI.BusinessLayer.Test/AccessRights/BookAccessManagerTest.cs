using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Book Access Manager Test Class
    /// </summary>
    [TestClass]
    public class BookAccessManagerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookAccessManager _target;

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
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock book contract document provider
        /// </summary>
        private Mock<IBookContractDocumentProvider> _mockBookContractDocumentProvider;

        /// <summary>
        /// The mock library collection access repository
        /// </summary>
        private Mock<ILibraryCollectionAccessRepository> _mockLibraryCollectionAccessRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock book contract mail sender
        /// </summary>
        private Mock<IBookContractMailSender> _mockBookContractMailSender;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockBookContractDocumentProvider = new Mock<IBookContractDocumentProvider>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLibraryCollectionAccessRepository = new Mock<ILibraryCollectionAccessRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _bookContractUnitOfWork = new BookContractUnitOfWork(_mockBookContractRepository.Object, _mockAccessCodeRepository.Object, _mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockBookLicenseRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanyRepository.Object, _mockLibraryCollectionAccessRepository.Object, _mockAppUserRepository.Object);
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockLogger = new Mock<ILogger>();
            _mockBookContractMailSender = new Mock<IBookContractMailSender>();
            InitializeTest();
            _target = new BookAccessManager(SubSiteCode.LegalIntelligence, _mockBookContractDocumentProvider.Object, _mockAccessCodeCache.Object, _bookContractUnitOfWork, _mockSubSiteInformation.Object, _mockLogger.Object, _mockBookContractMailSender.Object)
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
        public void ApplyBookContractTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>());
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(BookContracts);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByCompanyId(It.IsAny<int>())).Returns(AccessCodes);
            _mockBookContractDocumentProvider.Setup(x => x.GetSolrDocuments(It.IsAny<ICollection<string>>())).Returns(SolrDocuments);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockCompanyAccessRepository.Setup(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>())).Verifiable();
            _mockBookLicenseRepository.Setup(x => x.AddBookLicense(It.IsAny<int?>(), It.IsAny<ICollection<BookLicenseDTO>>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 1 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockBookContractMailSender.Setup(x => x.SendMail(It.IsAny<List<BookContractDocument>>(), It.IsAny<BatchJobRunData>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.ApplyBookAccess(batchJobRunData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>()), Times.Exactly(2));
            _mockBookPurchaseRepository.Verify(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>()), Times.Exactly(2));
            Assert.AreEqual(6, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.LibraryBookPurchase, expectedApplicationUsageLog[1].EventId);
        }

        /// <summary>
        /// Scenario: Test method to apply book contract when 
        /// start date is null and end date is not null.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractWhenBookContractStartDateNullTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>());
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(BookContractsWithStartDateNull);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByCompanyId(It.IsAny<int>())).Returns(AccessCodes);
            _mockBookContractDocumentProvider.Setup(x => x.GetSolrDocuments(It.IsAny<ICollection<string>>())).Returns(LibraryBooksDocuments);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockCompanyAccessRepository.Setup(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>())).Verifiable();
            _mockBookLicenseRepository.Setup(x => x.AddBookLicense(It.IsAny<int?>(), It.IsAny<ICollection<BookLicenseDTO>>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 1 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockBookContractMailSender.Setup(x => x.SendMail(It.IsAny<List<BookContractDocument>>(), It.IsAny<BatchJobRunData>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.ApplyBookAccess(batchJobRunData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>()), Times.Exactly(1));
            _mockBookPurchaseRepository.Verify(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>()), Times.Exactly(1));
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.LibraryBookPurchase, expectedApplicationUsageLog[1].EventId);
        }

        /// <summary>
        /// Scenario: Test method to apply book contract.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractWhenBookContractEndDateNullTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>());
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(BookContractsWithEndDateNull);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByCompanyId(It.IsAny<int>())).Returns(AccessCodes);
            _mockBookContractDocumentProvider.Setup(x => x.GetSolrDocuments(It.IsAny<ICollection<string>>())).Returns(KluwerLibraryBooksDocuments);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockCompanyAccessRepository.Setup(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>())).Verifiable();
            _mockBookLicenseRepository.Setup(x => x.AddBookLicense(It.IsAny<int?>(), It.IsAny<ICollection<BookLicenseDTO>>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 1 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockBookContractMailSender.Setup(x => x.SendMail(It.IsAny<List<BookContractDocument>>(), It.IsAny<BatchJobRunData>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.ApplyBookAccess(batchJobRunData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>()), Times.Exactly(1));
            _mockBookPurchaseRepository.Verify(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>()), Times.Exactly(1));
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.LibraryBookPurchase, expectedApplicationUsageLog[1].EventId);
        }

        /// <summary>
        /// Scenario: Test method to apply book contract when no filter of start and end date matched.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractWhenNoDateMatchedTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>());
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(BookContractsFilters);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByCompanyId(It.IsAny<int>())).Returns(AccessCodes);
            _mockBookContractDocumentProvider.Setup(x => x.GetSolrDocuments(It.IsAny<ICollection<string>>())).Returns(BjuLibraryBooksDocuments);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockCompanyAccessRepository.Setup(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>())).Verifiable();
            _mockBookLicenseRepository.Setup(x => x.AddBookLicense(It.IsAny<int?>(), It.IsAny<ICollection<BookLicenseDTO>>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetLiAdmin()).Returns(new AppUserDTO { UserID = 1 });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockBookContractMailSender.Setup(x => x.SendMail(It.IsAny<List<BookContractDocument>>(), It.IsAny<BatchJobRunData>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.ApplyBookAccess(batchJobRunData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>()), Times.Never);
            _mockBookPurchaseRepository.Verify(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>()), Times.Never);
            Assert.AreEqual(0, expectedApplicationUsageLog.Count);
        }

        /// <summary>
        /// Scenario: Test method to apply book contract when no access code found.
        /// Expectation: Expected result should null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractNoAccessCodeFoundTest()
        {
            //Arrange
            var companyAccessDataSet = new DataSet("CompanyAccess")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>());
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns(BookContractsFilters);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByCompanyId(It.IsAny<int>())).Returns(companyAccessDataSet);
            
            //Act
            var actual = _target.ApplyBookAccess(batchJobRunData);

            //Assert
            Assert.IsNull(actual, "Result should not be null");
            
        }

        /// <summary>
        /// Scenario: Test method to apply book contract when no book contract found.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyBookContractForNoBookContractTest()
        {
            //Arrange 
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            _mockBookContractRepository.Setup(x => x.GetAll()).Returns((ICollection<Data.Entity.BookContract>)null);
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetActiveLibraryCollection()).Returns(new List<LibraryCollectionAccessDTO>());
            _mockBookContractMailSender.Setup(x => x.SendMail(It.IsAny<List<BookContractDocument>>(), It.IsAny<BatchJobRunData>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.ApplyBookAccess(batchJobRunData);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesByCompanyId(It.IsAny<int>()), Times.Never);
            _mockBookContractDocumentProvider.Verify(x => x.GetSolrDocuments(It.IsAny<ICollection<string>>()), Times.Never);
            _mockCompanySiteAccessRepository.Verify(x => x.GetSubSiteAccessByCompany(It.IsAny<int>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<ICollection<Data.Entity.CompanyAccess>>()), Times.Never);
            _mockBookLicenseRepository.Verify(x => x.AddBookLicense(It.IsAny<int?>(), It.IsAny<ICollection<BookLicenseDTO>>()), Times.Never);
            _mockBookPurchaseRepository.Verify(x => x.SaveBooks(It.IsAny<ICollection<Data.Entity.BookPurchase>>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteById(It.IsAny<int>()), Times.Never);
        }


        #endregion

        #region Test Data


        /// <summary>
        /// Gets the book contracts with start date null.
        /// </summary>
        /// <value>
        /// The book contracts with start date null.
        /// </value>
        private static ICollection<Data.Entity.BookContract> BookContractsWithStartDateNull => new List<Data.Entity.BookContract>
                {
                    new Data.Entity.BookContract
                    {
                        CompanyId = 1,
                        StartDate = null,
                        EndDate = new DateTime(2030, 12, 31, 00, 00, 00,DateTimeKind.Unspecified),
                        License = 1,
                        Publisher = "Kluwer",
                        Id = 1
                    }
                };
        
        /// <summary>
        /// Gets the book contracts with start date null.
        /// </summary>
        /// <value>
        /// The book contracts with start date null.
        /// </value>
        private static ICollection<Data.Entity.BookContract> BookContractsWithEndDateNull => new List<Data.Entity.BookContract>
                {
                    new Data.Entity.BookContract
                    {
                        CompanyId = 1,
                        StartDate = new DateTime(2022, 01, 1, 00, 00, 00,DateTimeKind.Unspecified),
                        EndDate = null,
                        License = 1,
                        Publisher = "Kluwer",
                        Id = 1
                    }
                };


        /// <summary>
        /// Gets the book contracts filters.
        /// </summary>
        /// <value>
        /// The book contracts filters.
        /// </value>
        private static ICollection<Data.Entity.BookContract> BookContractsFilters => new List<Data.Entity.BookContract>
                {
                    new Data.Entity.BookContract
                    {
                        CompanyId = 1,
                        StartDate = new DateTime(2022, 01, 1, 00, 00, 00,DateTimeKind.Unspecified),
                        EndDate = new DateTime(2024, 01, 1, 00, 00, 00,DateTimeKind.Unspecified),
                        License = 1,
                        Publisher = "BJU",
                        Id = 1
                    }
                };


        /// <summary>
        /// Gets the book contracts.
        /// </summary>
        /// <value>
        /// The book contracts.
        /// </value>
        private static ICollection<Data.Entity.BookContract> BookContracts => new List<Data.Entity.BookContract>
                {
                    new Data.Entity.BookContract
                    {
                        CompanyId = 1,
                        StartDate = new DateTime(2014, 10, 1, 00, 00, 00, DateTimeKind.Unspecified),
                        EndDate = new DateTime(2019, 10, 30, 00, 00, 00, DateTimeKind.Unspecified),
                        License = 1,
                        Publisher = "Kluwer",
                        Id = 1
                    },
                    new Data.Entity.BookContract
                    {
                        CompanyId = 2,
                        StartDate = null,
                        EndDate = null,
                        License = 1,
                        Publisher = "Kluwer",
                        Id = 2
                    }
                };

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        private static DataSet AccessCodes
        {
            get
            {
                var companyAccessDataSet = new DataSet("CompanyAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccessDataSetTable = new DataTable("CompanyAccessTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                companyAccessDataSetTable.Clear();
                companyAccessDataSetTable.Columns.Add("AccessCodeID", typeof(int));
                companyAccessDataSetTable.Columns.Add("SiteID", typeof(int));
                companyAccessDataSetTable.Columns.Add("AccessCode", typeof(string));
                var companyAccessDataRow = companyAccessDataSetTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 3957;
                companyAccessDataRow["SiteID"] = 1;
                companyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150568";
                companyAccessDataSetTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessDataSetTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 3957;
                companyAccessDataRow["SiteID"] = 2;
                companyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150569";
                companyAccessDataSetTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessDataSetTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 3957;
                companyAccessDataRow["SiteID"] = 3;
                companyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150567";
                companyAccessDataSetTable.Rows.Add(companyAccessDataRow);
                companyAccessDataSet.Tables.Add(companyAccessDataSetTable);

                return companyAccessDataSet;
            }
        }

        /// <summary>
        /// Gets the library books documents.
        /// </summary>
        /// <value>
        /// The library books documents.
        /// </value>
        private static ICollection<SolrDocument> LibraryBooksDocuments =>
            new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2023, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150569"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 11"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2023, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150567"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 12"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2023, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    }
            };


        /// <summary>
        /// Gets the kluwer library books documents.
        /// </summary>
        /// <value>
        /// The kluwer library books documents.
        /// </value>
        private static ICollection<SolrDocument> KluwerLibraryBooksDocuments =>
            new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2023, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150569"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 11"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2023, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150567"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 12"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2023, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    }
            };



        /// <summary>
        /// Gets the bju library books documents.
        /// </summary>
        /// <value>
        /// The bju library books documents.
        /// </value>
        private static ICollection<SolrDocument> BjuLibraryBooksDocuments =>
            new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2021, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150569"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 11"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2021, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150567"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 12"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2021, 01, 01, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    }
            };


        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <value>
        /// The solr documents.
        /// </value>
        private static ICollection<SolrDocument> SolrDocuments =>
            new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2016, 06, 07, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150569"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 11"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2016, 06, 07, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150567"}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 12"}),
                            new DocumentField(SearchIndex.DatePublication, new DateTime(2016, 06, 07, 00, 00, 00,DateTimeKind.Unspecified), typeof(DateTime?)),
                            new DocumentField(SearchIndex.BookPrice, 50.0f)
                        }
                    }
            };

        /// <summary>
        /// Gets the site information data.
        /// </summary>
        /// <value>
        /// The site information data.
        /// </value>
        private static DataSet SubSiteData
        {
            get
            {

                var subSiteInformation = new DataSet("SubSiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSite = new DataTable("SubSite")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSite.Clear();
                subSite.Columns.Add("Code", typeof(string));
                subSite.Columns.Add("SiteID", typeof(int));
                var subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "LI";
                subSiteDataRow["SiteID"] = 1;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "PI";
                subSiteDataRow["SiteID"] = 3;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "TI";
                subSiteDataRow["SiteID"] = 2;
                subSite.Rows.Add(subSiteDataRow);
                subSiteInformation.Tables.Add(subSite);
                return subSiteInformation;
            }

        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        private static SiteInformationDTO SiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        #endregion
    }
}