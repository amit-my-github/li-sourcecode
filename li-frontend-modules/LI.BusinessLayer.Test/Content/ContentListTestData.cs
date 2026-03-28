using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Suggestions test data class
    /// </summary>
    public static class ContentListTestData
    {
        #region Properties

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <value>
        /// The contents.
        /// </value>
        public static List<ContentDTO> Contents
        {
            get
            {
                return new List<ContentDTO>
                {
                    new ContentDTO { ID = 1, Description= "Test", Content1= "Text content1", Name= "Content1", SiteID= 3, CultureCode = CultureCode.EnglishUnitedStates},
                    new ContentDTO { ID = 2, Description= "Test2", Content1= "Text content2", Name= "Content2", SiteID= 3, CultureCode = CultureCode.EnglishUnitedStates},
                    new ContentDTO { ID = 3, Description= "Test3", Content1= "Text content3", Name= "Content3", SiteID= 3, CultureCode = CultureCode.EnglishUnitedStates},
                    new ContentDTO { ID = 4, Description= "Test4", Content1= "Text content4", Name= "Content4", SiteID= 3, CultureCode = CultureCode.EnglishUnitedStates},
                    new ContentDTO { ID = 5, Description= "Test5", Content1= "Text content5", Name= "Content5", SiteID= 3, CultureCode = CultureCode.EnglishUnitedStates},
                };
            }
        }

        /// <summary>
        /// Gets the empty contents.
        /// </summary>
        /// <value>
        /// The empty contents.
        /// </value>
        public static List<ContentDTO> EmptyContents
        {
            get { return null; }
        }

        #endregion
    }
}
