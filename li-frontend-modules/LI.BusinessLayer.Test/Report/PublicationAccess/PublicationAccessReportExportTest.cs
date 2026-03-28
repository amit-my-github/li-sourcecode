using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Report.PublicationAccess;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ExportReportData = LI.BusinessLayer.Report.PublicationAccess.ExportReportData;
using IExcelGenerator = LI.BusinessLayer.Report.PublicationAccess.IExcelGenerator;

namespace LI.BusinessLayer.Test.Report.PublicationAccess
{
    /// <summary>
    /// Publication access report export test class
    /// </summary>
    [TestClass]
    public class PublicationAccessReportExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private PublicationAccessReportExport _target;

        /// <summary>
        /// The publication access report unit of work
        /// </summary>
        private IPublicationAccessReportUnitOfWork _publicationAccessReportUnitOfWork;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The publication title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPubTitleContractRepository;

        /// <summary>
        /// The excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The expired
        /// </summary>
        private const string Expired = "Expired";
        
        /// <summary>
        /// The not yet active
        /// </summary>
        private const string NotYetActive = "Not yet active";

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockPubTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _publicationAccessReportUnitOfWork = new PublicationAccessReportUnitOfWork(_mockCompanyRepository.Object, _mockPublisherRepository.Object, _mockPublicationTitleRepository.Object, _mockPubTitleContractRepository.Object);
            _target = new PublicationAccessReportExport("LI", _publicationAccessReportUnitOfWork, _mockExcelGenerator.Object, _mockMailManager.Object, _mockAppUserRepository.Object)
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

        #region Methods

        /// <summary>
        /// Scenario: Test GetCompanyType with null data
        /// Expectation: Actual company type should be null
        /// </summary>
        [TestMethod]
        public void GetCompanyTypeNullTest()
        {
            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetCompanyType", new object[] { null, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetCompanyType with pilot company
        /// Expectation: Actual company type should be pilot
        /// </summary>
        [TestMethod]
        public void GetCompanyTypePilotTest()
        {
            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetCompanyType", new object[] { new Data.Entity.Company { PilotType = PilotType.Customer}, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Klant pilot", actual);
        }

        /// <summary>
        /// Scenario: Test GetCompanyType with publisher company
        /// Expectation: Actual company type should be publisher
        /// </summary>
        [TestMethod]
        public void GetCompanyTypePublisherTest()
        {
            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetCompanyType", new object[] { new Data.Entity.Company { IsPublisher = true }, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Publisher", actual);
        }

        /// <summary>
        /// Scenario: Test GetCompanyType with regular company
        /// Expectation: Actual company type should be Customer
        /// </summary>
        [TestMethod]
        public void GetCompanyTypeRegularCustomerTest()
        {
            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetCompanyType", new object[] { new Data.Entity.Company(), CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual("Customer", actual);
        }

        /// <summary>
        /// Scenario: Test GetContractText with valid contract period
        /// Expectation: Actual contract text should be blank
        /// </summary>
        [TestMethod]
        public void GetContractTextRegularTest()
        {
            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractText", new object[] { DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1), CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetContractText with Future contract
        /// Expectation: Actual contract text should be same as expected
        /// </summary>
        [TestMethod]
        public void GetContractTextNotYetActiveTest()
        {
            //Arrange
            var expected = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "(", NotYetActive, ")");

            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractText", new object[] { DateTime.Now.AddDays(1), DateTime.Now.AddDays(2), CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetContractText with expired contract
        /// Expectation: Actual contract text should be same as expected
        /// </summary>
        [TestMethod]
        public void GetContractTextExpiredTest()
        {
            //Arrange
            var expected = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "(", Expired, ")");

            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractText", new object[] { DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-1), CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetContractType with null publication title contract detail
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetContractTypeNullTitleContractTest()
        {
            //Arrange
            var companyContractDetail = new CompanyDTO { CompID = 1, Contract_Start = DateTime.Now.AddDays(-1), Contract_End = DateTime.Now.AddDays(1), IsPublisher = false, PilotType = PilotType.Customer };

            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractType", new object[] { companyContractDetail, null, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetContractType with null access code
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetContractTypeNullAccessCodeTest()
        {
            //Arrange
            var companyContractDetail = new CompanyDTO { CompID = 1, Contract_Start = DateTime.Now.AddDays(-2), Contract_End = DateTime.Now.AddDays(-1), IsPublisher = false, PilotType = PilotType.Customer };
            var expected = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "(", Expired, ")");

            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractType", new object[] { companyContractDetail, null, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetContractType with invalid publication title contract detail
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetContractTypeInvalidTitleContractTest()
        {
            //Arrange
            var companyContractDetail = new CompanyDTO { CompID = 1, Contract_Start = DateTime.Now.AddDays(1), Contract_End = DateTime.Now.AddDays(2), IsPublisher = false, PilotType = PilotType.Customer };
            var expected = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "(", NotYetActive, ")");

            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractType", new object[] { companyContractDetail, null, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetContractType with valid publication title contract detail
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetContractTypeValidTitleContractTest()
        {
            //Arrange
            var companyContractDetail = new CompanyDTO { CompID = 1, Contract_Start = DateTime.Now.AddDays(1), Contract_End = DateTime.Now.AddDays(2), IsPublisher = false, PilotType = PilotType.Customer };
            var publicationTitleContractPeriod = new PublicationTitleContractPeriod {StartDate = DateTime.Now.AddDays(1), EndDate = DateTime.Now.AddDays(2)};
            var expected = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "(", NotYetActive, ")");

            //Act
            var pt = new PrivateType(typeof(PublicationAccessReportExport));
            var actual = pt.InvokeStatic("GetContractType", new object[] { companyContractDetail, publicationTitleContractPeriod, CultureCode.DutchNetherlands }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetPaidPublicationAccess with null publication access detail
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetPaidPublicationAccessNullTest()
        {
            //Arrange 
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyPublicationAccessDetail(It.IsAny<int>())).Returns((ICollection<CompanyAccessDTO>)null);

            //Act
            var po = new PrivateObject(_target);
            var actual = (ICollection<PublicationAccessDetail>)po.Invoke("GetPaidPublicationAccess", new object[] { 1, "Publisher1", GetCompanyContractDetail() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetPaidPublicationAccess with valid publication access detail
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetPaidPublicationAccessValidDataTest()
        {
            //Arrange 
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyPublicationAccessDetail(It.IsAny<int>())).Returns(GetPaidPublicationAccessDetail(true));
            _mockPubTitleContractRepository.Setup(x => x.GetPublicationTitleContractDetail(It.IsAny<int>())).Returns(GetPublicationTitleContractDetail(true));
            var expectedFirstPublicationAccessDetail = new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "abc", PublicationTitleName = "Nederlandse Jurisprudentie", DisplayCode = "NJ", PublisherContract = "All-In", Contract = "Klant pilot"};
            var expectedSecondPublicationAccessDetail = new PublicationAccessDetail { PublisherName = "Publisher1", CompanyName = "def", PublicationTitleName = "Asser", DisplayCode = "", PublisherContract = string.Empty, Contract = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "Publisher(", NotYetActive, ")") };
            

            //Act
            var po = new PrivateObject(_target);
            var actual = (List<PublicationAccessDetail>)po.Invoke("GetPaidPublicationAccess", new object[] { 1, "Publisher1", GetCompanyContractDetail() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            var actualFirstPublicationAccessDetail = actual[0];
            Assert.IsNotNull(actualFirstPublicationAccessDetail);
            Assert.AreEqual(expectedFirstPublicationAccessDetail.PublisherName, actualFirstPublicationAccessDetail.PublisherName);
            Assert.AreEqual(expectedFirstPublicationAccessDetail.CompanyName, actualFirstPublicationAccessDetail.CompanyName);
            Assert.AreEqual(expectedFirstPublicationAccessDetail.PublicationTitleName, actualFirstPublicationAccessDetail.PublicationTitleName);
            Assert.AreEqual(expectedFirstPublicationAccessDetail.PublisherContract, actualFirstPublicationAccessDetail.PublisherContract);
            Assert.AreEqual(expectedFirstPublicationAccessDetail.DisplayCode, actualFirstPublicationAccessDetail.DisplayCode);
            Assert.AreEqual(expectedFirstPublicationAccessDetail.Contract, actualFirstPublicationAccessDetail.Contract);
            var actualSecondPublicationAccessDetail = actual[1];
            Assert.IsNotNull(actualSecondPublicationAccessDetail);
            Assert.AreEqual(expectedSecondPublicationAccessDetail.PublisherName, actualSecondPublicationAccessDetail.PublisherName);
            Assert.AreEqual(expectedSecondPublicationAccessDetail.CompanyName, actualSecondPublicationAccessDetail.CompanyName);
            Assert.AreEqual(expectedSecondPublicationAccessDetail.PublicationTitleName, actualSecondPublicationAccessDetail.PublicationTitleName);
            Assert.AreEqual(expectedSecondPublicationAccessDetail.PublisherContract, actualSecondPublicationAccessDetail.PublisherContract);
            Assert.AreEqual(expectedSecondPublicationAccessDetail.DisplayCode, actualSecondPublicationAccessDetail.DisplayCode);
            Assert.AreEqual(expectedSecondPublicationAccessDetail.Contract, actualSecondPublicationAccessDetail.Contract);
        }

        /// <summary>
        /// Scenario:Test GetFreePublicationAccess with null publication access detail 
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetFreePublicationAccessNullTest()
        {
            //Arrange 
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyFreePublicationAccessDetail(It.IsAny<int>())).Returns((ICollection<ExcludedPublicSourceDTO>)null);

            //Act
            var po = new PrivateObject(_target);
            var actual = (ICollection<PublicationAccessDetail>)po.Invoke("GetFreePublicationAccess", new object[] { 1, "Publisher1", GetCompanyContractDetail() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetPaidPublicationAccess with valid publication access detail
        /// Expectation: Actual result should be same as expected
        /// </summary>
        [TestMethod]
        public void GetFreePublicationAccessValidDataTest()
        {
            //Arrange 
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyFreePublicationAccessDetail(It.IsAny<int>())).Returns(GetFreePublicationAccessDetail());
            _mockPubTitleContractRepository.Setup(x => x.GetPublicationTitleContractDetail(It.IsAny<int>())).Returns(GetPublicationTitleContractDetail(false));
            var expected = new List<PublicationAccessDetail>
                {
                    new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "abc", PublicationTitleName = "Nederlandse Jurisprudentie", DisplayCode = "NJ", Access = "No", Contract = "Klant pilot"},
                    new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "def", PublicationTitleName = "Asser", DisplayCode = "", Access = "No", Contract = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "Publisher(",NotYetActive,")")}
                };

            //Act
            var po = new PrivateObject(_target);
            var actual = (List<PublicationAccessDetail>)po.Invoke("GetFreePublicationAccess", new object[] { 1, "Publisher1", GetCompanyContractDetail() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].PublisherName, actual[0].PublisherName);
            Assert.AreEqual(expected[1].PublisherName, actual[1].PublisherName);
            Assert.AreEqual(expected[0].CompanyName, actual[0].CompanyName);
            Assert.AreEqual(expected[1].CompanyName, actual[1].CompanyName);
            Assert.AreEqual(expected[0].PublicationTitleName, actual[0].PublicationTitleName);
            Assert.AreEqual(expected[1].PublicationTitleName, actual[1].PublicationTitleName);
            Assert.AreEqual(expected[0].Access, actual[0].Access);
            Assert.AreEqual(expected[1].Access, actual[1].Access);
            Assert.AreEqual(expected[0].DisplayCode, actual[0].DisplayCode);
            Assert.AreEqual(expected[1].DisplayCode, actual[1].DisplayCode);
            Assert.AreEqual(expected[0].Contract, actual[0].Contract);
            Assert.AreEqual(expected[1].Contract, actual[1].Contract);
        }

        /// <summary>
        /// Scenario: Test Export with Invalid data
        /// Expectation: Result should be empty result.
        /// </summary>
        [TestMethod]
        public void ExportWithInvalidRequest()
        {
            //Act
            var actual = _target.Export(null);
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length == 0);
        }

        /// <summary>
        /// Scenario: Test Export with valid data
        /// Expectation: Expected functions should be executed
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportTest()
        {
            //Arrange 
            ExportReportData expectedExportRequest = null;
            const string expectedExpiredPublicationTitleName = "Nederlandse Jurisprudentie";
            const string expectedExpiredPublicationDisplayCode = "NJ";
            const string expectedExpiredCompanyName = "ms";
            const string internalPilot = "Interne pilot";
            var request = new PublicationAccessExportRequest {PublisherId = 1, UserId = 114754, IsPublisherAdmin = false};
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailForPublicationAccessRightsReport()).Returns(GetCompanyContractDetail());
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyFreePublicationAccessDetail(It.IsAny<int>())).Returns(GetFreePublicationAccessDetail());
            _mockPubTitleContractRepository.Setup(x => x.GetPublicationTitleContractDetail(It.IsAny<int>())).Returns(GetPublicationTitleContractDetail(true));
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyPublicationAccessDetail(It.IsAny<int>())).Returns(GetPaidPublicationAccessDetail(true));
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportReportData>())).Returns(GetBytes()).Callback((ExportReportData exportReportData) =>
                {
                    expectedExportRequest = exportReportData;
                });
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedExportRequest);
            Assert.AreEqual(6, expectedExportRequest.PaidPublicationAccessDetail.Count);
            Assert.IsTrue(expectedExportRequest.PaidPublicationAccessDetail.Any(x => x.Contract.Contains(internalPilot)));
            var publicationTitleContractExpiredCase = expectedExportRequest.PaidPublicationAccessDetail.LastOrDefault();
            Assert.IsNotNull(publicationTitleContractExpiredCase);
            Assert.AreEqual(expectedExpiredPublicationDisplayCode, publicationTitleContractExpiredCase.DisplayCode);
            Assert.AreEqual(expectedExpiredPublicationTitleName, publicationTitleContractExpiredCase.PublicationTitleName);
            Assert.AreEqual(expectedExpiredCompanyName, publicationTitleContractExpiredCase.CompanyName);
            Assert.AreEqual(DateTime.Now.AddDays(-1).Date, publicationTitleContractExpiredCase.PublisherContractEndDate);
            Assert.AreEqual(2, expectedExportRequest.FreePublicationAccessDetail.Count);
        }

        /// <summary>
        /// Scenario: Test publisher admin export request.
        /// Expectation: Expected functions should be executed
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PublisherAdminExportRequestTest()
        {
            //Arrange 
            ExportReportData expectedExportRequest = null;
            const string expectedExpiredPublicationTitleName = "Nederlandse Jurisprudentie";
            const string expectedExpiredPublicationDisplayCode = "NJ";
            const string expectedExpiredCompanyName = "ms";
            const string internalPilot = "Interne pilot";
            var request = new PublicationAccessExportRequest { PublisherId = 1, UserId = 114907, IsPublisherAdmin = true };
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(new PublisherDTO {ID = 1, Name = "Kluwer"});
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailForPublicationAccessRightsReport()).Returns(GetCompanyContractDetail());
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyFreePublicationAccessDetail(It.IsAny<int>())).Verifiable();
            _mockPubTitleContractRepository.Setup(x => x.GetPublicationTitleContractDetail(It.IsAny<int>())).Returns(GetPublicationTitleContractDetail(false));
            _mockPublicationTitleRepository.Setup(x => x.GetCompanyPublicationAccessForPublisherAdmin(It.IsAny<int>())).Returns(GetPaidPublicationAccessDetail(false));
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportReportData>())).Returns(GetBytes()).Callback((ExportReportData exportReportData) =>
            {
                expectedExportRequest = exportReportData;
            });
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(expectedExportRequest);
            Assert.AreEqual(4, expectedExportRequest.PaidPublicationAccessDetail.Count);
            Assert.IsTrue(!expectedExportRequest.PaidPublicationAccessDetail.Any(x => x.Contract.Contains(internalPilot)));
            var publicationTitleContractExpiredCase = expectedExportRequest.PaidPublicationAccessDetail.LastOrDefault();
            Assert.IsNotNull(publicationTitleContractExpiredCase);
            Assert.AreEqual(expectedExpiredPublicationDisplayCode, publicationTitleContractExpiredCase.DisplayCode);
            Assert.AreEqual(expectedExpiredPublicationTitleName, publicationTitleContractExpiredCase.PublicationTitleName);
            Assert.AreEqual(expectedExpiredCompanyName, publicationTitleContractExpiredCase.CompanyName);
            Assert.AreEqual(DateTime.Now.AddDays(-1).Date, publicationTitleContractExpiredCase.PublisherContractEndDate);
            Assert.AreEqual(0, expectedExportRequest.FreePublicationAccessDetail.Count);
            _mockPublicationTitleRepository.Verify(x => x.GetCompanyFreePublicationAccessDetail(It.IsAny<int>()), Times.Never);
            _mockPubTitleContractRepository.Verify(x => x.GetPublicationTitleContractDetail(It.IsAny<int>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test publisher admin export request.
        /// Expectation: Expected functions should be executed
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PublisherAdminExportRequestWithNullPublisherTest()
        {
            //Arrange 
            var request = new PublicationAccessExportRequest { PublisherId = 1, UserId = 114907, IsPublisherAdmin = true };
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(new PublisherDTO());

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockPublicationTitleRepository.Verify(x => x.GetCompanyFreePublicationAccessDetail(It.IsAny<int>()), Times.Never);
            _mockPubTitleContractRepository.Verify(x => x.GetPublicationTitleContractDetail(It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets company contract detail
        /// </summary>
        /// <returns>
        /// Returns company contract detail
        /// </returns>
        private static ICollection<CompanyDTO> GetCompanyContractDetail()
        {
            return new List<CompanyDTO>
                {
                    new CompanyDTO {CompID = 1, Contract_Start = DateTime.Now.AddDays(-1), Contract_End = DateTime.Now.AddDays(1), IsPublisher = false, PilotType = PilotType.Customer},
                    new CompanyDTO {CompID = 2, Contract_Start = DateTime.Now.AddDays(1), Contract_End = DateTime.Now.AddDays(2), IsPublisher = true},
                    new CompanyDTO {CompID = 3, Contract_Start = DateTime.Now.AddDays(-2), Contract_End = DateTime.Now.AddDays(2), IsPublisher = true},
                    new CompanyDTO {CompID = 4, Contract_Start = DateTime.Now.AddDays(-2), Contract_End = DateTime.Now.AddDays(4), IsPublisher = true, PilotType = PilotType.Internal},
                    new CompanyDTO {CompID = 5, Contract_Start = DateTime.Now.AddDays(-10), Contract_End = DateTime.Now.AddDays(-4)},
                    new CompanyDTO {CompID = 6, Contract_Start = DateTime.Now.AddDays(-10), Contract_End = DateTime.Now.AddDays(4), IsInternalCompany = true}
                };
        }

        /// <summary>
        /// Gets the publication title contract detail.
        /// </summary>
        /// <value>
        /// The get publication title contract detail.
        /// </value>
        private static DataSet GetPublicationTitleContractDetail(bool includeInternalCompany)
        {
            var data = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable() { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("AccessCodeID", typeof(int));
            table.Columns.Add("CompID", typeof(int));
            table.Columns.Add("StartDate", typeof(DateTime));
            table.Columns.Add("EndDate", typeof(DateTime));
            table.Columns.Add("ContractType", typeof(string));

            var row = table.NewRow();
            row["ID"] = 11;
            row["AccessCodeID"] = 111;
            row["CompID"] = 1;
            row["StartDate"] = DateTime.Now.AddDays(-1).Date;
            row["EndDate"] = DBNull.Value;
            row["ContractType"] = ContractType.AllIn;
            table.Rows.Add(row);

            row = table.NewRow();
            row["ID"] = 12;
            row["AccessCodeID"] = 112;
            row["CompID"] = 1;
            row["StartDate"] = DateTime.Now.AddDays(1).Date;
            row["EndDate"] = DateTime.Now.AddDays(2).Date;
            row["ContractType"] = ContractType.AllIn;
            table.Rows.Add(row);

            row = table.NewRow();
            row["ID"] = 13;
            row["AccessCodeID"] = 111;
            row["CompID"] = 2;
            row["StartDate"] = DateTime.Now.AddDays(-1).Date;
            row["EndDate"] = DBNull.Value;
            row["ContractType"] = "";
            table.Rows.Add(row);

            row = table.NewRow();
            row["ID"] = 14;
            row["AccessCodeID"] = 112;
            row["CompID"] = 2;
            row["StartDate"] = DateTime.Now.AddDays(1).Date;
            row["EndDate"] = DateTime.Now.AddDays(2).Date;
            row["ContractType"] = "";
            table.Rows.Add(row);

            row = table.NewRow();
            row["ID"] = 15;
            row["AccessCodeID"] = 111;
            row["CompID"] = 3;
            row["StartDate"] = DateTime.Now.AddDays(-5).Date;
            row["EndDate"] = DateTime.Now.AddDays(-1).Date;
            row["ContractType"] = "";
            table.Rows.Add(row);

            row = table.NewRow();
            row["ID"] = 16;
            row["AccessCodeID"] = 112;
            row["CompID"] = 3;
            row["StartDate"] = DateTime.Now.AddDays(-1).Date;
            row["EndDate"] = DateTime.Now.AddDays(5).Date;
            row["ContractType"] = "";
            table.Rows.Add(row);

            if (includeInternalCompany)
            {
                row = table.NewRow();
                row["ID"] = 17;
                row["AccessCodeID"] = 111;
                row["CompID"] = 4;
                row["StartDate"] = DateTime.Now.AddDays(-5).Date;
                row["EndDate"] = DateTime.Now.AddDays(10).Date;
                row["ContractType"] = "";
                table.Rows.Add(row);

                row = table.NewRow();
                row["ID"] = 18;
                row["AccessCodeID"] = 112;
                row["CompID"] = 4;
                row["StartDate"] = DateTime.Now.AddDays(-1).Date;
                row["EndDate"] = DateTime.Now.AddDays(5).Date;
                row["ContractType"] = "";
                table.Rows.Add(row);

                row = table.NewRow();
                row["ID"] = 17;
                row["AccessCodeID"] = 111;
                row["CompID"] = 6;
                row["StartDate"] = DateTime.Now.AddDays(-5).Date;
                row["EndDate"] = DateTime.Now.AddDays(10).Date;
                row["ContractType"] = "";
                table.Rows.Add(row);

                row = table.NewRow();
                row["ID"] = 18;
                row["AccessCodeID"] = 112;
                row["CompID"] = 6;
                row["StartDate"] = DateTime.Now.AddDays(-1).Date;
                row["EndDate"] = DateTime.Now.AddDays(5).Date;
                row["ContractType"] = "";
                table.Rows.Add(row);
            }
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the paid publication access detail.
        /// </summary>
        /// <returns>
        /// Returns paid publication access detail
        /// </returns>
        private static ICollection<CompanyAccessDTO> GetPaidPublicationAccessDetail(bool includeInternalCompany)
        {
            var paidPublicationAccess = new List<CompanyAccessDTO>
                {
                    new CompanyAccessDTO {CompID = 1, CompanyName = "abc", DisplayCode = "NJ", PublicationTitleName = "Nederlandse Jurisprudentie", AccessCodeID = 111},
                    new CompanyAccessDTO {CompID = 2, CompanyName = "def", DisplayCode = "Asser", PublicationTitleName = "Asser", AccessCodeID = 112},
                    new CompanyAccessDTO {CompID = 3, CompanyName = "ms", DisplayCode = "NJ", PublicationTitleName = "Nederlandse Jurisprudentie", AccessCodeID = 111},
                    new CompanyAccessDTO {CompID = 3, CompanyName = "ms", DisplayCode = "Asser", PublicationTitleName = "Asser", AccessCodeID = 112}
                };
            if (includeInternalCompany)
            {
                paidPublicationAccess.AddRange(new List<CompanyAccessDTO>
                {
                    new CompanyAccessDTO {CompID = 4, CompanyName = "lg", DisplayCode = "NJ", PublicationTitleName = "Nederlandse Jurisprudentie", AccessCodeID = 111},
                    new CompanyAccessDTO {CompID = 4, CompanyName = "lg", DisplayCode = "Asser", PublicationTitleName = "Asser", AccessCodeID = 112}
                });
            }
            return paidPublicationAccess;
        }

        /// <summary>
        /// Gets the free publication access detail.
        /// </summary>
        /// <returns>
        /// Returns free publication access detail
        /// </returns>
        private static ICollection<ExcludedPublicSourceDTO> GetFreePublicationAccessDetail()
        {
            return new List<ExcludedPublicSourceDTO>
                {
                    new ExcludedPublicSourceDTO {CompID = 1, CompanyName = "abc", DisplayCode = "NJ", PublicationTitleName = "Nederlandse Jurisprudentie"},
                    new ExcludedPublicSourceDTO {CompID = 2, CompanyName = "def", DisplayCode = "Asser", PublicationTitleName = "Asser"}
                };
        }

        /// <summary>
        /// Get the bytes.
        /// </summary>
        /// <value>
        /// Returns random bytes.
        /// </value>
        private static byte[] GetBytes()
        {
            const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
            return Convert.FromBase64String(someScenario);
        }

        #endregion
    }
}

