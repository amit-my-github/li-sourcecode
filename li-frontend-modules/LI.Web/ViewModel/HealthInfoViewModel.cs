using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Health info view model class.
    /// </summary>
    public class HealthInfoViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthInfoViewModel"/> class.
        /// </summary>
        public HealthInfoViewModel()
        {
            Components = new List<HealthInfoViewModel>();
        }

        #endregion

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the components.
        /// </summary>
        /// <value>
        /// The components.
        /// </value>
        public ICollection<HealthInfoViewModel> Components { get; private set; }

        /// <summary>
        /// Gets or sets the build number.
        /// </summary>
        /// <value>
        /// The build number.
        /// </value>
        public string BuildNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the machine.
        /// </summary>
        /// <value>
        /// The name of the machine.
        /// </value>
        public string MachineName { get; set; }
    }
}