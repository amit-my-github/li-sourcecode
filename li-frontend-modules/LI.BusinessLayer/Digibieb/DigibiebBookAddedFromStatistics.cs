using System.Collections.Generic;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb book added from statistics class
    /// </summary>
    public class DigibiebBookAddedFromStatistics
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookAddedFromStatistics"/> class.
        /// </summary>
        public DigibiebBookAddedFromStatistics()
        {
            AllInBooksFromAccessRight = new List<int>();
            CollectionAccess = new List<int>();
            AnnualPackageBooksFromAccessRight = new List<int>();
            BooksPurchasedFromAccessRight = new List<int>();
            BooksPurchasedFromShop = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// All in books from access right
        /// </summary>
        public ICollection<int> AllInBooksFromAccessRight { get; private set; }

        /// <summary>
        /// The collection access
        /// </summary>
        public ICollection<int> CollectionAccess { get; private set; }

        /// <summary>
        /// The annual package books from access right
        /// </summary>
        public ICollection<int> AnnualPackageBooksFromAccessRight { get; private set; }

        /// <summary>
        /// The books purchased from access right
        /// </summary>
        public ICollection<int> BooksPurchasedFromAccessRight { get; private set; }

        /// <summary>
        /// The books purchased from shop
        /// </summary>
        public ICollection<int> BooksPurchasedFromShop { get; private set; }

        #endregion
    }
}
