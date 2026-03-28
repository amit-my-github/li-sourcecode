using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Book reading lock view model class
    /// </summary>
    public class BookReadingLockViewModel
    {
        /// <summary>
        /// Gets or sets the book status.
        /// </summary>
        /// <value>
        /// The book status.
        /// </value>
        public string BookStatus { get; set; }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public ICollection<AppUser> Users { get; set; }

        /// <summary>
        /// Gets or sets the header text.
        /// </summary>
        /// <value>
        /// The header text.
        /// </value>
        public string HeaderText { get; set; }
    }
}