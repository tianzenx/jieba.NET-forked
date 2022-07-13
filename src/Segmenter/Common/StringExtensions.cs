using System;
using System.Runtime.CompilerServices;


namespace JiebaNet.Segmenter.Common
{
    public static class StringExtensions
    {
#if NET3_0_OR_GREATER
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> SubstringAsSpan(this string str, int startIndex)
        {
            return str.AsSpan().Slice(startIndex);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> SubstringAsSpan(this string str, int startIndex, int length)
        {
            return str.AsSpan().Slice(startIndex, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string AsSpanSubstring(this string str, int startIndex)
        {
            return str.AsSpan().Slice(startIndex).ToString();
            //return new string(str.AsSpan().Slice(startIndex));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string AsSpanSubstring(this string str, int startIndex, int length)
        {
            return (str.AsSpan().Slice(startIndex, length)).ToString();
           // return new string(str.AsSpan().Slice(startIndex, length));
        }
#else
        public static string AsSpanSubstring(this string str, int startIndex)
        {
            return str.Substring(startIndex);
        }

        public static string AsSpanSubstring(this string str, int startIndex, int length)
        {
            return str.Substring(startIndex, length);
        }
#endif

    }

}