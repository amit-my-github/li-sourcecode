using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Solr.Data
{
    /// <summary>
    /// Language field test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LanguageFieldTest : TestBase
    {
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
        /// Scenario: Test GetPrimaryTitleField method for Dutch Netherlands
        /// Expectation: Result should be PrimaryTitle.
        /// </summary>
        [TestMethod]
        public void GetPrimaryTitleFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetPrimaryTitleField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.PrimaryTitle, actual);
        }

        /// <summary>
        /// Scenario: Test GetPrimaryTitleField method for Dutch Belgium
        /// Expectation: Result should be PrimaryTitle_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetPrimaryTitleFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetPrimaryTitleField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.PrimaryTitleDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetPrimaryTitleField method for French Belgium
        /// Expectation: Result should be PrimaryTitle_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetPrimaryTitleFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetPrimaryTitleField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.PrimaryTitleFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetSecondaryTitleField method for Dutch Netherlands
        /// Expectation: Result should be SecondaryTitle.
        /// </summary>
        [TestMethod]
        public void GetSecondaryTitleFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetSecondaryTitleField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.SecondaryTitle, actual);
        }

        /// <summary>
        /// Scenario: Test GetSecondaryTitleField method for Dutch Belgium
        /// Expectation: Result should be SecondaryTitle_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetSecondaryTitleFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetSecondaryTitleField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.SecondaryTitleDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetSecondaryTitleField method for French Belgium
        /// Expectation: Result should be SecondaryTitle_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetSecondaryTitleFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetSecondaryTitleField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.SecondaryTitleFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetTitleTextField method for Dutch Netherlands
        /// Expectation: Result should be TitleText.
        /// </summary>
        [TestMethod]
        public void GetTitleTextFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetTitleTextField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.TitleText, actual);
        }

        /// <summary>
        /// Scenario: Test GetTitleTextField method for Dutch Belgium
        /// Expectation: Result should be TitleText_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetTitleTextFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetTitleTextField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.TitleTextDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetTitleTextField method for French Belgium
        /// Expectation: Result should be TitleText_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetTitleTextFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetTitleTextField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.TitleTextFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetSummaryTextField method for Dutch Netherlands
        /// Expectation: Result should be SummaryText.
        /// </summary>
        [TestMethod]
        public void GetSummaryTextFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetSummaryTextField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.SummaryText, actual);
        }

        /// <summary>
        /// Scenario: Test GetSummaryTextField method for Dutch Belgium
        /// Expectation: Result should be SummaryText_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetSummaryTextFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetSummaryTextField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.SummaryTextDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetSummaryTextField method for French Belgium
        /// Expectation: Result should be SummaryText_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetSummaryTextFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetSummaryTextField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.SummaryTextFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetLowercaseTitleField method for Dutch Netherlands
        /// Expectation: Result should be LowercaseTitle.
        /// </summary>
        [TestMethod]
        public void GetLowercaseTitleFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetLowercaseTitleField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.LowercaseTitle, actual);
        }

        /// <summary>
        /// Scenario: Test GetLowercaseTitleField method for Dutch Belgium
        /// Expectation: Result should be LowercaseTitle_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetLowercaseTitleFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetLowercaseTitleField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.LowercaseTitleDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetLowercaseTitleField method for French Belgium
        /// Expectation: Result should be LowercaseTitle_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetLowercaseTitleFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetLowercaseTitleField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.LowercaseTitleFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetStatusField method for Dutch Netherlands
        /// Expectation: Result should be Status.
        /// </summary>
        [TestMethod]
        public void GetStatusFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetStatusField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.Status, actual);
        }

        /// <summary>
        /// Scenario: Test GetStatusField method for Dutch Belgium
        /// Expectation: Result should be Status_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetStatusFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetStatusField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.StatusDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetStatusField method for French Belgium
        /// Expectation: Result should be Status_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetStatusFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetStatusField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.StatusFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetSourceHfField method for Dutch Netherlands
        /// Expectation: Result should be SourceHf.
        /// </summary>
        [TestMethod]
        public void GetSourceHfFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetSourceHfField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.SourceHf, actual);
        }

        /// <summary>
        /// Scenario: Test GetSourceHfField method for Dutch Belgium
        /// Expectation: Result should be SourceHf_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetSourceHfFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetSourceHfField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.SourceHfDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetSourceHfField method for French Belgium
        /// Expectation: Result should be SourceHf_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetSourceHfFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetSourceHfField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.SourceHfFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetJurisdictionHfField method for Dutch Netherlands
        /// Expectation: Result should be JurisdictionHf.
        /// </summary>
        [TestMethod]
        public void GetJurisdictionHfFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetJurisdictionHfField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.JurisdictionHf, actual);
        }

        /// <summary>
        /// Scenario: Test GetJurisdictionHfField method for Dutch Belgium
        /// Expectation: Result should be JurisdictionHf_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetJurisdictionHfFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetJurisdictionHfField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.JurisdictionHfDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetJurisdictionHfField method for French Belgium
        /// Expectation: Result should be JurisdictionHf_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetJurisdictionHfFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetJurisdictionHfField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.JurisdictionHfFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetIssuingInstitutionHfField method for Dutch Netherlands
        /// Expectation: Result should be IssuingInstitutionHf.
        /// </summary>
        [TestMethod]
        public void GetIssuingInstitutionHfFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetIssuingInstitutionHfField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.IssuingInstitutionHf, actual);
        }

        /// <summary>
        /// Scenario: Test GetIssuingInstitutionHfField method for Dutch Belgium
        /// Expectation: Result should be IssuingInstitutionHf_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetIssuingInstitutionHfFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetIssuingInstitutionHfField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.IssuingInstitutionHfDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetIssuingInstitutionHfField method for French Belgium
        /// Expectation: Result should be IssuingInstitutionHf_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetIssuingInstitutionHfFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetIssuingInstitutionHfField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.IssuingInstitutionHfFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetCategoriesHfField method for Dutch Netherlands
        /// Expectation: Result should be CategoriesHf.
        /// </summary>
        [TestMethod]
        public void GetCategoriesHfFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetCategoriesHfField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.CategoriesHf, actual);
        }

        /// <summary>
        /// Scenario: Test GetCategoriesHfField method for Dutch Belgium
        /// Expectation: Result should be CategoriesHf_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetCategoriesHfFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetCategoriesHfField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.CategoriesHfDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetCategoriesHfField method for French Belgium
        /// Expectation: Result should be CategoriesHf_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetCategoriesHfFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetCategoriesHfField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.CategoriesHfFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetLawAreaField method for Dutch Netherlands
        /// Expectation: Result should be LawArea.
        /// </summary>
        [TestMethod]
        public void GetLawAreaFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetLawAreaField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.LawArea, actual);
        }

        /// <summary>
        /// Scenario: Test GetLawAreaField method for Dutch Belgium
        /// Expectation: Result should be LawArea_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetLawAreaFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetLawAreaField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.LawAreaDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetLawAreaField method for French Belgium
        /// Expectation: Result should be LawArea_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetLawAreaFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetLawAreaField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.LawAreaFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeywordField method for Dutch Netherlands
        /// Expectation: Result should be Keyword.
        /// </summary>
        [TestMethod]
        public void GetKeywordFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetKeywordField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.Keyword, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeywordField method for Dutch Belgium
        /// Expectation: Result should be Keyword_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetKeywordFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetKeywordField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.KeywordDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetKeywordField method for French Belgium
        /// Expectation: Result should be Keyword_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetKeywordFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetKeywordField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.KeywordFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetText2Field method for Dutch Netherlands
        /// Expectation: Result should be Text2.
        /// </summary>
        [TestMethod]
        public void GetText2FieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetText2Field(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.Text2, actual);
        }

        /// <summary>
        /// Scenario: Test GetText2Field method for Dutch Belgium
        /// Expectation: Result should be Text2_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetText2FieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetText2Field(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.Text2DutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetText2Field method for French Belgium
        /// Expectation: Result should be Text2_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetText2FieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetText2Field(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.Text2FrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentTypesField method for Dutch Netherlands
        /// Expectation: Result should be DocumentTypes.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetDocumentTypesField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.DocumentTypes, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentTypesField method for Dutch Belgium
        /// Expectation: Result should be DocumentTypes_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetDocumentTypesField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.DocumentTypesDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentTypesField method for French Belgium
        /// Expectation: Result should be DocumentTypes_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetDocumentTypesFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetDocumentTypesField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.DocumentTypesFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetTopicField method for Dutch Netherlands
        /// Expectation: Result should be Topic.
        /// </summary>
        [TestMethod]
        public void GetTopicFieldForDutchNetherlandsTest()
        {
            //Act
            var actual = LanguageField.GetTopicField(CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.Topic, actual);
        }

        /// <summary>
        /// Scenario: Test GetTopicField method for Dutch Belgium
        /// Expectation: Result should be Topic_NL_BE.
        /// </summary>
        [TestMethod]
        public void GetTopicFieldForDutchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetTopicField(CultureCode.DutchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.TopicDutchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetTopicField method for French Belgium
        /// Expectation: Result should be Topic_FR_BE.
        /// </summary>
        [TestMethod]
        public void GetTopicFieldForFrenchBelgiumTest()
        {
            //Act
            var actual = LanguageField.GetTopicField(CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.TopicFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetFields method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetFieldsTest()
        {
            //Act
            var actual = LanguageField.GetFields(SearchIndex.PrimaryTitle);

            //Assert
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetField method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetFieldTest()
        {
            //Act
            var actual = LanguageField.GetField(SearchIndex.PrimaryTitle, CultureCode.FrenchBelgium);

            //Assert
            Assert.AreEqual(SearchIndex.PrimaryTitleFrenchBelgium, actual);
        }

        /// <summary>
        /// Scenario: Test GetField method default test
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetFieldDefaultTest()
        {
            //Act
            var actual = LanguageField.GetField(SearchIndex.PrimaryTitle, CultureCode.DutchNetherlands);

            //Assert
            Assert.AreEqual(SearchIndex.PrimaryTitle, actual);
        }

        #endregion
    }
}
