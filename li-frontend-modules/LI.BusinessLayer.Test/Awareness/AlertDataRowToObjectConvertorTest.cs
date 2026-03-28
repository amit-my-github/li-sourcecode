using LI.BusinessLayer.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert data row to object convertor test class
    /// </summary>
    [TestClass]
    public class AlertDataRowToObjectConvertorTest
    {
        
        #region Methods

        /// <summary>
        /// Scenario: Method for verifying the conversion of alert info to strongly type object. 
        /// Expectation: Alert info object should not be null. 
        ///</summary>
        [TestMethod]
        public void GetAlertInformationTest()
        {
            //Act
             var alertInfo = AlertDataRowToObjectConvertor.Convert(Common.TestData.AlertInfo);

            //Assert
            Assert.AreEqual(11810,alertInfo.UserId);
            Assert.AreEqual(1,alertInfo.AlertId);
            Assert.AreEqual("groene", alertInfo.SearchInfo.SearchText);
            Assert.AreEqual("score", alertInfo.SearchInfo.SortBy);
            Assert.AreEqual(1, alertInfo.FilterQueriesItem.Count);
        }

        #endregion

    }
}