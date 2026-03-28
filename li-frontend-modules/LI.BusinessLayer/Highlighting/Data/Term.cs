using System.Collections.Generic;
using System.Drawing;

namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Term class
    /// </summary>
    public class Term
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Term"/> class.
        /// </summary>
        public Term()
        {
            Text = string.Empty;
            Position = -1;
            ForegroundColor = Color.Black;
            BackgroundColor = Color.White; 
            SurroundingWords = new List<Word>();
        }

        #endregion

        #region Propeties

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the position.
        /// </summary>
        /// <value>
        /// The position.
        /// </value>
        public int Position { get; set; }

        /// <summary>
        /// Gets or sets the color of the background.
        /// </summary>
        /// <value>
        /// The color of the background.
        /// </value>
        public Color BackgroundColor { get; set; }

        /// <summary>
        /// Gets or sets the color of the foreground.
        /// </summary>
        /// <value>
        /// The color of the foreground.
        /// </value>
        public Color ForegroundColor { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is multiple words.
        /// </summary>
        /// <value>
        ///  True, if this instance is multiple words; otherwise, False.
        /// </value>
        public bool IsMultipleWords { get; set; }

        /// <summary>
        /// Gets or sets the surrounding words.
        /// </summary>
        /// <value>
        /// The surrounding words.
        /// </value>
        public ICollection<Word> SurroundingWords { get; private set; }
        
        #endregion

    }
}
