using System.Collections.Generic;

namespace LI.AlertsSender.Test.TestConfiguration.Resources
{
    /// <summary>
    /// Resource manager class
    /// </summary>
    public static class ResourceManager
    {
        #region Methods

        /// <summary>
        /// Gets the resources.
        /// </summary>
        /// <returns>Returns resources</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Dictionary<string, Dictionary<string, string>> GetResources()
        {
            return new Dictionary<string, Dictionary<string, string>>
            {
                {
                    "TextResources", new Dictionary<string, string>
                    {
                        {"Alert_Sender_Result", "result"},
                        {"Alert_Sender_Results", "results"},
                        {"Alert_Sender_Intraday", "Intraday"},
                        {"Alert_Sender_Weekly", "Weekly"},
                        {"Alert_Sender_Daily", "Daily"},
                        {"Alert_Sender_SearchCriteria", "Search criteria"},
                        {"Alert_Sender_NoSearchText", "no search text"},
                        {"Alert_Sender_SourceCriteria", "Source"},
                        {"Alert_Sender_Criteria", "Criteria"},
                        {"Alert_Sender_DocumentAdded_To", "Document added to"},
                        {"Alert_Sender_ResultsFound", "results found"},
                        {"Alert_Sender_Results_Shown", "results"},
                        {"Alert_Sender_ResultFound", "result found"},
                        {"Alert_Sender_DailyAlert", "Daily alert"},
                        {"Alert_Sender_WeeklyAlert", "Weekly alert"},
                        {"Alert_Sender_IntradayAlert", "Intraday alert"},
                        {"Alert_Sender_CombineAlertMailSubject", "Alert overview"},
                        {"Alert_Sender_WeeklyAlertMailSubject", "Weekly alert"},
                        {"Alert_Sender_DailyAlertMailSubject", "Daily alert"},
                        {"AdvanceSearchCriteriaMessage", "Search has been done with comprehensive search"},
                        {"Alert_Sender_SearchedFor", "Searched for"},
                        {"Alert_Sender_SearchInTitle", "Searched in title"},
                        {"Alert_Sender_AuthorSurname", "Author surname"},
                        {"Alert_Sender_WithoutTheWords", "Without the words"},
                        {"Alert_Sender_AlertName", "Alert"},
                        {"Alert_Sender_AlertRemarks", "Note"},
                        {"DossierAlertEmailSourcePrefix", "Bron" }
                    }
                }
            };
        }

        #endregion
    }
}
