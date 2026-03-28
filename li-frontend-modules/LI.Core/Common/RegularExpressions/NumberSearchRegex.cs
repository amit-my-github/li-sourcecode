namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Number search regex class
    /// </summary>
    public static class NumberSearchRegex
    {
        /// <summary>
        /// The ecli number
        /// </summary>
        public const string EcliNumber = @"(ECLI:([A-Za-z]+):([A-Za-z\s]+):(\d{4}):(([A-Za-z]{2}\d{4})|[a-zA-Z0-9\.]+))";

        /// <summary>
        /// The vindplaats number
        /// </summary>
        public const string VindplaatsNumber = @"([A-Za-z&]{2,})/(\d{4})/(\d{6})";

        /// <summary>
        /// The reg exp LJN number
        /// </summary>
        public const string LjnNumber = @"^([A-Za-z]{2})\d{4}?$";
    }
}
