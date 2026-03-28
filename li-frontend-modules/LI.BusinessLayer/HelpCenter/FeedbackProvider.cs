using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using System;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Feedback provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IFeedbackProvider" />
    public class FeedbackProvider : BusinessBase, IFeedbackProvider
    {
        #region Member variables

        /// <summary>
        /// The help center topic repository
        /// </summary>
        private readonly IHelpCenterFeedbackRepository _helpCenterFeedbackRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="helpCenterFeedbackRepository">The help center feedback repository.</param>
        public FeedbackProvider(string subSiteCode, IHelpCenterFeedbackRepository helpCenterFeedbackRepository)
        {
            _helpCenterFeedbackRepository = helpCenterFeedbackRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>Gets the help center feedback.</summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns help center feedback response.</returns>
        public FeedbackListResponse GetHelpCenterFeedback(FeedbackListRequest  request)
        {
            if (request != null)
            {
                _helpCenterFeedbackRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var feedbackData = _helpCenterFeedbackRepository.GetFeedback(request.CompanyId, request.FeedbackId, request.IsHappy, ParseSortOrder(request.SortOrder), request.StartOffset <= 0 ? 1 : request.StartOffset + 1, request.StartOffset + ConfigurationParameter.PageSizeForAdminModule);
                if (feedbackData.HasData())
                {
                    return ParseFeedback(feedbackData);
                }
            }
            return null;
        }

        /// <summary>
        /// Parses the feedback.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        /// <returns>
        /// Returns feedback list.
        /// </returns>
        private static FeedbackListResponse ParseFeedback(DataSet feedbackData)
        {
            FeedbackListResponse response = null;
            if (feedbackData.Tables.Count == 2)
            {
                response = new FeedbackListResponse();
                if (feedbackData.Tables[0].Rows.Count > 0)
                {
                    response.FeedbackList.AddRange(Enumerable.Select(feedbackData.Tables[0].AsEnumerable(), dataRow => new Feedback
                    {
                        Id = dataRow.Field<long>("Id"),
                        FeedbackDate = dataRow.Field<DateTime>("DateAdded"),
                        EmailAddress = dataRow.Field<string>("Email"),
                        IsHappy = dataRow.Field<bool>("IsHappy"),
                        UserFullName = dataRow.Field<string>("UserFullName"),
                        CompanyName = dataRow.Field<string>("CompanyName"),
                        TopicTitle = dataRow.Field<string>("TopicTitle"),
                        SubtopicTitle = dataRow.Field<string>("SubtopicTitle"),
                        FeedbackText = dataRow.Field<string>("FeedbackText")
                    }).ToList());
                }
                if (feedbackData.Tables[1].Rows.Count > 0)
                {
                    response.TotalResult = feedbackData.Tables[1].Rows[0].Field<int>("TotalCount");
                }
            }
            return response;
        }

        /// <summary>Parses the sort order.</summary>
        /// <param name="feedbackSortOrder">The feedback sort order.</param>
        /// <returns>Returns feedback sorting.</returns>
        private static string ParseSortOrder(string feedbackSortOrder)
        {
            string sortOrder;
            switch (feedbackSortOrder)
            {
                case FeedbackListSortOrder.FeedbackType:
                    sortOrder = "HelpCenterFeedback.IsHappy desc";
                    break;
                case FeedbackListSortOrder.EmailAddress:
                    sortOrder = "AppUser.Email";
                    break;
                default:
                    sortOrder = "HelpCenterFeedback.DateAdded desc";
                    break;
            }
            return sortOrder;
        }

        #endregion
    }
}
