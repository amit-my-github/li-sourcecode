namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Content Api Publisher Access Class 
    /// </summary>
    public class ContentApiPublisherAccess
    {

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the is access allowed.
        /// </summary>
        /// <value>
        /// true indicate publisher content is accessible through content api.
        /// </value>
        public bool HasAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access excluded.
        /// </summary>
        /// <value>
        ///  true means publication titles access has been removed from access right.
        /// </value>
        public bool IsAccessExcluded { get; set; }

    }
}