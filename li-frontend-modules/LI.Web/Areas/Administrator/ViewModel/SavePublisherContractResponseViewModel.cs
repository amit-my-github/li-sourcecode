using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save publisher contract response view model class
    /// </summary>
    public class SavePublisherContractResponseViewModel
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }


        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the publisher contract view model.
        /// </summary>
        /// <value>
        /// The publisher contract view model.
        /// </value>
        public PublisherContractViewModel PublisherContractViewModel { get; set; }


    }
}