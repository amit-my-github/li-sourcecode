using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage bronnen dto class
    /// </summary>
    /// <seealso cref="HomepageBronnen" />
    [Serializable]
    public class HomepageBronnenDTO : HomepageBronnen
    {
        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }
    }
}
