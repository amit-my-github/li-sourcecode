using System.Collections.Generic;

namespace LI.WebApi.Test.TestConfiguration.Resources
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
                        {"ApplicationErrorMessage", "Sorry! Something went wrong. Please contact info@legalintelligence.com so we can try to fix it."},
                        {"Authentication_IncorrectClientIdOrSecret", "The client id or client secret is incorrect."},
                        {"Authentication_InsufficientRole", "The client is not authorize to use api."},
                        {"Sources_Request_InvalidSortBy", "Sort parameter value is not valid."},
                        {"Sources_Request_RowsMaximumValueLimit", "Rows must be less than or equal to {0}"},
                        {"Sources_Request_StartLimit", "Start position must be between {0} and {1}"},
                        {"ValidationFailMessage", "The request is invalid."},
                        {"Search_Request_InvalidSortBy", "Sort parameter value is not valid."},
                        {"Search_Request_RowsMaximumValueLimit", "Rows must be less than or equal to {0}"},
                        {"Search_Request_Start_Limit", "Start position must be between {0} and {1}"},
                        {"TextSearch_BlankSearchText", "Please provide search text."},
                        {"Search_Request_InvalidFilter", "Specified filer is not in correct format."},
                        {"Sources_NavigationGroup_LawArea", "Rechtsgebied"},
                        {"Sources_NavigationGroup_Publisher", "Uitgever"},
                        {"Sources_NavigationGroup_Source_HF", "Bron"},
                        {"Search_NavigationGroup_Source_HF", "Bron"},
                        {"Search_NavigationGroup_Jurisdiction_HF", "Type"},
                        {"Search_NavigationGroup_IssuingInstitution_HF", "Instantie"},
                        {"Publisher_Subscription_Access_Denied_Message", "Access Denied for publisher subscription"},
                        {"Unauthorized_Ip_Address_Message", "Requested operation can not be performed due to unauthorized IP address"},
                        {"ContentApi_Invalid_From_Date_Message", "The from-date is either empty or invalid based on coordinated universal time format. Date should in either yyyy-MM-ddTHH:mm:ss.fffZ or yyyy-MM-ddTHH:mm:ssZ format." },
                        {"ContentApi_Invalid_To_Date_Message", "The to-date is either empty or invalid based on coordinated universal time format. Date should in either yyyy-MM-ddTHH:mm:ss.fffZ or yyyy-MM-ddTHH:mm:ssZ format." },
                        {"ContentApi_DateDifference_Message", "The from-date must be equal to or earlier than the to-date." },
                        {"User_Auto_Login_Email_Address_Not_Valid", "Email address is either empty or not valid." }
                    }
                }
            };
        }

        #endregion
    }
}
