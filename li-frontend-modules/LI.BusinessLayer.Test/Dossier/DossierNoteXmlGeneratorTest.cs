using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier note XML generator test class
    /// </summary>
    [TestClass]
    public class DossierNoteXmlGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierNoteXmlGenerator _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock access code provider
        /// </summary>
        private Mock<IAccessCodeProvider> _mockAccessCodeProvider;

        /// <summary>
        /// The user detail
        /// </summary>
        private readonly AppUserDTO _userDetail = new AppUserDTO { CompID = 1, CompanyName = "XYZ", UserID = 444, Email = "User1@xyz.com" };

        /// <summary>
        /// The dossier note detail
        /// </summary>
        private readonly DossierNoteDTO _dossierNoteDetail = new DossierNoteDTO { ID = 123, Uuid = "f4041b11-2316-4208-aef9-15e16eb4ab98" };

        /// <summary>
        /// The dossier note document
        /// </summary>
        private readonly DossierNoteDocument _dossierNoteDocument = new DossierNoteDocument { NoteId = 123, Title = "This is newly uploaded", Text = "Note text", Link = "abc@xyz.com", DossierId = 56, UserId = 444 };

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockAccessCodeProvider = new Mock<IAccessCodeProvider>();

            _mockAppUserRepository.Setup(x => x.GetUserDataForDossierNoteIndexing(It.IsAny<List<int>>())).Returns(new List<AppUserDTO> { _userDetail });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDataForIndexing(It.IsAny<List<long>>())).Returns(new List<DossierNoteDTO> { _dossierNoteDetail });

            _target = new DossierNoteXmlGenerator("LI", _mockAccessCodeProvider.Object, _mockAppUserRepository.Object, _mockDossierNoteRepository.Object)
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
        /// Scenario: Test GenerateXmlForUploadDossierNote with valid data
        /// Expectation: Actual xml should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateXmlForUploadDossierNoteTest()
        {
            //Arrange 
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            var dossierNote = GetDossierNoteXml(CrabActionType.Upload, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, null);
            var recordsElement = new XElement("Records");
            recordsElement.Add(dossierNote);
            var batchElement = new XElement("Batch");
            batchElement.Add(recordsElement);
            var expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + batchElement.ToString(SaveOptions.DisableFormatting);
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);

            //Act
            var actual = _target.GenerateXmlForAddDossierNote(new List<DossierNoteDocument> { _dossierNoteDocument });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GenerateXmlForUpdateDossierNote with valid data
        /// Expectation: Actual xml should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateXmlForUpdateDossierNoteTest()
        {
            //Arrange 
            _dossierNoteDocument.IsPublic = true;
            _dossierNoteDetail.DocumentID = "123456";
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), "PUBLIC");
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            var dossierNote = GetDossierNoteXml(CrabActionType.Update, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, _dossierNoteDetail.DocumentID);
            var recordsElement = new XElement("Records");
            recordsElement.Add(dossierNote);
            var batchElement = new XElement("Batch");
            batchElement.Add(recordsElement);
            var expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + batchElement.ToString(SaveOptions.DisableFormatting);
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePublicAccessCode(It.IsAny<long>())).Returns(accessCode);

            //Act
            var actual = _target.GenerateXmlForUpdateDossierNote(new List<DossierNoteDocument> { _dossierNoteDocument });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GenerateDossierNoteXml with null data
        /// Expectation: Xml returned should be null
        /// </summary>
        [TestMethod]
        public void GenerateDossierNoteXmlWithNullDataTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GenerateDossierNoteXml", new object[] { null, CrabActionType.Upload }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GenerateDossierNoteXml with valid data
        /// Expectation: Actual xml should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateDossierNoteXmlWithValidDataTest()
        {
            //Assert
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            var dossierNote = GetDossierNoteXml(CrabActionType.Upload, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, null);
            var recordsElement = new XElement("Records");
            recordsElement.Add(dossierNote);
            var batchElement = new XElement("Batch");
            batchElement.Add(recordsElement);
            var expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + batchElement.ToString(SaveOptions.DisableFormatting);
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("GenerateDossierNoteXml", new object[] { new List<DossierNoteDocument> { _dossierNoteDocument }, CrabActionType.Upload }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetXmlElementForAddOrUpdate for add with mandatory data
        /// Expectation: Actual xml generated should be same as expected
        /// </summary>
        [TestMethod]
        public void GetXmlElementForAddWithMandatoryDataTest()
        {
            //Arrange 
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);
            var expected = GetDossierNoteXml(CrabActionType.Upload, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, null);

            //Act
            var po = new PrivateObject(_target);
            var actual = (XElement)po.Invoke("GetXmlElementForAddOrUpdate", new object[] { _dossierNoteDocument, _userDetail, _dossierNoteDetail, true }, CultureInfo.InvariantCulture);


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.ToString(SaveOptions.DisableFormatting), actual.ToString(SaveOptions.DisableFormatting));
        }

        /// <summary>
        /// Scenario: Test GetXmlElementForAddOrUpdate for add with all data
        /// Expectation: Actual xml generated should be same as expected
        /// </summary>
        [TestMethod]
        public void GetXmlElementForAddWithAllDataTest()
        {
            //Arrange 
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            _dossierNoteDocument.PublicationDate = DateTime.Now;
            _dossierNoteDocument.Author = "tester";
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);
            var expected = GetDossierNoteXml(CrabActionType.Upload, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, _dossierNoteDocument.PublicationDate, _dossierNoteDocument.Author, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, null);

            //Act
            var po = new PrivateObject(_target);
            var actual = (XElement)po.Invoke("GetXmlElementForAddOrUpdate", new object[] { _dossierNoteDocument, _userDetail, _dossierNoteDetail, true }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.ToString(SaveOptions.DisableFormatting), actual.ToString(SaveOptions.DisableFormatting));
        }

        /// <summary>
        /// Scenario: Test GetXmlElementForAddOrUpdate for update with mandatory data
        /// Expectation: Actual xml generated should be same as expected
        /// </summary>
        [TestMethod]
        public void GetXmlElementForUpdateWithMandatoryDataTest()
        {
            //Arrange 
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            _dossierNoteDetail.DocumentID = "123456";
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);
            var expected = GetDossierNoteXml(CrabActionType.Update, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, _dossierNoteDetail.DocumentID);

            //Act
            var po = new PrivateObject(_target);
            var actual = (XElement)po.Invoke("GetXmlElementForAddOrUpdate", new object[] { _dossierNoteDocument, _userDetail, _dossierNoteDetail, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.ToString(SaveOptions.DisableFormatting), actual.ToString(SaveOptions.DisableFormatting));
        }

        /// <summary>
        /// Scenario: Test GetXmlElementForAddOrUpdate for update with all data
        /// Expectation: Actual xml generated should be same as expected
        /// </summary>
        [TestMethod]
        public void GetXmlElementForUpdateWithAllDataTest()
        {
            //Arrange 
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            _dossierNoteDocument.PublicationDate = DateTime.Now;
            _dossierNoteDocument.Author = "tester";
            _dossierNoteDetail.DocumentID = "123456";
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);
            var expected = GetDossierNoteXml(CrabActionType.Update, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, _dossierNoteDocument.PublicationDate, _dossierNoteDocument.Author, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, _dossierNoteDetail.DocumentID);

            //Act
            var po = new PrivateObject(_target);
            var actual = (XElement)po.Invoke("GetXmlElementForAddOrUpdate", new object[] { _dossierNoteDocument, _userDetail, _dossierNoteDetail, false }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.ToString(SaveOptions.DisableFormatting), actual.ToString(SaveOptions.DisableFormatting));
        }

        /// <summary>
        /// Scenario: Test ConvertToXml with valid xml element
        /// Expectation: Actual xml and expected xml should be same
        /// </summary>
        [TestMethod]
        public void ConvertToXmlTest()
        {
            //Arrange 
            var element = new XElement("Records");

            //Act
            var po = new PrivateType(typeof(DossierNoteXmlGenerator));
            var actual = po.InvokeStatic("ConvertToXml", new object[] { element }, CultureInfo.InvariantCulture);
            const string expected = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Records />";

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GenerateDossierNoteBatch for upload dossiernote
        /// Expectation: Actual xml and expected xml should be same
        /// </summary>
        [TestMethod]
        public void GenerateDossierNoteBatchForUploadDossierNoteTest()
        {
            //Arrange 
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            var dossierNote1 = GetDossierNoteXml(CrabActionType.Upload, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, null);

            var recordsElement = new XElement("Records");
            recordsElement.Add(dossierNote1);
            var expectedElement = new XElement("Batch");
            expectedElement.Add(recordsElement);
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);

            //Act
            var po = new PrivateObject(_target);
            var actual = (XElement)po.Invoke("GenerateDossierNoteBatch", new object[] { new List<DossierNoteDocument> { _dossierNoteDocument }, CrabActionType.Upload }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedElement.ToString(SaveOptions.DisableFormatting), actual.ToString(SaveOptions.DisableFormatting));
        }

        /// <summary>
        /// Scenario: Test GenerateDossierNoteBatch for update dossiernote
        /// Expectation: Actual xml and expected xml should be same
        /// </summary>
        [TestMethod]
        public void GenerateDossierNoteBatchForUpdateDossierNoteTest()
        {
            //Arrange 
            _dossierNoteDetail.DocumentID = "123456";
            var accessCode = GetDossierNoteAccessCode(_dossierNoteDocument.DossierId.ToString(CultureInfo.InvariantCulture), _dossierNoteDocument.UserId.ToString(CultureInfo.InvariantCulture));
            var url = string.Format(CultureInfo.InvariantCulture, "https://localhost/LIWeb/Permalink.aspx?dnid={0}", _dossierNoteDetail.Uuid);
            var dossierNote1 = GetDossierNoteXml(CrabActionType.Update, _dossierNoteDocument.UserId, _dossierNoteDocument.DossierId, accessCode, "DOSSIER_NOTE", _dossierNoteDocument.Link, _dossierNoteDocument.Title, _dossierNoteDocument.Text, null, null, _userDetail.CompID, _userDetail.CompanyName, _userDetail.Email, url, _dossierNoteDetail.DocumentID);

            var recordsElement = new XElement("Records");
            recordsElement.Add(dossierNote1);
            var expectedElement = new XElement("Batch");
            expectedElement.Add(recordsElement);
            _mockAccessCodeProvider.Setup(x => x.GetDossierNotePrivateAccessCode(It.IsAny<long>(), It.IsAny<int>())).Returns(accessCode);

            //Act
            var po = new PrivateObject(_target);
            var actual = (XElement)po.Invoke("GenerateDossierNoteBatch", new object[] { new List<DossierNoteDocument> { _dossierNoteDocument }, CrabActionType.Update }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedElement.ToString(SaveOptions.DisableFormatting), actual.ToString(SaveOptions.DisableFormatting));
        }

        /// <summary>
        /// Scenario: Test GenerateXmlForDeleteDossierNote with null data
        /// Expectation: Actual post data sould be blank
        /// </summary>
        [TestMethod]
        public void GenerateXmlForDeleteDossierNoteNullTest()
        {
            //Act
            var actual = _target.GenerateXmlForDeleteDossierNote(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GenerateXmlForDeleteDossierNote with valid data
        /// Expectation: Actual post data should be same as expected
        /// </summary>
        [TestMethod]
        public void GenerateXmlForDeleteDossierNoteValidDataTest()
        {
            //Arrange 
            const string expected = "documentId=123&documentId=456";
            var documentIds = new List<string> { "123", "456" };

            //Act
            var actual = _target.GenerateXmlForDeleteDossierNote(documentIds);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Gets the dossier note XML.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="accessCode">The access code.</param>
        /// <param name="specialDocumentType">Type of the special document.</param>
        /// <param name="link">The link.</param>
        /// <param name="title">The title.</param>
        /// <param name="text">The text.</param>
        /// <param name="publicationDate">The publication date.</param>
        /// <param name="author">The author.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="email">The email.</param>
        /// <param name="url">The URL.</param>
        /// <param name="documentid">The documentid.</param>
        /// <returns>
        /// Returns xml element
        /// </returns>
        private static XElement GetDossierNoteXml(string action, long userId, long dossierId, string accessCode, string specialDocumentType, string link, string title, string text, DateTime? publicationDate, string author, int companyId, string companyName, string email, string url, string documentid)
        {
            var recordNode = new XElement("Record");
            recordNode.Add(new XElement("Action", action));
            recordNode.Add(new XElement("UserID", userId));
            recordNode.Add(new XElement("DossierID", dossierId));
            recordNode.Add(new XElement("SpecialDocumentType", specialDocumentType));
            recordNode.Add(new XElement("AccessCode", accessCode));
            recordNode.Add(new XElement("Title", new XCData(title)));
            if (!string.IsNullOrWhiteSpace(text))
            {
                recordNode.Add(new XElement("Text", new XCData(text)));
            }
            if (!string.IsNullOrWhiteSpace(link))
            {
                recordNode.Add(new XElement("URL_2", new XCData(link)));
            }
            if (publicationDate.HasValue)
            {
                var formattedPublicationDate = publicationDate.Value.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                recordNode.Add(new XElement("PublicationDate", formattedPublicationDate));
            }
            if (!string.IsNullOrWhiteSpace(author))
            {
                recordNode.Add(new XElement("Author", new XCData(author)));
            }
            recordNode.Add(new XElement("CompanyID", companyId));
            recordNode.Add(new XElement("CompanyName", new XCData(companyName)));
            recordNode.Add(new XElement("UserEmail", new XCData(email)));
            if (!string.IsNullOrWhiteSpace(documentid))
            {
                recordNode.Add(new XElement("DocumentID", new XCData(documentid)));
            }
            recordNode.Add(new XElement("URL", new XCData(url)));
            return recordNode;
        }

        /// <summary>
        /// Gets the dossier note access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns accesscode
        /// </returns>
        private static string GetDossierNoteAccessCode(string dossierId, string userId)
        {
            var accessCodeTemplate = "DOSSIER_NOTE_@DOSSIERID@_@USERID@";
            accessCodeTemplate = Regex.Replace(accessCodeTemplate, "@DOSSIERID@", dossierId, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            accessCodeTemplate = Regex.Replace(accessCodeTemplate, "@USERID@", userId, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            return accessCodeTemplate;
        }

        #endregion
    }
}
