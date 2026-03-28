using LI.BusinessLayer.Document;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Highlighting.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace LI.BusinessLayer.Test.Highlighting
{
    /// <summary>
    /// Highlighting Term Provider Test class
    /// </summary>
    [TestClass]
    public class HighlightingTermProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHighlightingTermProvider _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock highlighting data provider mock
        /// </summary>
        private Mock<IHighlightingDataProvider> _mockHighlightingDataProviderMock;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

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
            _mockHighlightingDataProviderMock = new Mock<IHighlightingDataProvider>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            _target = new HighlightingTermProvider(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockHighlightingDataProviderMock.Object, _mockFileWrapper.Object)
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

        #region Method

        /// <summary>
        /// Scenario : Test GetHighlightTerms method
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetHighlightTermsNullTest()
        {
            //Act
            var actual = _target.GetHighlightTerms(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario : Test GetHighlightTerms method
        /// Expectation: Result should be term that gets highlighted.
        /// </summary>
        [TestMethod]
        public void GetHighlightTermsTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO {Email = "user1@li.com", Department = "IT", FunctionArea = ".NET", FullName = "User1"}); 
            _mockHighlightingDataProviderMock.Setup(x => x.Execute()).Returns(DocumentSnippets);

            //Act
            var actual = _target.GetHighlightTerms(ScopedSearcherRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Terms", actual.ElementAt(0));
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario : Test GetHighlightTerms method
        /// Expectation: Result should be multiple term that gets highlighted.
        /// </summary>
        [TestMethod]
        public void GetMultipleHighlightTermsTest()
        {
            //Arrange
            _mockFileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(StopWordText);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { Email = "user1@li.com", Department = "IT", FunctionArea = ".NET", FullName = "User1" });
            _mockHighlightingDataProviderMock.Setup(x => x.Execute()).Returns(DocumentSnippetForMultipleWord);

            //Act
            var actual = _target.GetHighlightTerms(ScopedSearcherRequestWithMultipleWord);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("amr", actual.ElementAt(0));
            Assert.AreEqual("druk", actual.ElementAt(1));
            Assert.AreEqual("mr", actual.ElementAt(2));
            Assert.AreEqual("mr. W.L. Valk, zevende druk", actual.ElementAt(3));
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario : Test GetFreeTextHighlightTerms method
        /// Expectation: Result should be multiple term that gets highlighted.
        /// </summary>
        [TestMethod]
        public void GetFreeTextHighlightTermsTest()
        {
            //Arrange
            _mockHighlightingDataProviderMock.Setup(x => x.Execute()).Returns(DocumentSnippetForMultipleWord);

            //Act
            var actual = _target.GetFreeTextHighlightTerms(TextHighlightingTermsDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            Assert.IsNotNull(actual.Keys);
        }

        /// <summary>
        /// Scenario : Test GetFreeTextHighlightedTerms method
        /// Expectation: Result should be highlighted terms with its css.
        /// </summary>
        [TestMethod]
        public void GetFreeTextHighlightedTermsTest()
        {
            //Act
            var actual = _target.GetFreeTextHighlightedTerms(TermList);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Terms);
            Assert.AreEqual(2, actual.Terms.Count);
        }

        /// <summary>
        /// Scenario : Test GetRefineTerms method
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetRefineTermsNullTest()
        {
            //Act
            var actual = _target.GetRefineTerms(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Terms.Count);
        }

        /// <summary>
        /// Scenario : Test GetRefineTerms method
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetRefineTermsTest()
        {
            //Act
            var actual = _target.GetRefineTerms(TermResult);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Terms.Count);
            Assert.AreEqual(".mr", actual.Terms.ElementAt(0).Text);
            Assert.AreEqual(". A.J", actual.Terms.ElementAt(0).SurroundingWords.ElementAt(0).PostText);
            Assert.AreEqual(" prof", actual.Terms.ElementAt(0).SurroundingWords.ElementAt(0).PreText);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <value>
        /// The document snippets.
        /// </value>
        private static ICollection<DocumentSnippet> DocumentSnippets => new List<DocumentSnippet>
        {
            new DocumentSnippet
            {
                DocumentId = "112342",
                Snippets = { "Test <em>Terms</em> list" }
            }
        };

        /// <summary>
        /// Gets the document snippet.
        /// </summary>
        /// <value>
        /// The document snippet.
        /// </value>
        private static ICollection<DocumentSnippet> DocumentSnippetForMultipleWord => new List<DocumentSnippet>
        {
            new DocumentSnippet
            {
                DocumentId = "112342",
                Snippets = { "M.J.A. van Mourik en prof. a<em>mr</em>. A.J.M. Nuytinck, vijfde <em>druk</em> 2. Goederenrecht Prof. <em>mr</em>. H.J. Snijders en <em>mr</em>. E.B. Rank-Berenschot, vijfde <em>druk</em>_ . Rechtshandeling en Overeenkomst Prof. <em>mr</em>. Jac. Hijma, prof. <em>mr</em>. C.C. van Dam, <em>mr</em>. W.A.M. van Schendel en <em>mr</em>. <em>W.L</em>. <em>Valk</em>, <em>zevende druk</em> 4. Verbintenissenrecht algemeen <em>Mr</em>. G.T. de Jong, prof. <em>mr</em>. H.B. Krans en prof. <em>mr</em>. M.H. Wissink, vierde <em>druk</em> 5. Verbintenissen uit de wet en Schadevergoeding Prof. <em>mr</em>. J. Spier, prof. <em>mr</em>. T. Hartlief, prof. <em>mr</em>. A.L.M. Keirse, prof. <em>mr</em>. G.E. van Maanen en prof. <em>mr</em>. R.D. Vriesendorp, zesde <em>druk</em> 6. Bijzondere overeenkomsten Prof. <em>mr</em>. B. Wessels en <em>mr</em>. A.J. Verheij (red.), derde <em>druk</em> 7. Rechtspersoon, vennootschap en onderneming Prof. <em>mr</em>. J.B. Huizink, derde <em>druk</em> . Verbintenissenrecht algemeen - <em>druk</em>: 4 - 2014 - Cover . G.T. de Jong e.a. . Boeken. Verbintenissenrecht algemeen - <em>druk</em>: 4 - 2014" }
            }
        };

        /// <summary>
        /// Gets the scoped searcher request.
        /// </summary>
        /// <value>
        /// The scoped searcher request.
        /// </value>
        private static ScopedSearcherRequest ScopedSearcherRequest => new ScopedSearcherRequest
        {
            DocumentId = "112342",
            SearchText = "Terms",
            UserId = 115609
        };

        /// <summary>
        /// Gets the scoped searcher request with multiple word.
        /// </summary>
        /// <value>
        /// The scoped searcher request with multiple word.
        /// </value>
        private static ScopedSearcherRequest ScopedSearcherRequestWithMultipleWord => new ScopedSearcherRequest
        {
            DocumentId = "112342",
            SearchText = "mr. W.L. Valk, zevende druk",
            UserId = 115609
        };

        /// <summary>
        /// Gets the term list.
        /// </summary>
        /// <value>
        /// The term list.
        /// </value>
        private static Dictionary<string, ICollection<Word>> TermList => new Dictionary<string, ICollection<Word>>
        {
            {".mr", new List<Word> {new Word{PostText = ". A.J", PreText = " prof" } }},
            {"druk", new List<Word> {new Word{PostText = " 2.", PreText = " vijfde" } }}
        };

        /// <summary>
        /// Gets the term result.
        /// </summary>
        /// <value>
        /// The term result.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "mr")]
        private static TermResult TermResult => new TermResult
        {
            Terms = { new Term
            {
                Text = ".mr",
                IsMultipleWords = false,
                Position = 0,
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow,
                SurroundingWords = {new Word{PostText = ". A.J" , PreText = " prof" }}
            }}
        };

        /// <summary>
        /// Gets the text highlighting terms detail.
        /// </summary>
        /// <value>
        /// The text highlighting terms detail.
        /// </value>
        private static TextHighlightingTermsDetail TextHighlightingTermsDetail => new TextHighlightingTermsDetail
        {
            DocumentId = "11234",
            SearchText = "computer",
            UserId = 11590,
            CompanyId = 1
        };

        /// <summary>
        /// Gets the stop word text.
        /// </summary>
        /// <value>
        /// The stop word text.
        /// </value>
        private static string StopWordText
        {
            get
            {
                const string text = "ben,dat,de,deze,die,dit,doch,dus,en,er,had,heb,ben";
                return text;
            }
        }

        #endregion

            }
}
