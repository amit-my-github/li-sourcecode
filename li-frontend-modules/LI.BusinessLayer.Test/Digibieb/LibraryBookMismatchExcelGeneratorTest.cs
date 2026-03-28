using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Digibieb;
using LI.Resources.Localization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Library Book Mismatch Excel Generator Test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryBookMismatchExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookDataMismatchExcelGenerator _target;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new LibraryBookDataMismatchExcelGenerator(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Method is verifying the excel worksheet creation.
        /// Expectation: Expected result should not be null and  .
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Act
            _target.Header.Add("Book", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderBook, CultureCode.DutchNetherlands));
            _target.Header.Add("AccessCode", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderAccessCode, CultureCode.DutchNetherlands));
            _target.Header.Add("Company", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderCompany, CultureCode.DutchNetherlands));
            _target.Header.Add("Message", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderMessage, CultureCode.DutchNetherlands));
            _target.LibraryBookMismatchData.AddRange(new List<LibraryBookDataMismatch>
            {
                new LibraryBookDataMismatch {BookTitle = "Title-1", AccessCode = "DEGIBIEB_1", Company = string.Empty, Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromSolrStatus, CultureCode.DutchNetherlands)},
                new LibraryBookDataMismatch {BookTitle = "Title-2", AccessCode = "DEGIBIEB_2", Company = "client-1", Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromDatabaseStatus, CultureCode.DutchNetherlands)},
                new LibraryBookDataMismatch {BookTitle = "Title-3", AccessCode = "DEGIBIEB_3", Company = "client-2", Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookInvalidLicenseStatus, CultureCode.DutchNetherlands)},
            });
            var actual = _target.Generate();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotSame(0, actual.Length, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Method is verifying the reset method call which remove all items.
        /// Expectation: Expected .
        /// </summary>
        [TestMethod]
        public void ResetTest()
        {
            //Act
            _target.Header.Add("Book", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderBook, CultureCode.DutchNetherlands));
            _target.Header.Add("AccessCode", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderAccessCode, CultureCode.DutchNetherlands));
            _target.Header.Add("Company", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderCompany, CultureCode.DutchNetherlands));
            _target.Header.Add("Message", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderMessage, CultureCode.DutchNetherlands));
            _target.LibraryBookMismatchData.AddRange(new List<LibraryBookDataMismatch>
            {
                new LibraryBookDataMismatch {BookTitle = "Title-1", AccessCode = "DEGIBIEB_1", Company = string.Empty, Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromSolrStatus, CultureCode.DutchNetherlands)},
                new LibraryBookDataMismatch {BookTitle = "Title-2", AccessCode = "DEGIBIEB_2", Company = "client-1", Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMissingFromDatabaseStatus, CultureCode.DutchNetherlands)},
                new LibraryBookDataMismatch {BookTitle = "Title-3", AccessCode = "DEGIBIEB_3", Company = "client-2", Status = TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookInvalidLicenseStatus, CultureCode.DutchNetherlands)},
            });

            //Act
            _target.Reset();

            //Assert
            Assert.AreEqual(0, _target.Header.Count);
            Assert.AreEqual(0, _target.LibraryBookMismatchData.Count);
        }



        #endregion

    }
}
