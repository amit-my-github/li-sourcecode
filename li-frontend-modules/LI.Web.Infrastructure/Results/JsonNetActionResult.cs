using System;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace LI.Web.Infrastructure.Results
{
    /// <summary>
    /// Json Action result class
    /// </summary>
    public class JsonNetActionResult : ActionResult
    {
        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public Object Data { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonNetActionResult"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        public JsonNetActionResult(Object data)
        {
            Data = data;
        }

        /// <summary>
        /// Enables processing of the result of an action method by a custom type that inherits from the <see cref="T:System.Web.Mvc.ActionResult" /> class.
        /// </summary>
        /// <param name="context">The context in which the result is executed. The context information includes the controller, HTTP content, request context, and route data.</param>
        public override void ExecuteResult(ControllerContext context)
        {
            if (context != null)
            {
                context.HttpContext.Response.ContentType = "application/json";
                context.HttpContext.Response.Write(JsonConvert.SerializeObject(Data));
            }
        }
    }
}
