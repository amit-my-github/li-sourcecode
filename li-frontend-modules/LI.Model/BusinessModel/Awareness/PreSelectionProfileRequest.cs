using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// PreSelection profile request class
    /// </summary>
    public class PreSelectionProfileRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether send notification.
        /// </summary>
        /// <value>
        ///   true ,if send notification otherwise, false.
        /// </value>
        public bool SendNotification { get; set; }

        /// <summary>
        /// Gets or sets the selected users.
        /// </summary>
        /// <value>
        /// The selected users.
        /// </value>
        public List<int> SelectedUsers { get; set; }

        /// <summary>
        /// Gets or sets the selected department.
        /// </summary>
        /// <value>
        /// The selected department.
        /// </value>
        public List<string> SelectedDepartment { get; set; }

        /// <summary>
        /// Gets or sets the access rights.
        /// </summary>
        /// <value>
        /// The access rights.
        /// </value>
        public List<string> AccessRights { get; set; }

        /// <summary>
        /// Gets or sets the type of the company access.
        /// </summary>
        /// <value>
        /// The type of the company access.
        /// </value>
        public string CompanyAccessType { get; set; }

        #endregion
    }
}