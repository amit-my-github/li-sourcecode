using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response
{
    /// <summary>
    /// Intershop anonymous session
    /// </summary>
    public class AnonymousSession
    {
        #region Constructor and Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="AnonymousSession"/> class.
        /// </summary>
        public AnonymousSession()
        {
            Tokens = new List<Token>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is successfully created.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is successfully created; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuccessfullyCreated { get; set; }

        /// <summary>
        /// Gets or sets the tokens.
        /// </summary>
        /// <value>
        /// The tokens.
        /// </value>
        public ICollection<Token> Tokens { get; private set; }

        #endregion
    }
}
