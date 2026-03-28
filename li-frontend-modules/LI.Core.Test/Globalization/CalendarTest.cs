using LI.Core.Globalization;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Globalization
{
    /// <summary>
    /// Summary description for CalendarTest
    /// </summary>
    [TestClass]
    public class CalendarTest : TestBase
    {
        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion


        #region Methods 

        /// <summary>
        /// Scenario: Test case for getting the number of week in a year.
        /// Expectation: Actual should be total number of week given year 
        /// </summary>
        [TestMethod]
        public void WeekInYearTest()
        {
            const int year = 2011;
            const int expected = 53;
            var actual = Calendar.WeekInYear(year);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the number of weeks in a year.
        /// Expectation: Actual should be total number of week given year 
        /// </summary>
        [TestMethod]
        public void WeekInYearNormalYearTest()
        {
            const int year = 2013;
            const int expected = 53;
            var actual = Calendar.WeekInYear(year);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the number of weeks in leap a year.
        /// Expectation: Actual should be total number of week given leap year 
        /// </summary>
        [TestMethod]
        public void WeekInYearLeapYearTest()
        {
            const int year = 2012;
            const int expected = 54;
            var actual = Calendar.WeekInYear(year);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the Week number.
        /// Expectation: Actual should be week number from given date 
        /// </summary>
        [TestMethod]
        public void GetWeekTest()
        {
            var date = new DateTime(2013, 8, 1);
            const DayOfWeek firstDayOfWeek = DayOfWeek.Monday;
            const int expected = 31;
            var actual = Calendar.GetWeek(date, firstDayOfWeek);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the Week number.
        /// Expectation: Actual should be week number from given empty date 
        /// </summary>
        [TestMethod]
        public void GetWeekNullTest()
        {
            var date = new DateTime();
            const DayOfWeek firstDayOfWeek = DayOfWeek.Monday;
            const int expected = 1;
            var actual = Calendar.GetWeek(date, firstDayOfWeek);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the week number of the Min date.
        /// Expectation: Actual should be week number from given min date 
        /// </summary>
        [TestMethod]
        public void GetWeekOldDateTest()
        {
            var date = DateTime.MinValue;
            const DayOfWeek firstDayOfWeek = DayOfWeek.Friday;
            const int expected = 1;
            var actual = Calendar.GetWeek(date, firstDayOfWeek);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the the quarter.
        /// Expectation: Actual should be quarter from given Month number
        /// </summary>
        [TestMethod]
        public void GetQuarterTest()
        {
            const int month = 2;
            const int expected = 1;
            var actual = Calendar.GetQuarter(month);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the the quarter for zero month.
        /// Expectation: Actual should be first quarter from given zero month
        /// </summary>
        [TestMethod]
        public void GetQuarterZeroTest()
        {
            const int month = 0;
            const int expected = 1;
            var actual = Calendar.GetQuarter(month);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the the quarter for grater then 12 month.
        /// Expectation: Actual should be first quarter from given grater then 12 month
        /// </summary>
        [TestMethod]
        public void GetQuarterMaxValueTest()
        {
            const int month = 16;
            const int expected = 1;
            var actual = Calendar.GetQuarter(month);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the the quarter.
        /// Expectation: Actual should be second quarter from given month
        /// </summary>
        [TestMethod]
        public void GetQuarterSecondQuarterTest()
        {
            const int month = 4;
            const int expected = 2;
            var actual = Calendar.GetQuarter(month);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the the quarter.
        /// Expectation: Actual should be third quarter from given month
        /// </summary>
        [TestMethod]
        public void GetQuarterThirdQuarterTest()
        {
            const int month = 8;
            const int expected = 3;
            var actual = Calendar.GetQuarter(month);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test case for getting the the quarter.
        /// Expectation: Actual should be fourth quarter from given month
        /// </summary>
        [TestMethod]
        public void GetQuarterFourthQuarterTest()
        {
            const int month = 12;
            const int expected = 4;
            var actual = Calendar.GetQuarter(month);
            Assert.AreEqual(expected, actual);
        }
        #endregion
    }
}
