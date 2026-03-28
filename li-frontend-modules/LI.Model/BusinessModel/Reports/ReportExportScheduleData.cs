using LI.Core.Security;
using System;
using System.Linq;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Report export schedule data class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ReportExportScheduleData<T> where T : IScheduleCriteriaData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the report code.
        /// </summary>
        /// <value>
        /// The report code.
        /// </value>
        public string ReportCode { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        public string ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the last executed on.
        /// </summary>
        /// <value>
        /// The last executed on.
        /// </value>
        public DateTime? LastExecutedOn { get; set; }

        /// <summary>
        /// Gets or sets the deleted on.
        /// </summary>
        /// <value>
        /// The deleted on.
        /// </value>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        /// True, if this instance is active; otherwise, False.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the report export schedule filters data. 
        /// </summary>
        /// <value>
        /// The report export schedule filters data.
        /// </value>
        public T ReportExportScheduleFiltersData { get; set; }

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string ReportCodeHash
        {
            get 
            {
                var reportCode = ReportCode.Split('/').ToList();
                return DataValidator.GetHash(reportCode[reportCode.Count - 1]);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether schedule criteria is available or not.
        /// </summary>
        /// <value>
        /// True, if schedule criteria is available; otherwise false.
        /// </value>
        public bool IsScheduleCriteriaAvailable { get; set; }

        /// <summary>
        /// Gets or sets the scheduled for.
        /// </summary>
        /// <value>
        /// The scheduled for.
        /// </value>
        public string ScheduledFor { get; set; }

        #endregion
    }
}
