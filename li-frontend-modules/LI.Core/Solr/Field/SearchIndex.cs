namespace LI.Core.Solr.Field
{
    /// <summary>
    /// Search index class
    /// </summary>
    public static class SearchIndex
    {
        #region Member variables

        /// <summary>
        /// The identifier
        /// </summary>
        public const string Id = "ID";

        /// <summary>
        /// The URL
        /// </summary>
        public const string Url = "URL";

        /// <summary>
        /// The title text
        /// </summary>
        public const string TitleText = "Title_Text";

        /// <summary>
        /// The title text french belgium
        /// </summary>
        public const string TitleTextFrenchBelgium = "Title_Text_FR_BE";

        /// <summary>
        /// The title text dutch belgium
        /// </summary>
        public const string TitleTextDutchBelgium = "Title_Text_NL_BE";

        /// <summary>
        /// The source
        /// </summary>
        public const string Source = "Source";

        /// <summary>
        /// The source type
        /// </summary>
        public const string SourceType = "SourceType";

        /// <summary>
        /// The issue number
        /// </summary>
        public const string IssueNumber = "IssueNumber";

        /// <summary>
        /// The date publication
        /// </summary>
        public const string DatePublication = "DatePublication";

        /// <summary>
        /// The publisher
        /// </summary>
        public const string Publisher = "Publisher";

        /// <summary>
        /// The source hf
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Hf")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hf")]
        public const string SourceHf = "Source_HF";

        /// <summary>
        /// The source hf french belgium
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Hf")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hf")]
        public const string SourceHfFrenchBelgium = "Source_FR_BE_HF";

        /// <summary>
        /// The source hf dutch belgium
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Hf")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hf")]
        public const string SourceHfDutchBelgium = "Source_NL_BE_HF";

        /// <summary>
        /// The timestamp
        /// </summary>
        public const string Timestamp = "timestamp";

        /// <summary>
        /// The text2
        /// </summary>
        public const string Text2 = "Text_Text_2";

        /// <summary>
        /// The text2 french belgium
        /// </summary>
        public const string Text2FrenchBelgium = "Text_Text_2_FR_BE";

        /// <summary>
        /// The text2 dutch belgium
        /// </summary>
        public const string Text2DutchBelgium = "Text_Text_2_NL_BE";

        /// <summary>
        /// The summary text
        /// </summary>
        public const string SummaryText = "Summary_Text";

        /// <summary>
        /// The summary text french belgium
        /// </summary>
        public const string SummaryTextFrenchBelgium = "Summary_Text_FR_BE";

        /// <summary>
        /// The summary text dutch belgium
        /// </summary>
        public const string SummaryTextDutchBelgium = "Summary_Text_NL_BE";

        /// <summary>
        /// The issuing institution
        /// </summary>
        public const string IssuingInstitution = "IssuingInstitution";

        /// <summary>
        /// The law name
        /// </summary>
        public const string LawName = "LawName";

        /// <summary>
        /// The law area
        /// </summary>
        public const string LawArea = "LawArea";

        /// <summary>
        /// The law area french belgium
        /// </summary>
        public const string LawAreaFrenchBelgium = "LawArea_FR_BE";

        /// <summary>
        /// The law area dutch belgium
        /// </summary>
        public const string LawAreaDutchBelgium = "LawArea_NL_BE";

        /// <summary>
        /// The parl dossier number
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Parl")]
        public const string ParlDossierNumber = "ParlDossierNumber";

        /// <summary>
        /// The authors
        /// </summary>
        public const string Authors = "Authors";

        /// <summary>
        /// The authors search
        /// </summary>
        public const string AuthorsSearch = "Authors_Search";

        /// <summary>
        /// The access code
        /// </summary>
        public const string AccessCode = "AccessCode";

        /// <summary>
        /// The date enactment
        /// </summary>
        public const string DateEnactment = "DateEnactment";

        /// <summary>
        /// The date commencement
        /// </summary>
        public const string DateCommencement = "DateCommencement";

        /// <summary>
        /// The date withdrawal
        /// </summary>
        public const string DateWithdrawal = "DateWithdrawal";

        /// <summary>
        /// The date add
        /// </summary>
        public const string DateAdd = "DateAdd";

        /// <summary>
        /// The issue year
        /// </summary>
        public const string IssueYear = "IssueYear";

        /// <summary>
        /// The isbn issn
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public const string IsbnIssn = "ISBNISSN";

        /// <summary>
        /// The publication number
        /// </summary>
        public const string PublicationNumber = "PublicationNumber";

        /// <summary>
        /// The search number
        /// </summary>
        public const string SearchNumber = "SearchNumber";

        /// <summary>
        /// The case number
        /// </summary>
        public const string CaseNumber = "CaseNumber";

        /// <summary>
        /// The sort number
        /// </summary>
        public const string SortNumber = "SortNumber";

        /// <summary>
        /// The annotated
        /// </summary>
        public const string Annotated = "Annotated";

        /// <summary>
        /// The law identifier
        /// </summary>
        public const string LawId = "LawID";

        /// <summary>
        /// The run identifier
        /// </summary>
        public const string RunId = "RunID";

        /// <summary>
        /// The score
        /// </summary>
        public const string Score = "score";

        /// <summary>
        /// The document visibility
        /// </summary>
        public const string DocumentVisibility = "DocumentVisibility";

        /// <summary>
        /// The source fc
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Fc")]
        public const string SourceFc = "Source_FC";

        /// <summary>
        /// The search2 fc
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Fc")]
        public const string Search2Fc = "Search2_FC";

        /// <summary>
        /// The jurisdiction hf
        /// </summary>
        public const string JurisdictionHf = "Jurisdiction_HF";

        /// <summary>
        /// The jurisdiction hf french belgium
        /// </summary>
        public const string JurisdictionHfFrenchBelgium = "Jurisdiction_FR_BE_HF";

        /// <summary>
        /// The jurisdiction hf dutch belgium
        /// </summary>
        public const string JurisdictionHfDutchBelgium = "Jurisdiction_NL_BE_HF";

        /// <summary>
        /// The issuing institution hf
        /// </summary>
        public const string IssuingInstitutionHf = "IssuingInstitution_HF";

        /// <summary>
        /// The issuing institution hf french belgium
        /// </summary>
        public const string IssuingInstitutionHfFrenchBelgium = "IssuingInstitution_FR_BE_HF";

        /// <summary>
        /// The issuing institution hf dutch belgium
        /// </summary>
        public const string IssuingInstitutionHfDutchBelgium = "IssuingInstitution_NL_BE_HF";

        /// <summary>
        /// The source identifier
        /// </summary>
        public const string SourceId = "SourceID";

        /// <summary>
        /// The search numbers
        /// </summary>
        public const string SearchNumbers = "SearchNumbers";

        /// <summary>
        /// The topic
        /// </summary>
        public const string Topic = "Topic";

        /// <summary>
        /// The topic french belgium
        /// </summary>
        public const string TopicFrenchBelgium = "Topic_FR_BE";

        /// <summary>
        /// The topic dutch belgium
        /// </summary>
        public const string TopicDutchBelgium = "Topic_NL_BE";

        /// <summary>
        /// The status
        /// </summary>
        public const string Status = "Status";

        /// <summary>
        /// The status french belgium
        /// </summary>
        public const string StatusFrenchBelgium = "Status_FR_BE";

        /// <summary>
        /// The status dutch belgium
        /// </summary>
        public const string StatusDutchBelgium = "Status_NL_BE";

        /// <summary>
        /// The categories hf
        /// </summary>
        public const string CategoriesHf = "Categories_HF";

        /// <summary>
        /// The categories hf french belgium
        /// </summary>
        public const string CategoriesHfFrenchBelgium = "Categories_FR_BE_HF";

        /// <summary>
        /// The categories hf dutch belgium
        /// </summary>
        public const string CategoriesHfDutchBelgium = "Categories_NL_BE_HF";

        /// <summary>
        /// The sources
        /// </summary>
        public const string Sources = "Sources";

        /// <summary>
        /// The document types
        /// </summary>
        public const string DocumentTypes = "DocumentTypes";

        /// <summary>
        /// The document types french belgium
        /// </summary>
        public const string DocumentTypesFrenchBelgium = "DocumentTypes_FR_BE";

        /// <summary>
        /// The document types dutch belgium
        /// </summary>
        public const string DocumentTypesDutchBelgium = "DocumentTypes_NL_BE";

        /// <summary>
        /// The keyword
        /// </summary>
        public const string Keyword = "KeyWord";

        /// <summary>
        /// The keyword french belgium
        /// </summary>
        public const string KeywordFrenchBelgium = "KeyWord_FR_BE";

        /// <summary>
        /// The keyword dutch belgium
        /// </summary>
        public const string KeywordDutchBelgium = "KeyWord_NL_BE";

        /// <summary>
        /// The top result
        /// </summary>
        public const string TopResult = "[topresult]";

        /// <summary>
        /// The primary title
        /// </summary>
        public const string PrimaryTitle = "PrimaryTitle";

        /// <summary>
        /// The primary title french belgium
        /// </summary>
        public const string PrimaryTitleFrenchBelgium = "PrimaryTitle_FR_BE";

        /// <summary>
        /// The primary title dutch belgium
        /// </summary>
        public const string PrimaryTitleDutchBelgium = "PrimaryTitle_NL_BE";

        /// <summary>
        /// The secondary title
        /// </summary>
        public const string SecondaryTitle = "SecondaryTitle";

        /// <summary>
        /// The secondary title french belgium
        /// </summary>
        public const string SecondaryTitleFrenchBelgium = "SecondaryTitle_FR_BE";

        /// <summary>
        /// The secondary title dutch belgium
        /// </summary>
        public const string SecondaryTitleDutchBelgium = "SecondaryTitle_NL_BE";

        /// <summary>
        /// The book price
        /// </summary>
        public const string BookPrice = "BookPrice";

        /// <summary>
        /// The special features
        /// </summary>
        public const string SpecialFeatures = "SpecialFeatures";

        /// <summary>
        /// The text query weight function
        /// </summary>
        public const string TextQueryWeightFunction = "textQueryWeightFunction";

        /// <summary>
        /// The text query weight dynamic function
        /// </summary>
        public const string TextQueryWeightDynamicFunction = "textQueryWeightFunction:$textQueryWeightFunction";

        /// <summary>
        /// The date boost function
        /// </summary>
        public const string DateBoostFunction = "dateBoostFunction";

        /// <summary>
        /// The date boost dynamic function
        /// </summary>
        public const string DateBoostDynamicFunction = "dateBoostFunction:$dateBoostFunction";

        /// <summary>
        /// The bibliometric boost function
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibliometric")]
        public const string BibliometricBoostFunction = "bibliometricBoostFunction";

        /// <summary>
        /// The bibliometric boost dynamic function
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibliometric")]
        public const string BibliometricBoostDynamicFunction = "bibliometricBoostFunction:$bibliometricBoostFunction";

        /// <summary>
        /// The lowercase title
        /// </summary>
        public const string LowercaseTitle = "LowercaseTitle";

        /// <summary>
        /// The lowercase title french belgium
        /// </summary>
        public const string LowercaseTitleFrenchBelgium = "LowercaseTitle_FR_BE";

        /// <summary>
        /// The lowercase title dutch belgium
        /// </summary>
        public const string LowercaseTitleDutchBelgium = "LowercaseTitle_NL_BE";

        /// <summary>
        /// The date modification
        /// </summary>
        public const string DateModification = "DateModification";

        /// <summary>
        /// The law document type
        /// </summary>
        public const string LawDocumentType = "LawDocumentType";

        /// <summary>
        /// The language code
        /// </summary>
        public const string LanguageCode = "LanguageCode";

        /// <summary>
        /// The has access
        /// </summary>
        public const string HasAccess = "HasAccess";

        /// <summary>
        /// The series
        /// </summary>
        public const string Series = "Series";

        #endregion
    }
}
