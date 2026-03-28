using System.Web;

namespace LI.WebApi
{
    /// <summary>
    /// Web API application class
    /// </summary>
    public class WebApiApplication : HttpApplication
    {
        /// <summary>
        /// Application start event.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void Application_Start()
        {
            //Startup class will be used by Owin
        }
    }
}
