using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using PublisherContract = LI.Model.BusinessModel.Publisher.PublisherContract;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Publisher contract controller test class
    /// </summary>
    [TestClass]
    public class PublisherContractControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private PublisherContractController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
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
            _target = new PublisherContractController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                PublisherContractManagementService = MockPublisherContractManagementServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test Index action for publisher contract details to specific company 
        /// Expectation: Retrieving all publisher contract details.
        /// </summary>
        [TestMethod]
        public void IndexPublisherContractTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            MockCompanyManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(companyId)).Return(SubSiteInformation);
            MockPublisherContractManagementServiceProxy.Expect(x => x.GetContract(companyId, subSiteId)).Return(PublishersContractData);

            //Act
            var actual = _target.Index(companyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as PublisherContractViewModel;
            Assert.IsNotNull(model);
            var publishers = model.PublishersContracts.ToList();
            Assert.AreEqual(3, publishers[0].Id, "Publisher Id is not same");
            Assert.AreEqual("Ars Aequi", publishers[0].Name, "Publisher name is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publishers[0].ContractStartDate, "Publisher contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publishers[0].ContractEndDate, "Publisher contract end date is not same");
            Assert.AreEqual(null, publishers[0].ContractType, "Publisher contract type is not same");
            Assert.AreEqual("Tested-Remark-1", publishers[0].Remarks, "Publisher remarks is not same");
            var publications = publishers[0].TitleContracts.ToList();
            Assert.AreEqual(135, publications[0].Id, "Access code is not same");
            Assert.AreEqual("AAK - Ars Aequi KwartaalSignaal", publications[0].Title, "Publications title is not same");
            Assert.AreEqual("ARS_AAK", publications[0].Code, "Access code id is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publications[0].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publications[0].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(136, publications[1].Id, "Access code is not same");
            Assert.AreEqual("AA - Ars Aequi Maandblad", publications[1].Title, "Publications title is not same");
            Assert.AreEqual("ARS_AA", publications[1].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publications[1].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publications[1].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(143, publications[2].Id, "Access code id is not same");
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht", publications[2].Title, "Publications title is not same");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", publications[2].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publications[2].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publications[2].ContractEndDate, "Publications contract end date is not same");

        }

        /// <summary>
        /// Scenario: Test Index action for nullable data.
        /// Expectation: Expected result should be showing error message.
        /// </summary>
        [TestMethod]
        public void IndexPublisherContractNullTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            MockCompanyManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(companyId)).Return(SubSiteInformation);
            MockPublisherContractManagementServiceProxy.Expect(x => x.GetContract(companyId, subSiteId)).Return(null);

            //Act
            var actual = _target.Index(companyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as PublisherContractViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.AdminPublisherContractNoAccessCodeAssignedMessage, model.FrontEndActionMessageViewModel.Message);

        }

        /// <summary>
        /// Scenario: Test for export data
        /// Expectation: Expected result generate an excel file 
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            const int companyId = 644;
            var bytes = new byte[] { 1, 2, 3 };
            MockPublisherContractManagementServiceProxy.Expect(x => x.Export(ReportRequest)).Return(bytes).IgnoreArguments();
            var requestData = new PublisherContractViewModel { SubSiteId = 1 };

            //Act
            var actual = _target.Export(companyId, requestData) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);

        }

        /// <summary>
        /// Scenario: Test for publisher contract details to specific company 
        /// Expectation: Retrieving all publisher contract details.
        /// </summary>
        [TestMethod]
        public void IndexGetPublisherContractTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            MockCompanyManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(companyId)).Return(SubSiteInformation);
            MockPublisherContractManagementServiceProxy.Expect(x => x.GetContract(companyId, subSiteId)).Return(PublishersContractData);

            //Act
            var actual = _target.GetPublisherContract(companyId, subSiteId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as PublisherContractViewModel;
            Assert.IsNotNull(model);
            var publishers = model.PublishersContracts.ToList();
            Assert.AreEqual(3, publishers[0].Id, "Publisher Id is not same");
            Assert.AreEqual("Ars Aequi", publishers[0].Name, "Publisher name is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publishers[0].ContractStartDate, "Publisher contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publishers[0].ContractEndDate, "Publisher contract end date is not same");
            Assert.AreEqual(null, publishers[0].ContractType, "Publisher contract type is not same");
            Assert.AreEqual("Tested-Remark-1", publishers[0].Remarks, "Publisher remarks is not same");
            var publications = publishers[0].TitleContracts.ToList();
            Assert.AreEqual(135, publications[0].Id, "Access code is not same");
            Assert.AreEqual("AAK - Ars Aequi KwartaalSignaal", publications[0].Title, "Publications title is not same");
            Assert.AreEqual("ARS_AAK", publications[0].Code, "Access code id is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publications[0].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publications[0].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(136, publications[1].Id, "Access code is not same");
            Assert.AreEqual("AA - Ars Aequi Maandblad", publications[1].Title, "Publications title is not same");
            Assert.AreEqual("ARS_AA", publications[1].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publications[1].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publications[1].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(143, publications[2].Id, "Access code id is not same");
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht", publications[2].Title, "Publications title is not same");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", publications[2].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2016, 01, 01), publications[2].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 12, 31), publications[2].ContractEndDate, "Publications contract end date is not same");

        }

        /// <summary>
        /// Scenario: Test for nullable data when no publisher exist in DB.
        /// Expectation: Expected result should be showing error message.
        /// </summary>
        [TestMethod]
        public void IndexGetPublisherContractNullTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return("Test-Company");
            MockCompanyManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(companyId)).Return(SubSiteInformation);
            MockPublisherContractManagementServiceProxy.Expect(x => x.GetContract(companyId, subSiteId)).Return(null);

            //Act
            var actual = _target.GetPublisherContract(companyId, subSiteId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as PublisherContractViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.AdminPublisherContractNoAccessCodeAssignedMessage, model.FrontEndActionMessageViewModel.Message);

        }

        /// <summary>
        /// Scenario: Test for publisher contract Invalid date.
        /// Expectation: Invalid date message should be shown.
        /// </summary>
        [TestMethod]
        public void SavePublisherContractInvalidDateTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            var saveRequest = new SavePublisherContractRequestViewModel
            {
                PublishersId = new List<int> { 3 },
                PublicationChanged = null,
                PublisherChanged = null,
                PublisherContract = new List<SavePublisherContractViewModel>
                {
                    new SavePublisherContractViewModel {ContractType =ContractType.AllIn, StartDate = "01-02-2016", EndDate = "01-01-2016", PublicationTitleContracts = null}
                }
            };

            //Act
            var actual = _target.SavePublisherContract(companyId, subSiteId, saveRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as SavePublisherContractResponseViewModel;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.AdminPublisherContractInvalidDataMessage + ' ' + TextResources.AdminPublisherContractInvalidDataSubMessage, response.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(ResponseStatus.InvalidContractDate, response.Status);

        }

        /// <summary>
        /// Scenario: Test for publisher contract Invalid date.
        /// Expectation: Invalid date message should be shown.
        /// </summary>
        [TestMethod]
        public void SavePublicationTitleContractInvalidDateTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            var saveRequest = new SavePublisherContractRequestViewModel
            {
                PublishersId = new List<int> { 3 },
                PublicationChanged = null,
                PublisherChanged = null,
                PublisherContract = new List<SavePublisherContractViewModel>
                {
                    new SavePublisherContractViewModel
                    {
                        ContractType = ContractType.AllIn, StartDate = "01-01-2016", EndDate = "31-01-2016", PublicationTitleContracts = new List<SavePublicationTitleContractViewModel>
                        {
                            new SavePublicationTitleContractViewModel {StartDate = "01-02-2016", EndDate = "01-01-2016" }
                        }
                    }
                }
            };

            //Act
            var actual = _target.SavePublisherContract(companyId, subSiteId, saveRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as SavePublisherContractResponseViewModel;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.AdminPublisherContractInvalidDataMessage + ' ' + TextResources.AdminPublisherContractInvalidDataSubMessage, response.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(ResponseStatus.InvalidContractDate, response.Status);

        }

        /// <summary>
        /// Scenario: Test for saving contract data .
        /// Expectation: Expected response should be successful.
        /// </summary>
        [TestMethod]
        public void SavePublisherContractTest()
        {
            //Arrange
            const int companyId = 644;
            const int subSiteId = 1;
            var saveRequest = new SavePublisherContractRequestViewModel
            {
                PublishersId = new List<int> { 3 },
                PublicationChanged = null,
                PublisherChanged = null,
                PublisherContract = new List<SavePublisherContractViewModel>
                {
                    new SavePublisherContractViewModel
                    {
                        ContractType = ContractType.AllIn, StartDate = "01-01-2016", EndDate = "31-01-2016", PublicationTitleContracts = new List<SavePublicationTitleContractViewModel>
                        {
                            new SavePublicationTitleContractViewModel {StartDate = "01-01-2016", EndDate = "31-01-2016" }
                        }
                    }
                }
            };
            MockPublisherContractManagementServiceProxy.Expect(x => x.Save(new SavePublisherContractRequest())).IgnoreArguments().Return(ResponseStatus.Success);
            MockPublisherContractManagementServiceProxy.Expect(x => x.GetContract(companyId, subSiteId)).Return(PublishersContractData);

            //Act
            var actual = _target.SavePublisherContract(companyId, subSiteId, saveRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as SavePublisherContractResponseViewModel;
            Assert.IsNotNull(response);
            Assert.IsNotNull(response.FrontEndActionMessageViewModel);
            Assert.AreEqual(TextResources.AdminPublisherContractSaveSuccessMessage + ' ' + TextResources.AdminPublisherContractSaveSuccessSubMessage, response.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(ResponseStatus.Success, response.Status);

        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public static ICollection<SubSiteInformation> SubSiteInformation
        {

            get
            {
                var subSiteInformationsList = new List<SubSiteInformation>();
                var subSiteInformationLegal = new SubSiteInformation
                {
                    Code = "LI",
                    IsDefault = true,
                    DefaultTheme = "Red",
                    Id = 1,
                    Name = "Legal Intelligence",
                };
                var subSiteInformationTax = new SubSiteInformation
                {
                    Code = "TI",
                    IsDefault = false,
                    DefaultTheme = "TaxIntelligence",
                    Id = 2,
                    Name = "Tax Intelligence",
                };
                subSiteInformationsList.Add(subSiteInformationTax);
                subSiteInformationsList.Add(subSiteInformationLegal);

                return subSiteInformationsList;
            }
        }

        /// <summary>
        /// Gets the publishers contract data.
        /// </summary>
        /// <value>
        /// The publishers contract data.
        /// </value>
        private static ICollection<PublisherContract> PublishersContractData
        {
            get
            {
                return new List<PublisherContract>
                {
                    new PublisherContract
                    {
                        Name ="Ars Aequi",Id = 3,ContractStartDate = new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Remarks = "Tested-Remark-1" ,ContractType =null,
                        TitleContracts = new List<PublicationTitleContract>
                        {
                           new PublicationTitleContract {  PublisherId = 3,Id = 135,Code = "ARS_AAK",ContractStartDate =new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Title ="AAK - Ars Aequi KwartaalSignaal"},
                           new PublicationTitleContract {  PublisherId = 3,Id = 136,Code = "ARS_AA",ContractStartDate =new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Title = "AA - Ars Aequi Maandblad"},
                           new PublicationTitleContract {  PublisherId = 3,Id = 143,Code = "ARS_JPB_MediaEnInfo",ContractStartDate =new DateTime(2016,01,01),ContractEndDate = new DateTime(2016,12,31),Title = "Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht"}
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        private static PublisherContractReportRequest ReportRequest
        {
            get
            {
                return new PublisherContractReportRequest
                {

                    CompanyId = 1,
                    SubSiteId = 1
                };
            }
        }

        #endregion
    }
}
