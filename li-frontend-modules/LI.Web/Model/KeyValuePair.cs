namespace LI.Web.Model
{
    /// <summary>
    /// Class used for key value of string type. 
    /// It is used instead of Dictionary(string,string).When use knockout.js then prefered to use this class instaed of Dictionary.
    /// </summary>
    public class KeyValuePair
    {
        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        public string Key { get; set; }
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }
    }
}