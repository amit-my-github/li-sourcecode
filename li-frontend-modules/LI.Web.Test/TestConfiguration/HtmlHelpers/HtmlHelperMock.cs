using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Rhino.Mocks;

namespace LI.Web.Test.TestConfiguration.HtmlHelpers
{
    /// <summary>
    /// HTML helper mock class
    /// </summary>
    public static class HtmlHelperMock
    {
        /// <summary>
        /// Creates the HTML helper mock.
        /// </summary>
        /// <typeparam name="T">The controller type.</typeparam>
        /// <param name="controller">The controller.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <param name="controllerRequired">if set to <c>true</c> [controller required].</param>
        /// <returns>
        /// Returns HTML helper mock
        /// </returns>
        public static HtmlHelper CreateMock<T>(T controller, HttpContextBase httpContext, bool controllerRequired)
        {
            var routeData = new RouteData();
            
            var viewContext = MockRepository.GenerateStub<ViewContext>();
            viewContext.HttpContext = httpContext;
            viewContext.RequestContext = new RequestContext(httpContext, routeData);
            viewContext.RouteData = routeData;
            viewContext.ViewData = new ViewDataDictionary { Model = null };
            if (controllerRequired)
            {
                viewContext.Controller = controller as Controller;
            }

            var helper = new HtmlHelper(viewContext, new ViewPage());
            if (helper.RouteCollection.Count == 0)
            {
                helper.RouteCollection.MapRoute(
                    "Default",
                    "{controller}/{action}/{id}",
                    new { controller = "Home", action = "Index", id = string.Empty }
                );
            }
            return helper;
        }

        /// <summary>
        /// Creates the HTML helper mock for model.
        /// </summary>
        /// <typeparam name="TModel">The type of the model.</typeparam>
        /// <param name="model">The model.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Returns HTML helper mock
        /// </returns>
        public static HtmlHelper<TModel> CreateMockForModel<TModel>(TModel model, HttpContextBase httpContext)
        {
            var routeData = new RouteData();
            var viewContext = MockRepository.GenerateStub<ViewContext>();
            viewContext.HttpContext = httpContext;
            viewContext.RequestContext = new RequestContext(httpContext, routeData);
            viewContext.RouteData = routeData;
            viewContext.ViewData = new ViewDataDictionary { Model = model };

            var helper = new HtmlHelper<TModel>(viewContext, new ViewPage());
            if (helper.RouteCollection.Count == 0)
            {
                helper.RouteCollection.MapRoute(
                    "Default",
                    "{controller}/{action}/{id}",
                    new { controller = "Home", action = "Index", id = string.Empty }
                );
            }
            return helper;
        }
    }
}
