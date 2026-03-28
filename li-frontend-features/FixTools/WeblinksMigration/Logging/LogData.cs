namespace WeblinksMigration.Logging
{
    /// <summary>
    /// Log data class
    /// </summary>
    public class LogData
    {
        #region Properties


        /// <summary>
        /// Gets or sets the weblink identifier.
        /// </summary>
        /// <value>
        /// The weblink identifier.
        /// </value>
        public long WeblinkId { get; set; }

        /// <summary>
        /// Gets or sets the weblink title.
        /// </summary>
        /// <value>
        /// The weblink title.
        /// </value>
        public string WeblinkTitle { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long NoteId { get; set; }

        /// <summary>
        /// Gets or sets the other details.
        /// </summary>
        /// <value>
        /// The other details.
        /// </value>
        public string OtherDetails { get; set; }

        #endregion
    }
}
