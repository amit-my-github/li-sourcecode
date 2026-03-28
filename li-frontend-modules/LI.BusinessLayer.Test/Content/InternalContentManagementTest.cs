using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Content.Data;
using LI.BusinessLayer.Crab.Data;
using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Internal content management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class InternalContentManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalContentManagement _target;

        /// <summary>
        /// The mock access code provider
        /// </summary>
        private Mock<IAccessCodeProvider> _mockAccessCodeProvider;

        /// <summary>
        /// The mock internal content helper
        /// </summary>
        private Mock<IInternalContentHelper> _mockInternalContentHelper;

        /// <summary>
        /// The mock internal content repository
        /// </summary>
        private Mock<IInternalContentRepository> _mockInternalContentRepository;

        /// <summary>
        /// The mock internal content author repository
        /// </summary>
        private Mock<IInternalContentAuthorRepository> _mockInternalContentAuthorRepository;

        /// <summary>
        /// The mock internal content keyword repository
        /// </summary>
        private Mock<IInternalContentKeywordRepository> _mockInternalContentKeywordRepository;

        /// <summary>
        /// The mock internal content law area repository
        /// </summary>
        private Mock<IInternalContentLawAreaRepository> _mockInternalContentLawAreaRepository;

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
            _mockAccessCodeProvider = new Mock<IAccessCodeProvider>();
            _mockInternalContentRepository = new Mock<IInternalContentRepository>();
            _mockInternalContentAuthorRepository = new Mock<IInternalContentAuthorRepository>();
            _mockInternalContentKeywordRepository = new Mock<IInternalContentKeywordRepository>();
            _mockInternalContentLawAreaRepository = new Mock<IInternalContentLawAreaRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockInternalContentHelper = new Mock<IInternalContentHelper>();
            var internalContentUnitOfWork = new InternalContentUnitOfWork(_mockInternalContentRepository.Object, _mockInternalContentAuthorRepository.Object, _mockInternalContentKeywordRepository.Object, _mockInternalContentLawAreaRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object);
            _target = new InternalContentManagement(SubSiteCode.DefaultSubSiteCode, _mockAccessCodeProvider.Object, _mockInternalContentHelper.Object, internalContentUnitOfWork)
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

        #region Test Methods

        /// <summary>
        /// Scenario: Request to save internal content with invalid request.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void SaveWithInvalidRequestParameterTest()
        {
            //Act
            var actual = _target.Save(new SaveInternalContentRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Adding new internal content
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddInternalContentTest()
        {
            //Arrange
            var request = GetInternalContentRequest(null);
            const long internalContentId = 1;
            const int companyId = 729;
            var actualDocumentId = string.Empty;
            var actualXmlDocumentIdValue = string.Empty;
            var actualXmlCrabAction = string.Empty;
            var actualEventId = 0;
            _mockInternalContentRepository.Setup(x => x.Add(It.IsAny<InternalContent>())).Returns(internalContentId);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(GetUserInformation());
            _mockInternalContentHelper.Setup(x => x.SendXml(It.IsAny<InternalContentXmlRequest>())).Callback((InternalContentXmlRequest xmlRequest) =>
            {
                actualXmlDocumentIdValue = xmlRequest.DocumentId;
                actualXmlCrabAction = xmlRequest.Action;
            }).Returns(new CrabServiceResponse { Status = ResponseStatus.Success, DocumentId = "9550884" });
            _mockInternalContentRepository.Setup(x => x.UpdateInternalContentDocumentIdentifier(internalContentId, companyId, It.IsAny<string>())).Callback((long contentId, int compId, string documentId) =>
            {
                actualDocumentId = documentId;
            });
            _mockInternalContentHelper.Setup(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int ecompanyId, int euserId, int eventId, string remarks) => 
            {
                actualEventId = eventId;
            });

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual("9550884", actualDocumentId);
            Assert.AreEqual(EventType.AddedInternalContentDocument, actualEventId);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actualXmlDocumentIdValue));
            Assert.AreEqual(CrabActionType.Upload, actualXmlCrabAction);
            _mockInternalContentAuthorRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentAuthor>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentLawArea>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentKeyword>>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.UpdateInternalContentDocumentIdentifier(internalContentId, companyId, "9550884"), Times.Once);
        }

        /// <summary>
        /// Scenario: Adding new internal content when back-end server not responding.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddInternalContentWhenServerNotRespondingTest()
        {
            //Arrange
            var actualEventLogged = 0;
            var expectedEventLogged = EventType.DeletedInternalContentDocument;
            var request = GetInternalContentRequest(null);
            const long internalContentId = 1;
            const int companyId = 729;
            _mockInternalContentRepository.Setup(x => x.Add(It.IsAny<InternalContent>())).Returns(internalContentId);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(GetUserInformation());
            _mockInternalContentHelper.Setup(x => x.SendXml(It.IsAny<InternalContentXmlRequest>())).Throws(new CrabException("Server not responding."));
            _mockInternalContentRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<int>())).Returns(true);
            _mockInternalContentHelper.Setup(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int ecompanyId, int euserId, int eventId, string remarks) =>
            {
                actualEventLogged = eventId;
            });            

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Fail, actual);
            Assert.AreEqual(expectedEventLogged, actualEventLogged);
            _mockInternalContentAuthorRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentAuthor>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentLawArea>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentKeyword>>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.UpdateInternalContentDocumentIdentifier(internalContentId, companyId, "9550884"), Times.Never);
            _mockInternalContentHelper.Verify(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), EventType.DeletedInternalContentDocument, It.IsAny<string>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.UpdateInternalContentDocumentIdentifier(internalContentId, companyId, It.IsAny<string>()), Times.Never);
            _mockInternalContentRepository.Verify(x => x.Delete(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Updating internal content
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInternalContentWithKeepExistingAttachmentTest()
        {
            //Arrange
            const long internalContentId = 1;
            const int companyId = 729;
            var actualEventId = 0;
            var actualInternalContentVersionOnUpdate = string.Empty;
            var actualXmlDocumentIdValue = string.Empty;
            var actualXmlCrabAction = string.Empty;
            var request = GetInternalContentRequest(internalContentId);
            request.FileOperation = FileOperation.Keep;            
            request.Authors.Clear();
            request.LawAreas.Clear();
            request.Keywords.Clear();

            _mockInternalContentRepository.Setup(x => x.IsExist(internalContentId, companyId)).Returns(true);
            _mockInternalContentRepository.Setup(x => x.GetInternalContentDocumentId(internalContentId, companyId)).Returns("9550884");
            _mockInternalContentRepository.Setup(x => x.Update(It.IsAny<InternalContent>())).Callback((InternalContent internalContent) =>
            {
                actualInternalContentVersionOnUpdate = internalContent.Version;
            }).Returns(true);
            _mockInternalContentAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(InternalContentAuthors);
            _mockInternalContentLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(InternalContentLawAreas);
            _mockInternalContentKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(InternalContentKeywords);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(GetUserInformation());
            _mockInternalContentHelper.Setup(x => x.SendXml(It.IsAny<InternalContentXmlRequest>())).Callback((InternalContentXmlRequest xmlRequest) =>
            {
                actualXmlDocumentIdValue = xmlRequest.DocumentId;
                actualXmlCrabAction = xmlRequest.Action;
            }).Returns(new CrabServiceResponse { Status = ResponseStatus.Success });
            _mockInternalContentHelper.Setup(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int ecompanyId, int euserId, int eventId, string remarks) =>
            {
                actualEventId = eventId;
            });

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(InternalContentVersion.Version2, actualInternalContentVersionOnUpdate);
            Assert.AreEqual(EventType.UpdatedInternalContentDocument, actualEventId);
            Assert.AreEqual("9550884", actualXmlDocumentIdValue);
            Assert.AreEqual(CrabActionType.Update, actualXmlCrabAction);
            _mockInternalContentAuthorRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.Update(It.IsAny<InternalContent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Updating internal content with new attachment but failed
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInternalContentFailedWhenNewAttachmentUploadedTest()
        {
            //Arrange
            const long internalContentId = 1;
            const int companyId = 729;
            InternalContent restoredInternalContent = null;
            var request = GetInternalContentRequest(internalContentId);
            request.FileOperation = FileOperation.Upload;
            request.Authors.Remove(request.Authors.First());
            request.Authors.Add("Asariotis, R.");
            request.LawAreas.Remove(request.LawAreas.First());
            request.LawAreas.Add("Internationaal Privaatrecht/IPR");
            request.Keywords.Remove(request.Keywords.First());
            request.Keywords.Add("Privaatrecht");
            _mockInternalContentRepository.Setup(x => x.IsExist(internalContentId, companyId)).Returns(true);
            _mockInternalContentRepository.Setup(x => x.GetInternalContentDocumentId(internalContentId, companyId)).Returns("9550884");
            _mockInternalContentRepository.Setup(x => x.Update(It.IsAny<InternalContent>())).Returns(false);
            _mockInternalContentRepository.Setup(x => x.GetInternalContent(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new InternalContent { Id = 1, FileLocation = "https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf" });
            _mockInternalContentHelper.Setup(x => x.RemoveInternalContentAttachment(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(true);
            _mockInternalContentRepository.Setup(x => x.UpdateInternalContentUploadInformation(It.IsAny<InternalContent>())).Callback((InternalContent internalContent) =>
            {
                restoredInternalContent = internalContent;
            });

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            Assert.IsNotNull(restoredInternalContent);
            Assert.IsTrue(string.IsNullOrWhiteSpace(restoredInternalContent.FileLocation));
            Assert.IsFalse(restoredInternalContent.IsFileUploaded);
            Assert.IsTrue(string.IsNullOrWhiteSpace(restoredInternalContent.UploadedFileName));
            Assert.IsFalse(restoredInternalContent.IsUploadedToBackEnd);
            _mockInternalContentAuthorRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentAuthor>>()), Times.Never);
            _mockInternalContentAuthorRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockInternalContentLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentLawArea>>()), Times.Never);
            _mockInternalContentLawAreaRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockInternalContentKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentKeyword>>()), Times.Never);
            _mockInternalContentKeywordRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockInternalContentRepository.Verify(x => x.Update(It.IsAny<InternalContent>()), Times.Once);
            _mockInternalContentHelper.Verify(x => x.RemoveInternalContentAttachment(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.UpdateInternalContentUploadInformation(It.IsAny<InternalContent>()), Times.Once);
            _mockInternalContentHelper.Verify(x => x.SendXml(It.IsAny<InternalContentXmlRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Updating internal content by change the document relationship
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInternalContentChangeInDocumentRelationTest()
        {
            //Arrange
            const long internalContentId = 1;
            const int companyId = 729;
            var actualEventId = 0;

            var request = GetInternalContentRequest(internalContentId);
            request.RelationType = DocumentRelation.Law;
            request.LawName = "NJ";
            request.FileOperation = FileOperation.Keep;
            request.Authors.Remove(request.Authors.First());
            request.Authors.Add("Asariotis, R.");
            request.LawAreas.Remove(request.LawAreas.First());
            request.LawAreas.Add("Internationaal Privaatrecht/IPR");
            request.Keywords.Remove(request.Keywords.First());
            request.Keywords.Add("Privaatrecht");

            _mockInternalContentRepository.Setup(x => x.IsExist(internalContentId, companyId)).Returns(true);
            _mockInternalContentRepository.Setup(x => x.GetInternalContentDocumentId(internalContentId, companyId)).Returns("9550884");
            _mockInternalContentRepository.Setup(x => x.Update(It.IsAny<InternalContent>())).Returns(true);
            _mockInternalContentAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(InternalContentAuthors);
            _mockInternalContentLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(InternalContentLawAreas);
            _mockInternalContentKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(InternalContentKeywords);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(GetUserInformation());
            _mockInternalContentHelper.Setup(x => x.SendXml(It.IsAny<InternalContentXmlRequest>())).Returns(new CrabServiceResponse { Status = ResponseStatus.Success });
            _mockInternalContentHelper.Setup(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int ecompanyId, int euserId, int eventId, string remarks) =>
            {
                actualEventId = eventId;
            });

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.UpdatedInternalContentDocument, actualEventId);
            _mockInternalContentAuthorRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentAuthor>>()), Times.Once);
            _mockInternalContentAuthorRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentLawArea>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentKeyword>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.Update(It.IsAny<InternalContent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Updating internal content when user removed existing attachment.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInternalContentWithRemoveExistingAttachmentTest()
        {
            //Arrange
            const long internalContentId = 1;
            const int companyId = 729;
            var actualEventId = 0;

            var request = GetInternalContentRequest(internalContentId);
            request.FileOperation = FileOperation.Remove;
            request.Authors.Remove(request.Authors.First());
            request.Authors.Add("Asariotis, R.");
            request.LawAreas.Remove(request.LawAreas.First());
            request.LawAreas.Add("Internationaal Privaatrecht/IPR");
            request.Keywords.Remove(request.Keywords.First());
            request.Keywords.Add("Privaatrecht");

            InternalContent actualInternalContentAfterRemoveAttachment = null;
            _mockInternalContentRepository.Setup(x => x.IsExist(internalContentId, companyId)).Returns(true);
            _mockInternalContentRepository.Setup(x => x.GetInternalContentDocumentId(internalContentId, companyId)).Returns("9550884");
            _mockInternalContentRepository.Setup(x => x.Update(It.IsAny<InternalContent>())).Callback((InternalContent updatedInternalContent) =>
            {
                actualInternalContentAfterRemoveAttachment = updatedInternalContent;
            }).Returns(true);
            _mockInternalContentAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(InternalContentAuthors);
            _mockInternalContentLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(InternalContentLawAreas);
            _mockInternalContentKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(InternalContentKeywords);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(GetUserInformation());
            _mockInternalContentHelper.Setup(x => x.SendXml(It.IsAny<InternalContentXmlRequest>())).Returns(new CrabServiceResponse { Status = ResponseStatus.Success });
            _mockInternalContentHelper.Setup(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int ecompanyId, int euserId, int eventId, string remarks) =>
            {
                actualEventId = eventId;
            });
            _mockInternalContentRepository.Setup(x => x.GetInternalContent(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new InternalContent { Id = 1, FileLocation = "https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf" });
            _mockInternalContentHelper.Setup(x => x.RemoveInternalContentAttachment(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(true);
            
            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.UpdatedInternalContentDocument, actualEventId);
            Assert.IsNotNull(actualInternalContentAfterRemoveAttachment);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actualInternalContentAfterRemoveAttachment.FileLocation));
            Assert.IsFalse(actualInternalContentAfterRemoveAttachment.IsFileUploaded);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actualInternalContentAfterRemoveAttachment.UploadedFileName));
            Assert.IsFalse(actualInternalContentAfterRemoveAttachment.IsUploadedToBackEnd);
            _mockInternalContentAuthorRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentAuthor>>()), Times.Once);
            _mockInternalContentAuthorRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentLawArea>>()), Times.Once);
            _mockInternalContentLawAreaRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<InternalContentKeyword>>()), Times.Once);
            _mockInternalContentKeywordRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.Update(It.IsAny<InternalContent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Updating unauthorized internal content.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void UpdateUnauthorizedInternalContentTest()
        {
            //Arrange
            const long internalContentId = 2;
            const int companyId = 729;
            var request = GetInternalContentRequest(internalContentId);            
            _mockInternalContentRepository.Setup(x => x.IsExist(internalContentId, companyId)).Returns(false);
            
            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            _mockInternalContentRepository.Verify(x => x.Update(It.IsAny<InternalContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Delete internal content when request is not valid
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidRequestTest()
        {
            //Arrange
            var request = new DeleteInternalContentRequest { CompanyId = 729, UserId = 114907 };
            request.DocumentIds.AddRange(new[] { "112563", "885462" });            
            _mockInternalContentRepository.Setup(x => x.GetInternalContents(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new List<InternalContent> { new InternalContent { Id = 1 } });

            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!actual.Any());
        }

        /// <summary>
        /// Scenario: Delete internal contents
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            var actualEventId = 0;
            var fileLocation = "https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf";
            var request = new DeleteInternalContentRequest { CompanyId = 729, UserId = 114907 };
            var deletedDocuments = new[] { "112563", "885462" };
            request.DocumentIds.AddRange(deletedDocuments);
            _mockInternalContentRepository.Setup(x => x.GetInternalContents(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new List<InternalContent> { new InternalContent { Id = 1, CompanyId = 729, DocumentId = "112563" }, new InternalContent { Id = 2, CompanyId = 729, DocumentId = "885462", IsFileUploaded = true, IsUploadedToBackEnd = true, FileLocation = fileLocation } });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("MS Company");
            _mockInternalContentHelper.Setup(x => x.Delete(It.IsAny<string>(), It.IsAny<string>())).Returns(new CrabServiceResponse { Status = ResponseStatus.Success });            
            _mockInternalContentRepository.Setup(x => x.GetInternalContent(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new InternalContent { Id = 1, FileLocation = fileLocation });
            _mockInternalContentHelper.Setup(x => x.RemoveInternalContentAttachment(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(true);
            _mockInternalContentRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<int>())).Returns(true);
            _mockInternalContentHelper.Setup(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int ecompanyId, int euserId, int eventId, string remarks) =>
            {
                actualEventId = eventId;
            });


            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            CollectionAssert.AreEqual(deletedDocuments, actual.ToArray());
            Assert.AreEqual(EventType.DeletedInternalContentDocument, actualEventId);
            _mockInternalContentRepository.Verify(x => x.GetInternalContent(2, 729, string.Empty), Times.Once);
            _mockInternalContentHelper.Verify(x => x.RemoveInternalContentAttachment(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.UpdateInternalContentUploadInformation(It.IsAny<InternalContent>()), Times.Never);
            _mockInternalContentRepository.Verify(x => x.Delete(It.IsAny<long>(), It.IsAny<int>()), Times.Exactly(2));
            _mockInternalContentHelper.Verify(x => x.LogUserAction(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Delete internal contents when back-end service not responding.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteWhenServerNotRespondingTest()
        {
            //Arrange
            var fileLocation = "https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf";
            var request = new DeleteInternalContentRequest { CompanyId = 729, UserId = 114907 };
            request.DocumentIds.AddRange(new[] { "112563", "885462" });
            _mockInternalContentRepository.Setup(x => x.GetInternalContents(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new List<InternalContent> { new InternalContent { Id = 1, CompanyId = 729, DocumentId = "112563" }, new InternalContent { Id = 2, CompanyId = 729, DocumentId = "885462", IsFileUploaded = true, IsUploadedToBackEnd = true, FileLocation = fileLocation } });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("MS Company");
            _mockInternalContentHelper.Setup(x => x.Delete(It.IsAny<string>(), It.IsAny<string>())).Throws(new WebException("Server not responding."));

            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 0);
            _mockInternalContentRepository.Verify(x => x.Delete(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Remove internal content attachment when request doesn't have internal content identifier
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void RemoveInternalContentAttachmentWithInvalidRequestTest()
        {
            //Arrange
            var request = new DeleteInternalContentRequest { CompanyId = 729, UserId = 114907 };

            //Act
            var actual = _target.RemoveInternalContentAttachment(request);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Remove internal content attachment.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void RemoveInternalContentAttachmentTest()
        {
            //Arrange
            InternalContent internalContentAfterRemoveAttachment = null;
            var request = new DeleteInternalContentRequest { CompanyId = 729, UserId = 114907, InternalContentId = 1 };
            _mockInternalContentRepository.Setup(x => x.GetInternalContent(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new InternalContent { Id = 1, FileLocation = "https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf" });
            _mockInternalContentHelper.Setup(x => x.RemoveInternalContentAttachment(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(true);
            _mockInternalContentRepository.Setup(x => x.UpdateInternalContentUploadInformation(It.IsAny<InternalContent>())).Callback((InternalContent internalContent) =>
            {
                internalContentAfterRemoveAttachment = internalContent;
            });

            //Act
            var actual = _target.RemoveInternalContentAttachment(request);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsNotNull(internalContentAfterRemoveAttachment);
            Assert.IsTrue(string.IsNullOrWhiteSpace(internalContentAfterRemoveAttachment.FileLocation));
            Assert.IsFalse(internalContentAfterRemoveAttachment.IsFileUploaded);
            Assert.IsTrue(string.IsNullOrWhiteSpace(internalContentAfterRemoveAttachment.UploadedFileName));
            Assert.IsFalse(internalContentAfterRemoveAttachment.IsUploadedToBackEnd);
            _mockInternalContentRepository.Verify(x => x.GetInternalContent(1, 729, string.Empty), Times.Once);
            _mockInternalContentHelper.Verify(x => x.RemoveInternalContentAttachment(729, 1, It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            _mockInternalContentRepository.Verify(x => x.UpdateInternalContentUploadInformation(It.IsAny<InternalContent>()), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the add internal content request.
        /// </summary>
        /// <returns>
        /// Returns Save internal content request
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.SaveInternalContentRequest.set_Text(System.String)")]
        private static SaveInternalContentRequest GetInternalContentRequest(long? internalContentId)
        {
            var request = new SaveInternalContentRequest
            {
                Id = internalContentId,
                Action = internalContentId.HasValue && internalContentId.Value > 0 ? CrabActionType.Update : CrabActionType.Upload,
                FileOperation = FileOperation.Upload,
                CompanyId = 729,
                UserId = 114907,
                UploadedByUserId = 114907,
                UniqueId = "8b9b9d5b-dab2-49b6-bd4e-3010415ec273",
                Title = "Internal content title",
                DocumentType = "Vaan",
                Topic = "Algemeen",
                PublicationDate = new DateTime(2023, 03, 31),
                EnactmentDate = new DateTime(2023, 03, 31),
                Language = "Dutch",
                Text = "<strong>Internal Content</strong><p>This is internal content text</p>This is dutch version of internal content",
                RelationType = DocumentRelation.Ecli,
                SearchNumber = "ECLI:NL:HR:2022:349",
                Institution = "Hoge Raad",
                IsOpenInViewer = true,
                UploadedFileName = "internal-content-attachment.pdf",
                IsFileUploaded = true,
                IsUploadedToBackEnd = true,  
                FileLocation = "https://files.legal.comx/remote.php/webdav/upload/729/Knowhow/8b9b9d5b-dab2-49b6-bd4e-3010415ec273.pdf"
            };
            request.Authors.AddRange(InternalContentAuthors.Select(x => x.Author).ToList());
            request.LawAreas.AddRange(InternalContentLawAreas.Select(x => x.LawArea).ToList());
            request.Keywords.AddRange(InternalContentKeywords.Select(x => x.Keyword).ToList());
            return request;
        }


        /// <summary>
        /// Gets the user information.
        /// </summary>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        private static AppUserDTO GetUserInformation()
        {
            return new AppUserDTO
            {
                Email = "admin@ms.comx",
                CompID = 729,
                CompanyName = "MS Company"
            };
        }

        /// <summary>
        /// Gets the internal content author list.
        /// </summary>
        /// <returns>
        /// Returns internal content authors
        /// </returns>
        private static ICollection<InternalContentAuthor> InternalContentAuthors => new List<InternalContentAuthor>()
        {
            new InternalContentAuthor{Id = 1, Author = "Adam, A."},
            new InternalContentAuthor{Id = 2, Author = "Baak ter, M.H.J.M."},
            new InternalContentAuthor{Id = 3, Author = "Caanen, J.C."}
        };

        /// <summary>
        /// Gets the internal content law areas.
        /// </summary>
        /// <returns>
        /// Returns internal content law areas
        /// </returns>
        private static ICollection<InternalContentLawArea> InternalContentLawAreas => new List<InternalContentLawArea>()
        {
            new InternalContentLawArea{Id = 1, LawArea = "Algemeen"},
            new InternalContentLawArea{Id = 2, LawArea = "Bank- en effectenrecht"},
            new InternalContentLawArea{Id = 3, LawArea = "Gezondheidsrecht"}
        };

        /// <summary>
        /// Gets or sets the get internal content keywords.
        /// </summary>
        /// <value>
        /// The get internal content keywords.
        /// </value>
        private static ICollection<InternalContentKeyword> InternalContentKeywords => new List<InternalContentKeyword>
        {
            new InternalContentKeyword{Id = 1, Keyword = "Arbeids"},
            new InternalContentKeyword{Id = 2, Keyword = "Sociaal"},
            new InternalContentKeyword{Id = 3, Keyword = "Recht"},
        };

        #endregion

    }
}
