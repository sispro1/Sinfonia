using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Extensions
{
    public static class StringBuilderExtension
    {
        #region AppendFormatLine

        /// <summary>
        /// Equivale a llamar AppendFormat(format, arg0).AppendLine()
        /// </summary>
        /// <param name="sb"></param>
        /// <param name="format"></param>
        /// <param name="arg0"></param>
        public static StringBuilder AppendFormatLine(this StringBuilder sb, string format, object arg0)
        {
            return sb.AppendFormat(format, arg0).AppendLine();
        }

        public static StringBuilder AppendFormatLine(this StringBuilder sb, string format, params object[] args)
        {
            return sb.AppendFormat(format, args).AppendLine();
        }

        public static StringBuilder AppendFormatLine(this StringBuilder sb, IFormatProvider provider, string format, params object[] args)
        {
            return sb.AppendFormat(provider, format, args).AppendLine();
        }

        public static StringBuilder AppendFormatLine(this StringBuilder sb, string format, object arg0, object arg1)
        {
            return sb.AppendFormat(format, arg0, arg1).AppendLine();
        }

        public static StringBuilder AppendFormatLine(this StringBuilder sb, string format, object arg0, object arg1, object arg2)
        {
            return sb.AppendFormat(format, arg0, arg1, arg2).AppendLine();
        }
        #endregion

        #region ReplaceCaseInsensitive

        public static StringBuilder ReplaceCaseInsensitive(this StringBuilder sbThis, string pattern, string replacement)
        {
            if (sbThis == null || sbThis.Length == 0 || String.IsNullOrEmpty(pattern))
            {
                return sbThis;
            }

            string original = sbThis.ToString();
            sbThis.Clear();

            int posCurrent = 0;
            int lenPattern = pattern.Length;
            int lenOriginal = original.Length;

            int idxNext = original.IndexOf(pattern, StringComparison.InvariantCultureIgnoreCase);
            while (idxNext >= 0)
            {
                sbThis.Append(original, posCurrent, idxNext - posCurrent);
                sbThis.Append(replacement);
                posCurrent = idxNext + lenPattern;
                idxNext = original.IndexOf(pattern, posCurrent, StringComparison.InvariantCultureIgnoreCase);
            }
            sbThis.Append(original, posCurrent, lenOriginal - posCurrent);
            return sbThis;
        }

        #endregion
    }
    
}
