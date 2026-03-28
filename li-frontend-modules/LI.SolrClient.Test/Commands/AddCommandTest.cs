using LI.SolrClient.Commands;
using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Results;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.SolrClient.Test.Commands
{
    /// <summary>
    /// Add command test class
    /// </summary>
    [TestClass]
    public class AddCommandTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The solr connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrConnection;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockSolrConnection = new Mock<ISolrConnection>();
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

        #region Test methods

        /// <summary>
        /// Scenario: Test for AddCommand Constructor with null documents
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Commands.AddCommand")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "target")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddCommandConstructorNullDocumentsTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/DEV_RDL", 5000);
            var options = new UpdateOptions { CommitWithin = 10, Overwrite = true };
            var solrFieldSerializer = new DefaultFieldSerializer();
            const bool isUpdateMode = false;

            //Act            
            _ = new AddCommand(configuration, null, options, solrFieldSerializer, isUpdateMode);
        }

        /// <summary>
        /// Scenario: Test for Execute method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                            {
                                new DocumentField("ID", "1"),
                                new DocumentField("DocumentID","765117189"){FieldUpdateMode = UpdateMode.Set}
                            }
                    }
                };
            var options = new UpdateOptions { CommitWithin = 10};
            var solrFieldSerializer = new DefaultFieldSerializer();
            const bool isUpdateMode = true;
            const HttpStatusCode expectedResult = HttpStatusCode.OK;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var target = new AddCommand(configuration, documents, options, solrFieldSerializer, isUpdateMode);
            var actual = target.Execute(_mockSolrConnection.Object);

            //Assert
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Scenario: Test for Execute method with null
        /// Expectation: Result should be Exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ExecuteNullTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/MailBoxItem", 5000);
            var documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                            {
                                new DocumentField("ID", "1"),
                                new DocumentField("DocumentID","765117189"){FieldUpdateMode = UpdateMode.Set}
                            }
                    }
                };
            var options = new UpdateOptions { CommitWithin = 10 };
            var solrFieldSerializer = new DefaultFieldSerializer();
            const bool isUpdateMode = true;
            
            //Act
            var target = new AddCommand(configuration, documents, options, solrFieldSerializer, isUpdateMode);
            target.Execute(null);
        }

        /// <summary>
        /// Scenario: Test for convert to xml
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ConvertToXmlTest()
        {
            //Arrange
            var configuration = new SolrConfiguration("http://10.0.1.2:8080/solr-4.8.1/DEV_RDL", 5000);
            var documents = Documents();
            var options = new UpdateOptions { CommitWithin = 10, Overwrite = true };
            var solrFieldSerializer = new DefaultFieldSerializer();
            const bool isUpdateMode = false;
            var expectedResult = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add commitWithin=\"10\" overwrite=\"true\"><doc boost=\"1.2\"><field name=\"ID\"><![CDATA[123123123]]></field><field name=\"URL\"><![CDATA[http://www.legalintelligence.com/ProtectedContent/SDU/OP/SC/20011105/SC31570.pdf]]></field><field name=\"Title_Text\"><![CDATA[Wijziging Beleidsregels onderhoud en restauratie monumenten i.v.m. invoering euro]]></field><field name=\"AccessCode\"><![CDATA[_FREE_]]></field><field name=\"DSD\"><![CDATA[Bulk Import DL - SDU OP]]></field><field name=\"DateAdd\"><![CDATA[2007-01-01T00:00:00.000Z]]></field><field name=\"Text_Text_2\"><![CDATA[OCW Wijziging Beleidsregels Onderhoud en restauratie monumenten i.v.m. invoering euro]]></field><field name=\"Jurisdiction_HF\"><![CDATA[0|010_Nederland]]></field><field name=\"Source\"><![CDATA[Overheid.nl]]></field><field name=\"Source\"><![CDATA[Dummy]]></field><field name=\"Annotated\"><![CDATA[true]]></field><field name=\"Jurisdiction_HF\"><![CDATA[1|010_Nederland|010_Rechtspraak]]></field><field name=\"DatePublication\"><![CDATA[2001-11-05T00:00:00.000Z]]></field><field name=\"timestamp\"><![CDATA[2015-05-05T04:00:12.234Z]]></field></doc><doc><field name=\"ID\" boost=\"0.2\"><![CDATA[123123124]]></field><field name=\"URL\"><![CDATA[http://www.legalintelligence.com/ProtectedContent/SDU/OP/SC/20030307/SC38863.pdf]]></field><field name=\"Title_Text\"><![CDATA[Consignatie van gelden 1998, 6 maart 2003]]></field><field name=\"AccessCode\"><![CDATA[_FREE_]]></field><field name=\"DSD\"><![CDATA[Bulk Import DL - SDU OP]]></field><field name=\"DateAdd\"><![CDATA[2007-01-01T00:00:00.000Z]]></field><field name=\"Text_Text_2\"><![CDATA[Directie Financieel-Economische Zaken De Minister van Financiën maakt bekend, overeenkomstig het eerste lid van artikel 7 van de Wet van 27 augustus 1980 (Stb. 473)]]></field><field name=\"Jurisdiction_HF\"><![CDATA[0|010_Nederland]]></field><field name=\"Source\"><![CDATA[Overheid.nl]]></field><field name=\"Source\"><![CDATA[Jurisprudentie Media- en Informatierecht]]></field><field name=\"Annotated\"><![CDATA[true]]></field><field name=\"Jurisdiction_HF\"><![CDATA[1|010_Nederland|010_Rechtspraak]]></field><field name=\"DatePublication\"><![CDATA[2001-11-05T00:00:00.000Z]]></field><field name=\"timestamp\"><![CDATA[2015-05-05T05:04:12.234Z]]></field></doc></add>";

            //Act
            var target = new AddCommand(configuration, documents, options, solrFieldSerializer, isUpdateMode);
            var po = new PrivateObject(target);
            var actual = po.Invoke("ConvertToXml", null, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedResult, actual);
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>
        /// Returns documents
        /// </returns>
        public static IList<SolrDocument> Documents()
        {
            var documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                            {
                                new DocumentField("ID", "123123123"),
                                new DocumentField("URL","http://www.legalintelligence.com/ProtectedContent/SDU/OP/SC/20011105/SC31570.pdf"),
                                new DocumentField("Title_Text","Wijziging Beleidsregels onderhoud en restauratie monumenten i.v.m. invoering euro"),
                                new DocumentField("AccessCode", new[] {"_FREE_"}),
                                new DocumentField("DSD","Bulk Import DL - SDU OP"),
                                new DocumentField("DateAdd", DateTime.SpecifyKind(new DateTime(2007, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField("Text_Text_2","OCW Wijziging Beleidsregels Onderhoud en restauratie monumenten i.v.m. invoering euro"),
                                new DocumentField("Jurisdiction_HF","0|010_Nederland"),
                                new DocumentField("Source",new[] {"Overheid.nl", "Dummy"}),
                                new DocumentField("Annotated",true),
                                new DocumentField("Jurisdiction_HF",new[] {"1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField("DatePublication", DateTime.SpecifyKind(new DateTime(2001, 11, 05, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField("timestamp",new DateTime(2015,5,5,9,30,12,234))
                            },
                            Boost = 1.2
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                            {
                                new DocumentField("ID", "123123124") {Boost = 0.2},
                                new DocumentField("URL","http://www.legalintelligence.com/ProtectedContent/SDU/OP/SC/20030307/SC38863.pdf"),
                                new DocumentField("Title_Text","Consignatie van gelden 1998, 6 maart 2003"),
                                new DocumentField("AccessCode", new[] {"_FREE_"}),
                                new DocumentField("DSD","Bulk Import DL - SDU OP"),
                                new DocumentField("DateAdd", DateTime.SpecifyKind(new DateTime(2007, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField("Text_Text_2","Directie Financieel-Economische Zaken De Minister van Financiën maakt bekend, overeenkomstig het eerste lid van artikel 7 van de Wet van 27 augustus 1980 (Stb. 473)"),
                                new DocumentField("Jurisdiction_HF","0|010_Nederland"),
                                new DocumentField("Source",new[] {"Overheid.nl", "Jurisprudentie Media- en Informatierecht"}),
                                new DocumentField("Annotated",true),
                                new DocumentField("Jurisdiction_HF",new[] {"1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField("DatePublication", DateTime.SpecifyKind(new DateTime(2001, 11, 05, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField("timestamp",new DateTime(2015,5,5,10,34,12,234))
                            }
                    }
                };

            return documents;
        }

        #endregion
    }
}
