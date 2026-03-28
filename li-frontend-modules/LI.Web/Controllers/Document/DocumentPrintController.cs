using LI.Web.Core.General.WebConstants;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Document Print controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class DocumentPrintController : Controller
    {
        #region Actions
        
        /// <summary>
        /// Opens print light box.
        /// </summary>
        /// <returns>Returns print light box partial view</returns>
        public ActionResult Print()
        {
            return PartialView(PartialViewPath.PrintDocumentTree);
        }

        #endregion

        
    }
}