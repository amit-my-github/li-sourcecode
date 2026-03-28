using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.HelpCenter.Email
{
    /// <summary>
    /// Help center email provider test class
    /// </summary>
    [TestClass]
    public class HelpCenterEmailProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHelpCenterEmailProvider _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock help center HTML generator
        /// </summary>
        private Mock<IHelpCenterHtmlGenerator> _mockHelpCenterHtmlGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock i file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockIFileWrapper;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockHelpCenterHtmlGenerator = new Mock<IHelpCenterHtmlGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockIFileWrapper = new Mock<IFileWrapper>();
            _target = new HelpCenterEmailProvider(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockHelpCenterHtmlGenerator.Object, _mockMailManager.Object, _mockIFileWrapper.Object)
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
        /// Scenario: Test method for send mail of selected help center topics/subtopics/steps with attached pdf(s).
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void SendEmailTest()
        {
            //Arrange 
            _mockHelpCenterHtmlGenerator.Setup(x => x.Generate(It.IsAny<DataSet>())).Returns(TopicsHtmlProvider);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("test@test.com");
            _mockIFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfHelpCenterHtml);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            var actual = _target.SendEmail(GetTopicsDetailsForMailData(), 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual);
            _mockMailManager.Verify();
        }

        /// <summary>
        /// Scenario: Test "SendEmail" method for pass empty data set.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SendEmailWithEmptyDataSetTest()
        {
            //Act
            var actual = _target.SendEmail(null, 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "SendEmail" method for when model with no data.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SendEmailWithoutHtmlContentTest()
        {
            //Arrange 
            _mockHelpCenterHtmlGenerator.Setup(x => x.Generate(It.IsAny<DataSet>())).Returns(new EmailHtmlProvider());

            //Act
            var actual = _target.SendEmail(GetTopicsDetailsForMailData(), 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "SendEmail" method for empty user email.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SendEmailWithEmptyUserEmailTest()
        {
            //Arrange 
            _mockHelpCenterHtmlGenerator.Setup(x => x.Generate(It.IsAny<DataSet>())).Returns(TopicsHtmlProvider);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("");

            //Act
            var actual = _target.SendEmail(GetTopicsDetailsForMailData(), 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the topic structure.
        /// </summary>
        /// <returns>
        /// Returns topic data structure
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetTopicStructure()
        {
            using (var table = new DataTable { Locale = CultureInfo.InvariantCulture })
            {
                table.Columns.Add("IsTopic", typeof(bool));
                table.Columns.Add("TopicId", typeof(long));
                table.Columns.Add("TopicTitle", typeof(string));
                table.Columns.Add("TopicDescription", typeof(string));
                table.Columns.Add("IsSubtopic", typeof(bool));
                table.Columns.Add("SubtopicId", typeof(long));
                table.Columns.Add("SubtopicTitle", typeof(string));
                table.Columns.Add("SubtopicDescription", typeof(string));
                table.Columns.Add("IsStep", typeof(bool));
                table.Columns.Add("StepId", typeof(long));
                table.Columns.Add("StepDescription", typeof(string));
                table.Columns.Add("StepImage", typeof(byte[]));
                table.Columns.Add("StepImageContentType", typeof(string));
                return table.Clone();
            }
        }

        /// <summary>
        /// Gets the topics details for mail data.
        /// </summary>
        /// <returns>
        /// Returns topics details for mail data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetTopicsDetailsForMailData()
        {
            var userCountData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = GetTopicStructure();
            var dataRow = dataTable.NewRow();
            dataRow["IsTopic"] = true;
            dataRow["TopicId"] = 77;
            dataRow["TopicTitle"] = "Main Topic";
            dataRow["TopicDescription"] = "Main Topic's Description.";
            dataRow["IsSubtopic"] = true;
            dataRow["SubtopicId"] = 141;
            dataRow["SubtopicTitle"] = "Subtopic Part 1";
            dataRow["SubtopicDescription"] = "Description of Subtopic Part 1&nbsp;<br />";
            dataRow["IsStep"] = true;
            dataRow["StepId"] = 51;
            dataRow["StepDescription"] = "subtopic 1<br />Steps 1";
            dataRow["StepImage"] = null;
            dataRow["StepImageContentType"] = null;
            dataTable.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable);
            return userCountData;
        }

        /// <summary>
        /// Gets the topics HTML provider.
        /// </summary>
        /// <value>
        /// The topics HTML provider.
        /// </value>
        private static EmailHtmlProvider TopicsHtmlProvider
        {
            get
            {
                var response = new EmailHtmlProvider();
                response.GeneratedHtmlList.Add(new EmailHtmlDetails
                {
                    HtmlTitle = "Main Topic",
                    GeneratedHtml = "<div><div style=\"font-size:27pt;font-family:Arial, Helvetica, sans-serif;color:#000000;width:100%;display:block;float:left;padding-top:30pt;padding-bottom:5pt;letter-spacing:1pt;font-weight:bold;padding-left:15pt\"><img src=\"data:image/svg+xml;base64,PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K\" alt=\"\" width=\"25\" height=\"20\" /><span>Main Topic</span><div style=\"font-size:13pt;font-family:Arial, Helvetica, sans-serif;color:#000000;width:100%;display:block;float:left;padding-top:3pt;padding-bottom:15pt;letter-spacing:1pt;font-weight:normal;padding-left:25pt\"><p style=\"padding-left:40pt;margin:5pt\">Main Topic's Description.</p></div><div><div style=\"font-size:20pt;font-family:Arial, Helvetica, sans-serif;color:#000000;width:100%;display:block;float:left;padding-bottom:5pt;letter-spacing:1pt;font-weight:bold;padding-left:60pt\"><img src=\"data:image/svg+xml;base64,PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K\" alt=\"\" width=\"25\" height=\"20\" /><span>Subtopic Part 1</span><div style=\"font-size:13pt;font-family:Arial, Helvetica, sans-serif;color:#000000;width:100%;display:block;float:left;padding-top:3pt;padding-bottom:15pt;letter-spacing:1pt;font-weight:normal;padding-left:25pt\"><p style=\"padding-left:40pt;margin:5pt\">Description of Subtopic Part 1&nbsp;<br /></p></div><div style=\"font-size:15pt;font-family:Arial, Helvetica, sans-serif;color:#000000;width:100%;display:block;float:left;padding-bottom:5pt;letter-spacing:1pt;font-weight:600;padding-left:70pt\">Subtopic Part 1<ol style=\"font-size:13pt\"><li style=\"font-weight:normal;padding-bottom:3pt\">subtopic 1<br />Steps 1<hr style=\"border-bottom:1px solid #0000\" /></li></ol></div></div></div></div></div>"
                });
                return response;
            }
        }

        /// <summary>
        /// Gets the PDF help center HTML.
        /// </summary>
        /// <value>
        /// The PDF help center HTML.
        /// </value>
        private static string PdfHelpCenterHtml
        {
            get
            {
                const string htmlString = "<!DOCTYPE html><html lang=\"en\" xmlns=\"http://www.w3.org/1999/xhtml\"><head><meta charset=\"utf-8\" /><title>Help</title><style>html body {font-family: Arial, sans-serif;color: #333333;font-size: 12pt;font-weight: normal;overflow-wrap: break-word;word-wrap: break-word;}html {width: 94%;}p, li {letter-spacing: 0.50pt;}img {max-width: 100%;}hr {color: #e0e0e0;clear: both;}table {width: 100% !important;table-layout: fixed !important;}table td {white-space: normal !important;} @page {margin-top: 50pt;margin-right: 50pt !important;margin-left: 30pt;margin-bottom: 50pt !important;@top-right {content: \"{HELPCENTER_COMPANY}\";font-size: 10pt;font-family: Arial, Helvetica, sans-serif !important;color: #000000;padding-bottom: 10pt;display: block;}@top-left {content: \"{HELPCENTER_DATE}\";font-size:10pt;font-family: Arial, Helvetica, sans-serif !important;color: #000000; padding-bottom: 10pt;display: block;}     @bottom-right {font-size: 14px;color: #000000;font-weight: bold;font-family: Arial, sans-serif;padding-top: 10pt;content: \"{HELPCENTER_PDF_PAGE} \" counter(page) \" {OF}  \" counter(pages);}}</style></head><body><div id=\"main-area\">{HELPCENTER_BODY}</div></body></html>";
                return htmlString;
            }
        }

        #endregion
    }
}
