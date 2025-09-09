using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwUtil
{
    public static class SwMath
    {
        /// <summary>
        /// 16진수 -> 10진수
        /// </summary>
        /// <param name="sSrc">16진수</param>
        /// <returns>Int32</returns>
        public static int ToDec(string sSrc)
        {
            return Convert.ToInt32(sSrc, 16);
        }

        /// <summary>
        /// 16진수 -> 10진수
        /// </summary>
        /// <param name="sSrc">16진수</param>
        /// <returns>Int64</returns>
        public static long ToLong(string sSrc)
        {
            return Convert.ToInt64(sSrc, 16);
        }

        /// <summary>
        /// 소수점 제거 함수
        /// </summary>
        /// <param name="dSrc"></param>
        /// <param name="iIdx"></param>
        /// <returns></returns>
        public static double Truncate(double dSrc, int iIdx)
        {
            double dRet;
            dRet = dSrc * Math.Pow(10.0, iIdx);
            dRet = Math.Truncate(dRet);
            dRet = dRet / Math.Pow(10.0, iIdx);
            return dRet;
        }

        public static int ToInt(bool src)
        {
            return Convert.ToInt32(src);
        }

        public static int ToInt(string src, int def = 0)
        {
            int ret = def;
            return (int.TryParse(src, out ret)) ? ret : def;
        }

        public static float ToFloat(string src)
        {
            float ret = 0f;
            return (float.TryParse(src, out ret)) ? ret : 0f;
        }

        public static double ToDouble(string src)
        {
            double ret = 0f;
            return (double.TryParse(src, out ret)) ? ret : 0.0;
        }

        /// <summary>
        /// double 형 데이터 덧셈, 기본으로 소수점 5자리에서 반올림
        /// </summary>
        /// <param name="val1">값 1</param>
        /// <param name="val2">값 2</param>
        /// <param name="digits">반올림 소수점</param>
        /// <returns>결과</returns>
        public static double Add(double val1, double val2, int digits = 5)
        {
            return Math.Round(val1 + val2, digits, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// double 형 데이터 뺄셈, 기본으로 소수점 5자리에서 반올림
        /// </summary>
        /// <param name="val1">값 1</param>
        /// <param name="val2">값 2</param>
        /// <param name="digits">반올림 소수점</param>
        /// <returns>결과</returns>
        public static double Sub(double val1, double val2, int digits = 5)
        {
            return Math.Round(val1 - val2, digits, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// double 형 데이터 곱셈, 기본으로 소수점 5자리에서 반올림
        /// </summary>
        /// <param name="val1">값 1</param>
        /// <param name="val2">값 2</param>
        /// <param name="digits">반올림 소수점</param>
        /// <returns>결과</returns>
        public static double Mul(double val1, double val2, int digits = 5)
        {
            return Math.Round(val1 * val2, digits, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// double 형 데이터 나눗셈(값 1 / 값 2), 기본으로 소수점 5자리에서 반올림
        /// </summary>
        /// <param name="val1">값 1</param>
        /// <param name="val2">값 2</param>
        /// <param name="remainder">나머지</param>
        /// <param name="digits">반올림 소수점</param>
        /// <returns>몫</returns>
        public static double Div(double val1, double val2, out double remainder, int digits = 5)
        {
            double quotient = Math.Round(val1 / val2, digits, MidpointRounding.AwayFromZero);
            remainder = Math.Round(val1 % val2, digits, MidpointRounding.AwayFromZero);
            return quotient;
        }

        /// <summary>
        /// double 형 데이터 나눗셈(값 1 / 값 2), 기본으로 소수점 5자리에서 반올림
        /// </summary>
        /// <param name="val1">값 1</param>
        /// <param name="val2">값 2</param>
        /// <param name="digits">반올림 소수점</param>
        /// <returns>몫</returns>
        public static double Div(double val1, double val2, int digits = 5)
        {
            return Math.Round(val1 / val2, digits, MidpointRounding.AwayFromZero);
        }
    }
}
