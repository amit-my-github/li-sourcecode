using System.Collections.Generic;
using System.Text;

namespace LI.Core.Text
{
    /// <summary>
    /// A filter that replaces accented characters in the ISO Latin 1 character set (ISO-8859-1) by their unaccented equivalent
    /// </summary>
    public static class IsoLatin1AccentFilter
    {
        #region Methods
        
        /// <summary>
        /// Removes the accents.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <remarks>http://msdn.microsoft.com/en-us/library/ms537495%28v=vs.85%29.aspx</remarks>
        /// <returns>
        /// Returns string after removing accents
        /// </returns>
        public static string RemoveAccents(string input)
        {
            var builder = new StringBuilder();
            var ascii = GetAlphabetsWithAscii();
            if (!string.IsNullOrWhiteSpace(input))
            {
                for (var i = 0; i <= input.Length - 1; i++)
                {
                    if (ascii.ContainsKey(input[i]))
                    {
                        builder.Append(ascii[input[i]]);
                    }
                    else
                    {
                        builder.Append(input[i]);
                    }
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// Gets the alphabets with ASCII.
        /// </summary>
        /// <returns>
        /// Returns alphabet with ascii values
        /// </returns>
        private static Dictionary<int, string> GetAlphabetsWithAscii()
        {
            var alphabets = new Dictionary<int, string>();
            GetAsciiForA(alphabets);
            GetAsciiForE(alphabets);
            GetAsciiForI(alphabets);
            GetAsciiForO(alphabets);
            GetAsciiForU(alphabets);
            GetAsciiForY(alphabets);
            GetAsciiForOthers(alphabets);
            return alphabets;
        }

        /// <summary>
        /// Gets the ASCII for a.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForA(IDictionary<int, string> alphabets)
        {
            //192 - À 193 - Á 194 - Â 195 - Ã 196 - Ä 197 - Å 224 - à 225 - á 226 - â 227 - ã 228 - ä 229 - å
            alphabets.Add(192, "A");
            alphabets.Add(193, "A");
            alphabets.Add(194, "A");
            alphabets.Add(195, "A");
            alphabets.Add(196, "A");
            alphabets.Add(197, "A");
            alphabets.Add(224, "a");
            alphabets.Add(225, "a");
            alphabets.Add(226, "a");
            alphabets.Add(227, "a");
            alphabets.Add(228, "a");
            alphabets.Add(229, "a");
        }

        /// <summary>
        /// Gets the ASCII for e.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForE(IDictionary<int, string> alphabets)
        {
            //200 - È 201 - É 202 - Ê 203 - Ë 232 - è 233 - é 234 - ê 235 - ë
            alphabets.Add(200, "E");
            alphabets.Add(201, "E");
            alphabets.Add(202, "E");
            alphabets.Add(203, "E");
            alphabets.Add(232, "e");
            alphabets.Add(233, "e");
            alphabets.Add(234, "e");
            alphabets.Add(235, "e");
        }

        /// <summary>
        /// Gets the ASCII for i.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForI(IDictionary<int, string> alphabets)
        {
            //204 - Ì 205 - Í 206 - Î 207 - Ï 236 - ì 237 - í 238 - î 239 - ï
            alphabets.Add(204, "I");
            alphabets.Add(205, "I");
            alphabets.Add(206, "I");
            alphabets.Add(207, "I");
            alphabets.Add(236, "i");
            alphabets.Add(237, "i");
            alphabets.Add(238, "i");
            alphabets.Add(239, "i");
        }

        /// <summary>
        /// Gets the ASCII for o.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForO(IDictionary<int, string> alphabets)
        {
            //210 - Ò 211 - Ó 212 - Ô 213 - Õ 214 - Ö 216 - Ø 242 - ò 243 - ó 244 - ô 245 - õ 246 - ö 248 - ø
            alphabets.Add(210, "O");
            alphabets.Add(211, "O");
            alphabets.Add(212, "O");
            alphabets.Add(213, "O");
            alphabets.Add(214, "O");
            alphabets.Add(216, "O");
            alphabets.Add(242, "o");
            alphabets.Add(243, "o");
            alphabets.Add(244, "o");
            alphabets.Add(245, "o");
            alphabets.Add(246, "o");
            alphabets.Add(248, "o");
        }

        /// <summary>
        /// Gets the ASCII for u.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForU(IDictionary<int, string> alphabets)
        {
            //217 - Ù 218 - Ú 219 - Û 220 - Ü 249 - ù 250 - ú 251 - û 252 - ü
            alphabets.Add(217, "U");
            alphabets.Add(218, "U");
            alphabets.Add(219, "U");
            alphabets.Add(220, "U");
            alphabets.Add(249, "u");
            alphabets.Add(250, "u");
            alphabets.Add(251, "u");
            alphabets.Add(252, "u");
        }

        /// <summary>
        /// Gets the ASCII for y.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForY(IDictionary<int, string> alphabets)
        {
            //221 - Ý 376 - Ÿ 253 - ý 255 - ÿ
            alphabets.Add(221, "Y");
            alphabets.Add(376, "Y");
            alphabets.Add(253, "y");
            alphabets.Add(255, "y");
        }

        /// <summary>
        /// Gets the ASCII for others.
        /// </summary>
        /// <param name="alphabets">The alphabets.</param>
        private static void GetAsciiForOthers(IDictionary<int, string> alphabets)
        {
            alphabets.Add(198, "AE");   //198 - Æ
            alphabets.Add(199, "C");    //199 - Ç
            alphabets.Add(208, "D");    //208 - Ð
            alphabets.Add(209, "N");    //209 - Ñ
            alphabets.Add(222, "TH");   //222 - Þ
            alphabets.Add(223, "ss");   //223 - ß   
            alphabets.Add(230, "ae");   //230 - æ
            alphabets.Add(231, "c");    //231 - ç
            alphabets.Add(240, "d");    //240 - ð
            alphabets.Add(241, "n");    //241 - ñ
            alphabets.Add(254, "th");   //254 - þ
            alphabets.Add(338, "OE");   //338 - Œ
            alphabets.Add(339, "oe");   //339 - œ
        }

        #endregion
    }
}