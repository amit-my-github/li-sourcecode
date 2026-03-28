namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// CustomFilter email detail class
    /// </summary>
    public class CustomFilterEmailDetail
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the is remove.
        /// </summary>
        /// <value>
        /// The is remove.
        /// </value>
        public bool IsRemove { get; set; }

        /// <summary>
        /// Gets or sets the access right.
        /// </summary>
        /// <value>
        /// The access right.
        /// </value>
        public string AccessRight { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        #endregion
    }
}
