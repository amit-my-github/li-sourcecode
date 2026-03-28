using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IDossierRepository = LI.Data.Repository.Dossier.IDossierRepository;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Test class for newsletter
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class NewsletterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewsletter _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock newsletter recipient repository
        /// </summary>
        private Mock<INewsletterRecipientRepository> _mockNewsletterRecipientRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<Data.Repository.User.IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The newsletter unit of work
        /// </summary>
        private INewsletterUnitOfWork _newsletterUnitOfWork;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock newsletter external recipient repository
        /// </summary>
        private Mock<INewsletterExternalRecipientRepository> _mockNewsletterExternalRecipientRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock newsletter recipient dept repository
        /// </summary>
        private Mock<INewsletterRecipientDeptRepository> _mockNewsletterRecipientDeptRepository;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<Data.Repository.User.IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockNewsletterRecipientRepository = new Mock<INewsletterRecipientRepository>();
            _mockNewsletterRecipientRepository.SetupAllProperties();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierDocRepository.SetupAllProperties();
            _mockNewsletterExternalRecipientRepository = new Mock<INewsletterExternalRecipientRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierNoteRepository.SetupAllProperties();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockDossierHeaderAlertMappingRepository.SetupAllProperties();
            _mockNewsletterRecipientDeptRepository = new Mock<INewsletterRecipientDeptRepository>();
            _mockNewsletterRecipientDeptRepository.SetupAllProperties();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _newsletterUnitOfWork = new NewsletterUnitOfWork(_mockDossierRepository.Object, _mockNewsletterRecipientRepository.Object, _mockAppUserRepository.Object, _mockDossierDocRepository.Object, _mockNewsletterExternalRecipientRepository.Object, _mockCompanyRepository.Object, _mockDossierNoteRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockNewsletterRecipientDeptRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new Newsletter("LI", _newsletterUnitOfWork) 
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
        /// Scenario: User clicks on edit distribution list icon.
        /// Expectation: partial view display with private distribution option. 
        ///</summary>
        [TestMethod]
        public void GetNewsletterDetailsForPrivateDistributionTest()
        {
            //Arrange 
            const long newsletterId = 1981;
            var expectedResult = Common.TestData.DossierInfoWithPrivateDistribution;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockNewsletterRecipientRepository.Setup(x => x.GetExternalRecipientEmailAddresses(It.IsAny<long>())).Returns(new List<string> { "test@test.comx", "test1@test.comx" });
            _mockDossierDocRepository.Setup(x => x.IsPrivateNoteExist(It.IsAny<long>())).Returns(true);

            //Act
            var actual = _target.GetNewsletterDistributionDetails(newsletterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Name, actual.NewsletterName);
            Assert.AreEqual(expectedResult.NewsletterDistributionListType, actual.NewsletterDistributionListType);
            Assert.IsNotNull(actual.UserDistribution);
            Assert.AreEqual(0, actual.UserDistribution.Count);
            Assert.IsNotNull(actual.ExternalRecipients);
            Assert.IsNull(actual.SubscribeFrom);
            Assert.IsNull(actual.SubscriptionType);
            Assert.IsTrue(actual.IsPrivateNoteExist);
        }

        /// <summary>
        /// Scenario: User clicks on edit distribution list icon.
        /// Expectation: partial view display with company distribution option. 
        ///</summary>
        [TestMethod]
        public void GetNewsletterDetailsForCompanyDistributionTest()
        {
            //Arrange 
            const long newsletterId = 1981;
            const string subScriptionDate = "12/12/2018";
            var expectedResult = Common.TestData.DossierInfoWithCompanyDistribution;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockNewsletterRecipientRepository.Setup(x => x.GetExternalRecipientEmailAddresses(It.IsAny<long>())).Returns(new List<string> { "test@test.comx", "test1@test.comx" });
            _mockDossierDocRepository.Setup(x => x.IsPrivateNoteExist(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.GetNewsletterDistributionDetails(newsletterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Name, actual.NewsletterName);
            Assert.AreEqual(expectedResult.NewsletterDistributionListType, actual.NewsletterDistributionListType);
            Assert.IsNotNull(actual.UserDistribution);
            Assert.AreEqual(0, actual.UserDistribution.Count);
            Assert.IsNotNull(actual.ExternalRecipients);
            Assert.IsNotNull(actual.SubscribeFrom);
            Assert.IsNotNull(actual.SubscriptionType);
            Assert.AreEqual(Convert.ToDateTime(subScriptionDate, CultureInfo.InvariantCulture), actual.SubscribeFrom.Value);
            Assert.AreEqual(NewsletterSubscriptionType.None, actual.SubscriptionType);
            Assert.IsFalse(actual.IsPrivateNoteExist);
        }

        /// <summary>
        /// Scenario: User clicks on edit distribution list icon.
        /// Expectation: partial view display with group distribution option and display user list and group list. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetNewsletterDetailsForGroupDistributionTest()
        {
            //Arrange 
            const long newsletterId = 1981;
            var expectedResult = Common.TestData.DossierInfoWithGroupDistribution;
            var newsletterRecipientData = Common.TestData.NewsletterRecipientData;
            var newsletterRecipientAndDeptData = new List<UserSharingData>
            {
                new UserSharingData
                {
                    ItemType = SharingTypeFilter.Department,
                    Department = DepartmentType.NoDepartmentv2
                },
                new UserSharingData
                {
                    ItemType = SharingTypeFilter.User,
                    UserId = 11741,
                    UserName = "Test User 1"
                },
                new UserSharingData
                {
                    ItemType = SharingTypeFilter.User,
                    UserId = 12857,
                    UserName = "Test User 2"
                }
            };
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientDetails(It.IsAny<long>())).Returns(newsletterRecipientData);
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string>{ DepartmentType.NoDepartmentv2 });
            _mockNewsletterRecipientRepository.Setup(x => x.GetExternalRecipientEmailAddresses(It.IsAny<long>())).Returns(new List<string> { "test@test.comx", "test1@test.comx" });
            const string subscriptionDate = "12/12/2018";
            _mockDossierDocRepository.Setup(x => x.IsPrivateNoteExist(It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.GetNewsletterDistributionDetails(newsletterId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult.Name, actual.NewsletterName);
            Assert.AreEqual(expectedResult.NewsletterDistributionListType, actual.NewsletterDistributionListType);
            Assert.AreEqual(newsletterRecipientAndDeptData.Count, actual.UserDistribution.Count);
            Assert.AreEqual(newsletterRecipientAndDeptData[1].ItemType, actual.UserDistribution.ElementAt(1).ItemType);
            Assert.AreEqual(newsletterRecipientAndDeptData[2].ItemType, actual.UserDistribution.ElementAt(2).ItemType);
            Assert.IsNotNull(actual.ExternalRecipients);
            Assert.IsNotNull(actual.SubscribeFrom);
            Assert.IsNotNull(actual.SubscriptionType);
            Assert.AreEqual(Convert.ToDateTime(subscriptionDate, CultureInfo.InvariantCulture), actual.SubscribeFrom.Value);
            Assert.AreEqual(NewsletterSubscriptionType.Week, actual.SubscriptionType);
            Assert.IsFalse(actual.IsPrivateNoteExist);
        }

        /// <summary>
        /// Scenario: User clicks on save button in newsletter distribution partial view with company distribution option
        /// Expectation: Return success as status and Data will be save with company distribution option and light box will close
        ///</summary>
        [TestMethod]
        public void SaveNewsletterDistributionForCompanyAccessTest()
        {
            //Arrange 
            var newsletterRequest = Common.TestData.NewsletterDistributionWithCompanyAccessRequest;
            var expectedResult = Common.TestData.DossierInfoWithGroupDistribution;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockDossierRepository.Setup(x => x.GetOwnerCompanyId(It.IsAny<long>())).Returns(2);
            _mockAppUserRepository.Setup(x => x.GetUserIdsByEmailAddresses(It.IsAny<List<string>>())).Returns(RegisteredUsers);
            _mockNewsletterRecipientRepository.Setup(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>())).Verifiable();
            _mockNewsletterRecipientDeptRepository.Setup(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCurrentCompanyUserIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new
                List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string> { "IT", "QA", "Development" });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetSharedDepartmentUserIds(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockNewsletterRecipientRepository.Setup(x => x.SaveNewsletterRecipientsDetails(It.IsAny<ICollection<int>>(), It.IsAny<long>(), It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SaveNewsletterDistribution(newsletterRequest);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterRecipientRepository.Verify(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientDeptRepository.Verify(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientRepository.Verify(x => x.SaveNewsletterRecipientsDetails(It.IsAny<ICollection<int>>(), It.IsAny<long>(), It.IsAny<string>()), Times.Once);
            _mockDossierRepository.Verify(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: User clicks on save button in newsletter distribution with ExternalRecipient
        /// Expectation: Return success as status and Data will be save with company distribution option and light-box will close
        ///</summary>
        [TestMethod]
        public void SaveNewsletterDistributionWithExternalRecipientTest()
        {
            //Arrange 
            var newsletterRequest = Common.TestData.NewsletterDistributionWithCompanyAccessRequest;
            var expectedResult = Common.TestData.DossierInfoWithGroupDistribution;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockDossierRepository.Setup(x => x.GetOwnerCompanyId(It.IsAny<long>())).Returns(2);
            _mockAppUserRepository.Setup(x => x.GetUserIdsByEmailAddresses(It.IsAny<List<string>>())).Returns(RegisteredUsers);
            _mockNewsletterRecipientRepository.Setup(x => x.GetExternalRecipients(It.IsAny<long>())).Returns(new List<int> { 3, 4 });
            _mockNewsletterRecipientRepository.Setup(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>())).Verifiable();
            _mockNewsletterRecipientDeptRepository.Setup(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCurrentCompanyUserIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new
                List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string> { "IT", "QA", "Development" });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetSharedDepartmentUserIds(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockNewsletterRecipientRepository.Setup(x => x.SaveNewsletterRecipientsDetails(It.IsAny<ICollection<int>>(), It.IsAny<long>(), It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SaveNewsletterDistribution(newsletterRequest);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterRecipientRepository.Verify(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientDeptRepository.Verify(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientRepository.Verify(x => x.SaveNewsletterRecipientsDetails(It.IsAny<ICollection<int>>(), It.IsAny<long>(), It.IsAny<string>()), Times.Once);
            _mockDossierRepository.Verify(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: User clicks on save button in newsletter distribution partial view with private distribution option
        /// Expectation: Return success as status and Data will be save with private distribution option and lightbox will close
        ///</summary>
        [TestMethod]
        public void SaveNewsletterDistributionForIndividualAccessTest()
        {
            //Arrange 
            var newsletterRequest = Common.TestData.NewsletterDistributionWithPrivateAccessRequest;
            var expectedResult = Common.TestData.DossierInfoWithGroupDistribution;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string> { "IT", "QA", "Development" });
            _mockDossierRepository.Setup(x => x.GetOwnerCompanyId(It.IsAny<long>())).Returns(2);
            _mockNewsletterRecipientRepository.Setup(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>())).Verifiable();
            _mockNewsletterRecipientDeptRepository.Setup(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCurrentCompanyUserIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new
                List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string> { "IT", "QA", "Development" });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetSharedDepartmentUserIds(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockDossierRepository.Setup(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SaveNewsletterDistribution(newsletterRequest);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterRecipientRepository.Verify(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientDeptRepository.Verify(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>()), Times.Once);
            _mockDossierRepository.Verify(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: User clicks on save button in newsletter distribution partial view with group distribution option
        /// Expectation: Return success as status and Data will be save with group distribution option and light box will close
        ///</summary>
        [TestMethod]
        public void SaveNewsletterDistributionForGroupAccessTest()
        {
            //Arrange 
            var newsletterRequest = Common.TestData.NewsletterDistributionWithGroupAccessRequest;
            var expectedResult = Common.TestData.DossierInfoWithGroupDistribution;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(expectedResult);
            _mockNewsletterRecipientRepository.Setup(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>())).Verifiable();
            _mockNewsletterRecipientDeptRepository.Setup(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCurrentCompanyUserIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new
                List<int> {115416, 113233, 45666, 123465, 11432});
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string> {"IT", "QA", "Development"});
            _mockDossierRepository.Setup(x => x.GetOwnerCompanyId(It.IsAny<long>())).Returns(2);
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetSharedDepartmentUserIds(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int> {115416, 113233, 45666, 123465, 11432});
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11741, 12857 });
            _mockNewsletterRecipientRepository.Setup(x=>x.SaveNewsletterRecipientsDetails(It.IsAny<ICollection<int>>(), It.IsAny<long>(), It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x=>x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SaveNewsletterDistribution(newsletterRequest);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterRecipientRepository.Verify(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientDeptRepository.Verify(x=>x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientRepository.Verify(x=>x.SaveNewsletterRecipientsDetails(It.IsAny<ICollection<int>>(), It.IsAny<long>(), It.IsAny<string>()), Times.AtLeast(2));
            _mockDossierRepository.Verify(x=>x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: User clicks on save button in newsletter distribution partial view with no external users and private sharing.
        /// Expectation: Return success as status and Data will be save with private sharing option and light box will close
        ///</summary>
        [TestMethod]
        public void SaveNewsletterDistributionWithNoExternalRecipientTest()
        {
            //Arrange 
            var newsletterRequest = NewsletterDistributionWithNoExternalRecipientOnly;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetOwnerCompanyId(It.IsAny<long>())).Returns(2);
            _mockAppUserRepository.Setup(x => x.GetUserIdsByEmailAddresses(It.IsAny<List<string>>())).Returns(RegisteredUsers);
            _mockNewsletterRecipientRepository.Setup(x => x.GetExternalRecipients(It.IsAny<long>())).Returns(new List<int> { 3, 4 });
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteExternalRecipients(It.IsAny<long>(), It.IsAny<List<int>>()));
            _mockNewsletterRecipientRepository.SetupSequence(x => x.IsRecipientExist(It.IsAny<int>(), It.IsAny<long>())).Returns(true).Returns(false);
            _mockNewsletterRecipientRepository.Setup(x => x.SaveExternalRecipient(It.IsAny<long>(), It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11741, 12857 });
            _mockNewsletterRecipientRepository.Setup(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>())).Verifiable();
            _mockNewsletterRecipientDeptRepository.Setup(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCurrentCompanyUserIds(It.IsAny<int>(), It.IsAny<int>())).Returns(new
                List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetNewsletterRecipientDepartments(It.IsAny<long>())).Returns(new List<string> { "IT", "QA", "Development" });
            _mockNewsletterRecipientDeptRepository.Setup(x => x.GetSharedDepartmentUserIds(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int> { 115416, 113233, 45666, 123465, 11432 });
            _mockDossierRepository.Setup(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SaveNewsletterDistribution(newsletterRequest);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterRecipientRepository.Verify(x => x.RemoveNewsletterRecipientsData(It.IsAny<long>()), Times.Once);
            _mockNewsletterRecipientDeptRepository.Verify(x => x.RemoveNewsletterRecipientDepartmentData(It.IsAny<long>()), Times.Once);
            _mockDossierRepository.Verify(x => x.UpdateNewsletterDistributionAccessType(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: User clicks on save button in newsletter distribution partial view with company distribution option
        /// Expectation: Return no access as status and Data will be note be save
        ///</summary>
        [TestMethod]
        public void SaveNewsletterDistributionWithNoAccessTest()
        {
            //Arrange 
            var newsletterRequest = Common.TestData.NewsletterDistributionWithCompanyAccessRequest;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveNewsletterDistribution(newsletterRequest);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void SaveNewsletterDistributionWithNullRequestTest()
        {
            //Act
            var actual = _target.SaveNewsletterDistribution(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user click on save button after removing all the external recipients.
        /// Expectation: Result should not be null and returns success.
        ///</summary>
        [TestMethod]
        public void AddNewsletterExternalRecipientsEmailNoExternalRecipientTest()
        {
            //Arrange
            var po = new PrivateObject(_target);
            var newsletterRecipients = NewsletterRecipients;
            newsletterRecipients.ExternalRecipients.Clear();

            //Act
            var actual = po.Invoke("AddNewsletterExternalRecipientsEmail", new object[] { newsletterRecipients, RegisteredUsers }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.DeleteExternalRecipients(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user click on save button after adding external recipient email ids.
        /// Expectation: Result should not be null and returns success.
        ///</summary>
        [TestMethod]
        public void AddNewsletterExternalRecipientsEmailTest()
        {
            //Arrange
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("AddNewsletterExternalRecipientsEmail", new object[] { NewsletterRecipients, new List<AppUserDTO>()}, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.SaveExternalRecipient(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user click on save button after adding external recipient email ids and external recipient already exists with respect to newsletter id.
        /// Expectation: Result should not be null and returns not allowed.
        ///</summary>
        [TestMethod]
        public void AddNewsletterExternalRecipientsEmailAlreadyExistTest()
        {
            //Arrange
            var po = new PrivateObject(_target);
            _mockNewsletterExternalRecipientRepository.Setup(x => x.IsRecipientExist(It.IsAny<long>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = po.Invoke("AddNewsletterExternalRecipientsEmail", new object[] { NewsletterRecipients, new List<AppUserDTO>() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotAllowed, actual);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.DeleteExternalRecipients(It.IsAny<long>()), Times.Never);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.SaveExternalRecipient(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user click on save button after new recipients other than already existing email ids with respect to newsletter id.
        /// Expectation: Result should not be null and returns success.
        ///</summary>
        [TestMethod]
        public void AddNewsletterExternalRecipientsEmailDeleteAlreadyExistAndAddNewTest()
        {
            //Arrange
            var po = new PrivateObject(_target);
            _mockNewsletterExternalRecipientRepository.Setup(x => x.IsRecipientExist(It.IsAny<long>(), It.IsAny<string>())).Returns(false);
            _mockNewsletterExternalRecipientRepository.Setup(x => x.GetExternalRecipients(It.IsAny<long>())).Returns(new List<string> {"test@testy.comx"});

            //Act
            var actual = po.Invoke("AddNewsletterExternalRecipientsEmail", new object[] { NewsletterRecipients, new List<AppUserDTO>() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.DeleteExternalRecipientByEmail(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.DeleteExternalRecipients(It.IsAny<long>()), Times.Never);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.SaveExternalRecipient(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user click on save button after adding recipient and recipient already exist with respect to newsletter id.
        /// Expectation: Result should not be null and returns not allowed.
        ///</summary>
        [TestMethod]
        public void SaveExternalRecipientNotAllowedWhileAddingRecipientEmailTest()
        {
            //Arrange 
            var po = new PrivateObject(_target);
            _mockNewsletterExternalRecipientRepository.Setup(x => x.IsRecipientExist(It.IsAny<long>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = po.Invoke("SaveExternalRecipient", new object[] { NewsletterRecipients }, CultureInfo.InvariantCulture);

            //Assert,
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotAllowed, actual);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.DeleteExternalRecipients(It.IsAny<long>()), Times.Never);
            _mockNewsletterExternalRecipientRepository.Verify(x => x.SaveExternalRecipient(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the registered users.
        /// </summary>
        /// <value>
        /// The registered users.
        /// </value>
        private static ICollection<AppUserDTO> RegisteredUsers
        {
            get
            {
                return new List<AppUserDTO>
                {
                    new AppUserDTO {UserID = 1, Email = "abc@xyz.comx"},
                    new AppUserDTO {UserID = 2, Email = "test@test.comx"},
                    new AppUserDTO {UserID = 3, Email = "test1@test1.comx"}
                };
            }
        }

        /// <summary>
        /// Gets the newsletter recipients.
        /// </summary>
        /// <value>
        /// The newsletter recipients.
        /// </value>
        public static NewsletterDistributionRequest NewsletterRecipients
        {
            get
            {
                var response = new NewsletterDistributionRequest
                {
                    NewsletterId = 957,
                    CompanyId = 2,
                    UserId = 11741,
                    DistributionType = SharingTypes.Group
                };
                response.UserDistribution.AddRange(Common.TestData.UserDistribution);
                response.ExternalRecipients.AddRange(new List<string> { "test@test.comx", "test@test.comx" });
                return response;
            }
        }

        /// <summary>
        /// Gets the newsletter distribution with no external recipient only.
        /// </summary>
        /// <value>
        /// The newsletter distribution with no external recipient only.
        /// </value>
        public static NewsletterDistributionRequest NewsletterDistributionWithNoExternalRecipientOnly
        {
            get
            {
                var response = new NewsletterDistributionRequest
                {
                    NewsletterId = 957,
                    CompanyId = 2,
                    UserId = 11741,
                    DistributionType = SharingTypes.Private
                };
                return response;
            }
        }

        #endregion
    }
}
