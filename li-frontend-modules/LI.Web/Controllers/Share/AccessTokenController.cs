using System.Web.Mvc;
using LI.Web.Core.Controllers;

namespace LI.Web.Controllers.Share
{
    /// <summary>
    /// Access Token Controller class
    /// </summary>
    public class AccessTokenController : BaseController
    {
        /// <summary>
        /// Action method invoked after Facebook social post 
        /// </summary>
        /// <returns>Returns the View</returns>
        public ActionResult FacebookFeedback()
        {
            return View();
        }
    }
}