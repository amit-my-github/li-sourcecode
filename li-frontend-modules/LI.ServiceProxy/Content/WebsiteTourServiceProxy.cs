using LI.Model.BusinessModel.Content;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Website tour service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IWebsiteTourServiceProxy" />
    public class WebsiteTourServiceProxy : ServiceProxyBase, IWebsiteTourServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteTourServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public WebsiteTourServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/WebsiteTour/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <returns>
        /// Returns tours.
        /// </returns>
        public ICollection<WebsiteTourVisitDetail> GetTours()
        {
            return GetRequest<ICollection<WebsiteTourVisitDetail>>("GetTours", null);
        }

        /// <summary>
        /// Gets the tours by category.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns tours by category.
        /// </returns>
        public ICollection<WebsiteTourVisitDetail> GetToursByCategory(int userId, string category)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"category", category }
            };
            return GetRequest<ICollection<WebsiteTourVisitDetail>>("GetToursByCategory", queryParam);
        }

        /// <summary>
        /// Starts the website tour.
        /// </summary>
        /// <param name="request">The request.</param>
        public void StartWebsiteTour(WebsiteTourVisitRequest request)
        {
            MakeRequest<object, WebsiteTourVisitRequest>("StartWebsiteTour", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Completes the website tour.
        /// </summary>
        /// <param name="request">The request.</param>
        public void CompleteWebsiteTour(WebsiteTourVisitRequest request)
        {
            MakeRequest<object, WebsiteTourVisitRequest>("CompleteWebsiteTour", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sets the tour reminder.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SetTourReminder(WebsiteTourVisitRequest request)
        {
            MakeRequest<object, WebsiteTourVisitRequest>("SetTourReminder", ServiceRequestType.Post, request);
        }
        
        /// <summary>
        /// Determines whether automatic trigger tour for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        ///   <c>true</c> if automatic trigger tour; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAutoTriggerTour(int userId, string websiteTourCode)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"websiteTourCode", websiteTourCode}
            };
            return GetRequest<bool>("IsAutoTriggerTour", queryParam);
        }

        /// <summary>
        /// Determines whether tour is enable and  active for the specified website tour code.
        /// </summary>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        ///   <c>true</c> if tour is active ; otherwise, <c>false</c>.
        /// </returns>
        public bool IsActiveTour(string websiteTourCode)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"websiteTourCode", websiteTourCode}
            };
            return GetRequest<bool>("IsActiveTour", queryParam);
        }

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns the website tour list response.
        /// </returns>
        public WebsiteTourListResponse GetWebsiteTours(int startOffset)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<WebsiteTourListResponse>("GetWebsiteTours", queryParam);
        }

        /// <summary>
        /// Updates the specified website tour.
        /// </summary>
        /// <param name="websiteTour">The website tour.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public string Update(WebsiteTour websiteTour)
        {
            return MakeRequest<string, WebsiteTour>("Update", ServiceRequestType.Post, websiteTour);

        }

        /// <summary>
        /// Gets the unvisited tours count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns unvisited and new tours count.
        /// </returns>
        public int GetUnvisitedToursCount(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<int>("GetToursCount", queryParam);
        }

        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void UpdateWebsiteTourPageLastVisitedOn(int userId)
        {
            MakeRequest<object, int>("UpdateWebsiteTourPageLastVisitedOn", ServiceRequestType.Post, userId);
        }

        #endregion
    }
}
