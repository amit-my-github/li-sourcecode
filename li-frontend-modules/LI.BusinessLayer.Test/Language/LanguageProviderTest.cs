using LI.BusinessLayer.Language;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Language;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Language
{
    /// <summary>
    /// languages list provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LanguageProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILanguageListProvider _target;

        /// <summary>
        /// The mock language repository
        /// </summary>
        private Mock<ILanguageRepository> _mockLanguageRepository;

        /// <summary>
        /// The mock company language access repository
        /// </summary>
        private Mock<ICompanyLanguageAccessRepository> _mockCompanyLanguageAccessRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockLanguageRepository = new Mock<ILanguageRepository>();
            _mockCompanyLanguageAccessRepository = new Mock<ICompanyLanguageAccessRepository>();
            _mockLanguageRepository.SetupAllProperties();
            _target = new LanguageListProvider(SubSiteCode.LegalIntelligence, _mockLanguageRepository.Object, _mockCompanyLanguageAccessRepository.Object)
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
        /// Scenario: Test method get language list for web-text
        /// Expectation: Result should not null and contains list of languages.
        /// </summary>
        [TestMethod]
        public void GetLanguageWithResponseTest()
        {
            //Arrange
            _mockLanguageRepository.Setup(x => x.GetLanguage()).Returns(LanguagesList);

            //Act
            var actual = _target.GetLanguages();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, actual.ElementAt(0).CultureCode);
            Assert.AreEqual(CultureCode.EnglishUnitedStates, actual.ElementAt(1).CultureCode);
        }

        /// <summary>
        /// Scenario: Test method get language list for web-text
        /// Expectation: Result should be not null and empty response of languages.
        /// </summary>
        [TestMethod]
        public void GetLanguageTest()
        {
            //Arrange
            _mockLanguageRepository.Setup(x => x.GetLanguage());

            //Act
            var actual = _target.GetLanguages();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Gets the language list test.
        /// </summary>
        [TestMethod]
        public void GetLanguageListTest()
        {
            //Arrange
            _mockLanguageRepository.Setup(x => x.GetLanguage()).Returns(LanguagesList);

            //Act
            var actual = _target.GetLanguageList();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, actual.ElementAt(0).CultureCode);
            Assert.AreEqual(CultureCode.EnglishUnitedStates, actual.ElementAt(1).CultureCode);
        }

        /// <summary>
        /// Scenario: Test method GetAllLanguages
        /// Expectation: Result should not null and contains list of languages.
        /// </summary>
        [TestMethod]
        public void GetAllLanguagesTest()
        {
            //Arrange
            _mockLanguageRepository.Setup(x => x.GetLanguage()).Returns(LanguagesList);

            //Act
            var actual = _target.GetAllLanguages();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, actual.ElementAt(0).CultureCode);
            Assert.AreEqual(CultureCode.EnglishUnitedStates, actual.ElementAt(1).CultureCode);
        }

        /// <summary>
        /// Scenario: Test method GetAllLanguages
        /// Expectation: Result should be not null and empty response of languages.
        /// </summary>
        [TestMethod]
        public void GetAllLanguagesWithEmptyResponseTest()
        {
            //Arrange
            _mockLanguageRepository.Setup(x => x.GetLanguage());

            //Act
            var actual = _target.GetAllLanguages();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method GetLanguagesByCompany
        /// Expectation: Result should not null and contains list of languages.
        /// </summary>
        [TestMethod]
        public void GetLanguagesByCompanyTest()
        {
            //Arrange
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyLanguageAccesses(1)).Returns(CompanyLanguageAccesses);

            //Act
            var actual = _target.GetLanguagesByCompany(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, actual.ElementAt(0).CultureCode);
            Assert.AreEqual("Dutch (Netherlands) / nl-NL", actual.ElementAt(0).Name);
            Assert.AreEqual(CultureCode.EnglishUnitedStates, actual.ElementAt(1).CultureCode);
            Assert.AreEqual("English (United States) / en-US", actual.ElementAt(1).Name);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the languages.
        /// </summary>
        /// <value>
        /// The languages.
        /// </value>
        private static List<Data.Entity.Language> LanguagesList => new List<Data.Entity.Language>
        {
            new Data.Entity.Language {Name = "Dutch", CultureCode = CultureCode.DutchNetherlands},
            new Data.Entity.Language {Name = "English", CultureCode = CultureCode.EnglishUnitedStates}
        };

        /// <summary>
        /// Gets the company language accesses.
        /// </summary>
        /// <value>
        /// The company language accesses.
        /// </value>
        private static ICollection<CompanyLanguageAccessDTO> CompanyLanguageAccesses => new List<CompanyLanguageAccessDTO>
        {
            new CompanyLanguageAccessDTO { IsDefault = true, LanguageId = 1, Name = "Dutch (Netherlands)", CultureCode = CultureCode.DutchNetherlands},
            new CompanyLanguageAccessDTO { IsDefault = false, LanguageId = 2, Name = "English (United States)", CultureCode = CultureCode.EnglishUnitedStates}
        };

        #endregion
    }
}
