using System.Web;

namespace LI.Web.Model
{
    /// <summary>
    /// Light box link request class
    /// </summary>
    public class LightBoxLinkRequest
    {
        /// <summary>
        /// Gets or sets the light box identifier.
        /// </summary>
        /// <value> 
        /// The light box identifier.
        /// </value>
        public string LightBoxId { get; set; }

        /// <summary>
        /// Gets or sets the link text.
        /// </summary>
        /// <value>
        /// The link text.
        /// </value>
        public string LinkText { get; set; }

        /// <summary>
        /// Gets or sets the light box URL.
        /// </summary>
        /// <value>
        /// The light box URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string LightBoxUrl { get; set; }

        /// <summary>
        /// Gets or sets the width of the light box.
        /// </summary>
        /// <value>
        /// The width of the light box.
        /// </value>
        public int LightBoxWidth { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier.
        /// </summary>
        /// <value>
        /// The parent identifier.
        /// </value>
        public string ParentId { get; set; }

        /// <summary>
        /// Gets or sets the model data.
        /// </summary>
        /// <value>
        /// The model data.
        /// </value>
        public IHtmlString ModelData { get; set; }

        /// <summary>
        /// Gets or sets the HTML attributes.
        /// </summary>
        /// <value>
        /// The HTML attributes.
        /// </value>
        public object HtmlAttributes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [allow HTML].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [allow HTML]; otherwise, <c>false</c>.
        /// </value>
        public bool AllowHtml { get; set; }
    }
}