using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search.SourceSearch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using ISourceListProvider = LI.BusinessLayer.Search.Source.ISourceListProvider;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Source access right change processor test class
    /// </summary>
    [TestClass]
    public class SourceAccessRightChangeProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceAccessRightChangeProcessor _target;

        /// <summary>
        /// The mock source list provider
        /// </summary>
        private Mock<ISourceListProvider> _mockSourceListProvider;

        /// <summary>
        /// The mock source access rights change repository
        /// </summary>
        private Mock<ISourceAccessRightsChangeRepository> _mockSourceAccessRightsChangeRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock source access right change report provider
        /// </summary>
        private Mock<ISourceAccessRightChangeReportProvider> _mockSourceAccessRightChangeReportProvider;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockSourceListProvider = new Mock<ISourceListProvider>();
            _mockSourceAccessRightsChangeRepository = new Mock<ISourceAccessRightsChangeRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockSourceAccessRightChangeReportProvider = new Mock<ISourceAccessRightChangeReportProvider>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new SourceAccessRightChangeProcessor(SubSiteCode.LegalIntelligence, _mockSourceListProvider.Object, _mockMailManager.Object, _mockSourceAccessRightChangeReportProvider.Object, _mockSubSiteInformation.Object, new SourceAccessRightsChangeUnitOfWork(_mockSourceAccessRightsChangeRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAppUserRepository.Object), _mockCompanyRepository.Object)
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
        /// Scenario: Test method to process the user-wise source access right change data.
        /// Expectation: The ProcessSourceAccessRightChange function should call methods to get sources, add sources into table, compare with previous assigned sources, send mail and write logs.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessSourceAccessRightChangeTest()
        {
            //Arrange
            ICollection<SourceAccessRightsChangeDTO> expected = null;
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMaximumRunId(It.IsAny<int>())).Returns(1);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Add(It.IsAny<ICollection<SourceAccessRightsChange>>())).Verifiable();
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChanges);
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SourceAccessRightChangeReportFile(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>(), It.IsAny<string>(), It.IsAny<string>())).Callback((ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChange, string filename, string cultureCode) => { expected = sourceAccessRightsChange; }).Returns(FileByte);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(SubSiteInformations.ToList());
            _mockAppUserRepository.Setup(x => x.GetUsersForSendSourceAccessRightsChangeReport(It.IsAny<int>())).Returns(UserDataSet);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetTotalRunIdCount(It.IsAny<int>())).Returns(6);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMinimumRunIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<long> { 1 });
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SetSolrData(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>())).Returns(SourceAccessChanges);

            //Act
            _target.ProcessSourceAccessRightChange(1);

            //Assert
            _mockSourceAccessRightsChangeRepository.Verify();
            Assert.IsNotNull(expected);
            Assert.AreEqual(3, expected.Count);
            Assert.AreEqual("IT en Recht", expected.ToList()[0].Title);
            Assert.AreEqual("Title added", expected.ToList()[0].ChangeType, "Title added");
            Assert.AreEqual("Beleidsonderzoek Online", expected.ToList()[1].Title);
            Assert.AreEqual("Title added", expected.ToList()[1].ChangeType, "Title added");
            Assert.AreEqual("Recht en Methode (ReM)", expected.ToList()[2].Title);
            Assert.AreEqual("Title removed", expected.ToList()[2].ChangeType, "Title deleted");
        }

        /// <summary>
        /// Scenario: Test method with no found sources.
        /// Expectation: The ProcessSourceAccessRightChange function should call get source method with no found sources.
        /// </summary>
        [TestMethod]
        public void ProcessSourceAccessRightChangeWithNoFoundSourcesTest()
        {
            //Arrange
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns((SourceResponse)null);

            //Act
            _target.ProcessSourceAccessRightChange(1);

            //Assert
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetMaximumRunId(It.IsAny<int>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.Add(It.IsAny<ICollection<SourceAccessRightsChange>>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockSourceAccessRightChangeReportProvider.Verify(x => x.SourceAccessRightChangeReportFile(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetUsersForSendSourceAccessRightsChangeReport(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetTotalRunIdCount(It.IsAny<int>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetMinimumRunIds(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to process the user-wise source access right change data with no change in previous source rights access.
        /// Expectation: The ProcessSourceAccessRightChange function should call methods to get sources , add sources into table, compare with previous assigned sources and write logs.
        /// </summary>
        [TestMethod]
        public void ProcessSourceAccessRightChangeWithNoChangeSourcesTest()
        {
            //Arrange
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(NoChangeSourceData);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMaximumRunId(It.IsAny<int>())).Returns(1);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Add(It.IsAny<ICollection<SourceAccessRightsChange>>())).Verifiable();
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChanges);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetTotalRunIdCount(It.IsAny<int>())).Returns(6);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMinimumRunIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<long> { 1 });
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));

            //Act
            _target.ProcessSourceAccessRightChange(1);

            //Assert
            _mockSourceAccessRightsChangeRepository.Verify();
            _mockSourceAccessRightChangeReportProvider.Verify(x => x.SourceAccessRightChangeReportFile(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetUsersForSendSourceAccessRightsChangeReport(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to process the user-wise source access right change data with empty email address.
        /// Expectation: The ProcessSourceAccessRightChange function should call methods to get sources , add sources into table, compare with previous assigned sources and write logs.
        /// </summary>
        [TestMethod]
        public void ProcessSourceAccessRightChangeWithEmptyEmailAddressTest()
        {
            //Arrange
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMaximumRunId(It.IsAny<int>())).Returns(1);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Add(It.IsAny<ICollection<SourceAccessRightsChange>>())).Verifiable();
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChanges);
            _mockAppUserRepository.Setup(x => x.GetUsersForSendSourceAccessRightsChangeReport(It.IsAny<int>())).Returns(UserDataSetWithEmptyEmailAddress);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetTotalRunIdCount(It.IsAny<int>())).Returns(6);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMinimumRunIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<long> { 1 });
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SetSolrData(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>())).Returns(SourceAccessChanges);

            //Act
            _target.ProcessSourceAccessRightChange(1);

            //Assert
            _mockSourceAccessRightsChangeRepository.Verify();
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to process the user-wise source access right change data with mail failure.
        /// Expectation: The ProcessSourceAccessRightChange function should call methods to get sources , add sources into table, compare with previous assigned sources, send mail and write logs.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessSourceAccessRightChangeWithMailSendFailTest()
        {
            //Arrange
            ICollection<SourceAccessRightsChangeDTO> expected = null;
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMaximumRunId(It.IsAny<int>())).Returns(1);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Add(It.IsAny<ICollection<SourceAccessRightsChange>>())).Verifiable();
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChanges);
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SourceAccessRightChangeReportFile(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>(), It.IsAny<string>(), It.IsAny<string>())).Callback((ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChange, string filename, string cultureCode) => { expected = sourceAccessRightsChange; }).Returns(FileByte);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(SubSiteInformations.ToList());
            _mockAppUserRepository.Setup(x => x.GetUsersForSendSourceAccessRightsChangeReport(It.IsAny<int>())).Returns(UserDataSet);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(false);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetTotalRunIdCount(It.IsAny<int>())).Returns(6);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMinimumRunIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<long> { 1 });
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SetSolrData(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>())).Returns(SourceAccessChanges);

            //Act
            _target.ProcessSourceAccessRightChange(1);

            //Assert
            _mockSourceAccessRightsChangeRepository.Verify();
            Assert.IsNotNull(expected);
            Assert.AreEqual(3, expected.Count);
            Assert.AreEqual("IT en Recht", expected.ToList()[0].Title);
            Assert.AreEqual("Title added", expected.ToList()[0].ChangeType, "Title added");
            Assert.AreEqual("Beleidsonderzoek Online", expected.ToList()[1].Title);
            Assert.AreEqual("Title added", expected.ToList()[1].ChangeType, "Title added");
            Assert.AreEqual("Recht en Methode (ReM)", expected.ToList()[2].Title);
            Assert.AreEqual("Title removed", expected.ToList()[2].ChangeType, "Title deleted");
        }

        /// <summary>
        /// Scenario: Method for verifying an exception handling.  
        /// Expectation: The ProcessSourceAccessRightChange function should not call methods except GetSources. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void ExceptionHandlingTest()
        {
            //Arrange
            var exception = new Exception();
            var extraMessage = string.Format(CultureInfo.InvariantCulture, "Error while processing source access rights change for companyid: {0}.", 1) + Environment.NewLine;
            exception.Data.Add("SourceAccessRights", extraMessage);
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Throws(exception);

            //Act
            _target.ProcessSourceAccessRightChange(1);
        }

        /// <summary>
        /// Scenario: Test method to process the user-wise source access right change data with null sub site information.
        /// Expectation: The ProcessSourceAccessRightChange function should call methods to get sources, add sources into table, compare with previous assigned sources, send mail and write logs.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessSourceAccessRightChangeWithNullSubSiteInformationTest()
        {
            //Arrange
            ICollection<SourceAccessRightsChangeDTO> expected = null;
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMaximumRunId(It.IsAny<int>())).Returns(1);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Add(It.IsAny<ICollection<SourceAccessRightsChange>>())).Verifiable();
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChanges);
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SourceAccessRightChangeReportFile(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>(), It.IsAny<string>(), It.IsAny<string>())).Callback((ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChange, string filename, string cultureCode) => { expected = sourceAccessRightsChange; }).Returns(FileByte);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns((List<SiteInformationDTO>)null);
            _mockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUsersForSendSourceAccessRightsChangeReport(It.IsAny<int>())).Returns(UserDataSet);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetTotalRunIdCount(It.IsAny<int>())).Returns(6);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetMinimumRunIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<long> { 1 });
            _mockSourceAccessRightsChangeRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.SetSolrData(It.IsAny<ICollection<SourceAccessRightsChangeDTO>>())).Returns(SourceAccessChanges);

            //Act
            _target.ProcessSourceAccessRightChange(1);

            //Assert
            _mockSourceAccessRightsChangeRepository.Verify();
            Assert.IsNotNull(expected);
            Assert.AreEqual(3, expected.Count);
            Assert.AreEqual("IT en Recht", expected.ToList()[0].Title);
            Assert.AreEqual("Title added", expected.ToList()[0].ChangeType, "Title added");
            Assert.AreEqual("Beleidsonderzoek Online", expected.ToList()[1].Title);
            Assert.AreEqual("Title added", expected.ToList()[1].ChangeType, "Title added");
            Assert.AreEqual("Recht en Methode (ReM)", expected.ToList()[2].Title);
            Assert.AreEqual("Title removed", expected.ToList()[2].ChangeType, "Title deleted");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the source response.
        /// </summary>
        /// <value>
        /// The source response.
        /// </value>
        private static SourceResponse SourceResponse => new SourceResponse
        {
            Sources = new List<SourceItem>
            {
                new SourceItem
                {
                    Title = "IT en Recht",
                    DisplayCode = "IT en Recht",
                    PublisherName = "deLex"
                },
                new SourceItem
                {
                    Title = "Beleidsonderzoek Online",
                    DisplayCode = "Beleidsonderzoek Online",
                    PublisherName = "BJu"
                },
                new SourceItem
                {
                    Title = "Familie & Recht (F&R)",
                    DisplayCode = "F&R",
                    PublisherName = "BJu"
                }
            }
        };

        /// <summary>
        /// Gets the source access changes.
        /// </summary>
        /// <value>
        /// The source access changes.
        /// </value>
        private static ICollection<SourceAccessRightsChangeDTO> SourceAccessChanges => new Collection<SourceAccessRightsChangeDTO>
        {
            new SourceAccessRightsChangeDTO
            {
                CompanyId = 1,
                Publisher = "deLex",
                Title = "IT en Recht",
                ChangeType = "Title added"

            },
            new SourceAccessRightsChangeDTO
            {
                CompanyId = 1,
                Publisher = "BJu",
                Title = "Beleidsonderzoek Online",
                ChangeType = "Title added"
            },
            new SourceAccessRightsChangeDTO
            {
                CompanyId = 1,
                Publisher = "BJu",
                Title = "Recht en Methode (ReM)",
                ChangeType = "Title removed"
            }
        };

        /// <summary>
        /// Gets the no change source data.
        /// </summary>
        /// <value>
        /// The no change source data.
        /// </value>
        private static SourceResponse NoChangeSourceData => new SourceResponse
        {
            Sources = new List<SourceItem>
            {
                new SourceItem
                {
                    Title = "Familie & Recht (F&R)",
                    DisplayCode = "F&R",
                    PublisherName = "BJu"
                },
                new SourceItem
                {
                    Title = "Recht en Methode (ReM)",
                    DisplayCode = "ReM",
                    PublisherName = "BJu"
                }
            }
        };

        /// <summary>
        /// Gets the source access rights changes.
        /// </summary>
        /// <value>
        /// The source access rights changes.
        /// </value>
        private static ICollection<SourceAccessRightsChangeDTO> SourceAccessRightsChanges => new Collection<SourceAccessRightsChangeDTO>
        {
            new SourceAccessRightsChangeDTO
            {
                CompanyId = 1,
                Publisher = "BJu",
                Title = "Familie & Recht (F&R)",
                Source = "F&R"
            },
            new SourceAccessRightsChangeDTO
            {
                CompanyId = 1,
                Publisher = "BJu",
                Title = "Recht en Methode (ReM)",
                Source = "ReM"
            }
        };

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        private static byte[] FileByte => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the user data set with empty email address.
        /// </summary>
        /// <value>
        /// The user data set with empty email address.
        /// </value>
        private static DataSet UserDataSetWithEmptyEmailAddress
        {
            get
            {
                var response = new DataSet("Users")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var userTable = UserDataTableWithEmptyEmailAddress;
                response.Tables.Add(userTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the user data table with empty email address.
        /// </summary>
        /// <value>
        /// The user data table with empty email address.
        /// </value>
        private static DataTable UserDataTableWithEmptyEmailAddress
        {
            get
            {
                var selectedData = new DataTable("User")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("CompId", typeof(int));
                selectedData.Columns.Add("UserId", typeof(int));
                selectedData.Columns.Add("Email", typeof(string));
                var dataRow = selectedData.NewRow();
                dataRow["CompId"] = 1;
                dataRow["UserId"] = 1;
                dataRow["Email"] = string.Empty;
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the sub site informations.
        /// </summary>
        /// <value>
        /// The sub site informations.
        /// </value>
        private static IEnumerable<SiteInformationDTO> SubSiteInformations => new Collection<SiteInformationDTO>
        {
            new SiteInformationDTO
            {
                ID = 1,
                Name = "Legal",
                Code = "LI"
            },
            new SiteInformationDTO
            {
                ID = 2,
                Name = "Public",
                Code = "PI"
            }
        };

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        private static SiteInformationDTO SiteInformation => new SiteInformationDTO
        {
            ID = 1,
            Name = "Legal Intelligence",
            Code = "LI",
            DefaultTheme = "Red",
            IsDefault = true
        };

        /// <summary>
        /// Gets the user data set.
        /// </summary>
        /// <value>
        /// The user data set.
        /// </value>
        private static DataSet UserDataSet
        {
            get
            {
                var response = new DataSet("Users");
                response.Locale = CultureInfo.InvariantCulture;
                var userTable = UserDataTable;
                response.Tables.Add(userTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the user data table.
        /// </summary>
        /// <value>
        /// The user data table.
        /// </value>
        private static DataTable UserDataTable
        {
            get
            {
                var selectedData = new DataTable("User")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("CompId", typeof(int));
                selectedData.Columns.Add("UserId", typeof(int));
                selectedData.Columns.Add("Email", typeof(string));
                var dataRow = selectedData.NewRow();
                dataRow["CompId"] = 1;
                dataRow["UserId"] = 1;
                dataRow["Email"] = "test@test.com";
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["CompId"] = 2;
                dataRow["UserId"] = 2;
                dataRow["Email"] = "test1@test,com";
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        #endregion
    }
}