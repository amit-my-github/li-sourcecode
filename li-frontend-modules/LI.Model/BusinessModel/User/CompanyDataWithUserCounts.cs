namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Company data with user counts class
    /// </summary>
    public class CompanyDataWithUserCounts
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the maximum users.
        /// </summary>
        /// <value>
        /// The maximum users.
        /// </value>
        public int MaxUsers { get; set; }

        /// <summary>
        /// Gets or sets the active users.
        /// </summary>
        /// <value>
        /// The active users.
        /// </value>
        public int ActiveUsers { get; set; }

        /// <summary>
        /// Gets or sets the logged in users.
        /// </summary>
        /// <value>
        /// The logged in users.
        /// </value>
        public int LoggedInUsers { get; set; }

        /// <summary>
        /// Gets or sets the blocked users.
        /// </summary>
        /// <value>
        /// The blocked users.
        /// </value>
        public int BlockedUsers { get; set; }

        /// <summary>
        /// Gets or sets the company administrators.
        /// </summary>
        /// <value>
        /// The company administrators.
        /// </value>
        public int CompanyAdministrators { get; set; }

        /// <summary>
        /// Gets or sets the expired users.
        /// </summary>
        /// <value>
        /// The expired users.
        /// </value>
        public int ExpiredUsers { get; set; }

        /// <summary>
        /// Gets or sets the not active users.
        /// </summary>
        /// <value>
        /// The not active users.
        /// </value>
        public int NotActiveUsers { get; set; }

        /// <summary>
        /// Gets or sets the deactivated users.
        /// </summary>
        /// <value>
        /// The deactivated users.
        /// </value>
        public int DeactivatedUsers { get; set; }

        /// <summary>
        /// Gets or sets the application not yet used.
        /// </summary>
        /// <value>
        /// The application not yet used.
        /// </value>
        public int ApplicationNotYetUsed { get; set; }

        /// <summary>
        /// Gets or sets the application not used for long time.
        /// </summary>
        /// <value>
        /// The application not used for long time.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "long")]
        public int ApplicationNotUsedForLongTime { get; set; }

        /// <summary>
        /// Gets or sets the unconfirmed users.
        /// </summary>
        /// <value>
        /// The unconfirmed users.
        /// </value>
        public int UnconfirmedUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow user import.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow user import; otherwise, <c>false</c>.
        /// </value>
        public bool AllowUserImport { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether user creation is allowed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if user creation is allowed; otherwise, <c>false</c>.
        /// </value>
        public bool AllowUserCreation { get; set; }

        /// <summary>
        /// Gets or sets the deleted users.
        /// </summary>
        /// <value>
        /// The deleted users.
        /// </value>
        public int DeletedUsers { get; set; }

        /// <summary>
        /// Gets or sets the university students.
        /// </summary>
        /// <value>
        /// The university students.
        /// </value>
        public int UniversityStudents { get; set; }

        /// <summary>
        /// Gets or sets the university employees.
        /// </summary>
        /// <value>
        /// The university employees.
        /// </value>
        public int UniversityEmployees { get; set; }

        /// <summary>
        /// Gets or sets the university teachers.
        /// </summary>
        /// <value>
        /// The university teachers.
        /// </value>
        public int UniversityTeachers { get; set; }
    }
}
