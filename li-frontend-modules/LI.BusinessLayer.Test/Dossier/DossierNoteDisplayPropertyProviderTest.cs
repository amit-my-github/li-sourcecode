using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier note display property provider test class
    /// </summary>
    [TestClass]
    public class DossierNoteDisplayPropertyProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The targets
        /// </summary>
        private IDossierNoteDisplayPropertyProvider _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new DossierNoteDisplayPropertyProvider("LI")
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
        /// Scenario: Test GetDossierNoteSubTitle with null text
        /// Expectation: Actual subtitle should contain last update date only
        /// </summary>
        [TestMethod]
        public void GetDossierNoteSubtitleNullTextTest()
        {
            //Act
            var actual = _target.GetDossierNoteSubtitle(null, new DateTime(2015, 10, 23), true);

            //Assert
            Assert.AreEqual("Notitie - 23-10-2015", actual);
        }

        /// <summary>
        /// Scenario: Test GetDossierNoteSubTitle with last update date as min date value and valid dossiernote text
        /// Expectation: Actual subtitle should contain dossiernote text only
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Dossier.IDossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(System.String,System.DateTime,System.Boolean)")]
        [TestMethod]
        public void GetDossierNoteSubtitleMinUpdateDateTest()
        {
            //Act
            var actual = _target.GetDossierNoteSubtitle("This is test", DateTime.MinValue, true);

            //Assert
            Assert.AreEqual("Notitie - This is test", actual);
        }

        /// <summary>
        /// Scenario: Test GetDossierNoteSubTitle with subtitle maximum limit reach
        /// Expectation: Actual subtitle text should be truncated
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Dossier.IDossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(System.String,System.DateTime,System.Boolean)")]
        [TestMethod]
        public void GetDossierNoteSubtitleMaxLengthTest()
        {
            //Act
            var actual = _target.GetDossierNoteSubtitle("This is text of dossier note. This test checks subtitle max length. This is text of dossier note. This test checks subtitle max length. This is text of dossier note. This test checks subtitle max length.  This test checks subtitle max length this test checks subtitle max length This test checks subtitle max length This test checks subtitle max length.", new DateTime(2015, 10, 23), true);

            //Assert
            Assert.AreEqual("Notitie - 23-10-2015 - This is text of dossier note. This test checks subtitle max length. This is text of dossier note. This test checks subtitle max length. This is text of dossier note. This test checks subtitle max length. This test checks subtitle max len" + " " + TextSymbol.MoreDots, actual);
        }

        /// <summary>
        /// Scenario: Test GetDossierNoteSubTitle with html elements in text
        /// Expectation: Actual subtitle text should not contain html elements
        /// </summary>
        [TestMethod]
        public void GetDossierNoteSubtitleRemoveHtmlTest()
        {
            //Act
            var actual = _target.GetDossierNoteSubtitle("<Html>This is to test html tags.</Html>", new DateTime(2015, 10, 23), true);

            //Assert
            Assert.AreEqual("Notitie - 23-10-2015 - This is to test html tags.", actual);
        }

        /// <summary>
        /// Scenario: Test GetDossierNoteSubTitle with html elements in text with special character.
        /// Expectation: Actual subtitle text should not contain html elements with special character.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Offici"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Test'sfirst"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "lenbsp"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "kantoor")]
        [TestMethod]
        public void GetDossierNoteSubtitleDecodeHtmlTest()
        {
            //Act
            var actual = _target.GetDossierNoteSubtitle("<Html>Test'sfirst<br><br>GWN &amp; Offici&#235;le&nbsp; kantoor</Html>", new DateTime(2015, 10, 23), true);

            //Assert
            Assert.AreEqual("Notitie - 23-10-2015 - Test'sfirst GWN & Officiële kantoor", actual);
        }

        /// <summary>
        /// Scenario: Test Get Dossier Note Summary method with null text
        /// Expectation: Actual summary should contain last update date only
        /// </summary>
        [TestMethod]
        public void GetDossierNoteSummaryNullTextTest()
        {
            //Act
            var actual = _target.GetDossierNoteSummary(null, new DateTime(2015, 10, 23), true);

            //Assert
            Assert.AreEqual("23-10-2015 - ", actual);
        }

        /// <summary>
        /// Scenario: Test Get Dossier Note Summary method with last update date as min date value and valid dossier note text
        /// Expectation: Actual summary should contain dossier note text only
        /// </summary>
        [TestMethod]
        public void GetDossierNoteSummaryMinUpdateDateTest()
        {
            //Act
            var actual = _target.GetDossierNoteSummary("This is test", DateTime.MinValue, true);

            //Assert
            Assert.AreEqual("This is test", actual);
        }

        /// <summary>
        /// Scenario: Test Get Dossier Note Summary method with summary maximum limit reach
        /// Expectation: Actual summary text should be truncated
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Dossier.IDossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(System.String,System.DateTime,System.Boolean)")]
        [TestMethod]
        public void GetDossierNoteSummaryMaxLengthTest()
        {
            //Act
            var actual = _target.GetDossierNoteSummary("This is text of dossier note. This test checks summary's max length. This is text of dossier note. This test checks summary's max length. This is text of dossier note. This test checks summary's max length. This test checks summary's max length this test checks summary's max length. This test checks summary's max length. This test checks summary's max length.", new DateTime(2015, 10, 23), true);

            //Assert
            Assert.AreEqual("23-10-2015 - This is text of dossier note. This test checks summary's max length. This is text of dossier note. This test checks summary's max length. This is text of dossier note. This test checks summary's max length. This test checks summary's max" + " " + TextSymbol.MoreDots, actual);
        }

        /// <summary>
        /// Scenario: Test Get Dossier Note Summary method.
        /// Expectation: Actual summary text should be returned.
        /// </summary>
        [TestMethod]
        public void GetDossierNoteSummaryTest()
        {
            //Act
            var actual = _target.GetDossierNoteSummary("<Html>This is to test html tags.</Html>", new DateTime(2015, 10, 23), false);

            //Assert
            Assert.AreEqual("23-10-2015 - <Html>This is to test html tags.</Html>", actual);
        }

        #endregion
    }
}
