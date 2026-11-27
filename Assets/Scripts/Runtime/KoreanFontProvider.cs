using UnityEngine;

namespace OfficeWorker.Runtime
{
    public static class KoreanFontProvider
    {
        private static Font cachedFont;

        public static Font GetFont()
        {
            if (cachedFont != null)
            {
                return cachedFont;
            }

            // shortcut: OS dynamic font for Hangul prototype; upgrade to bundled NotoSansKR TMP SDF atlas during art polish
            string[] candidates =
            {
                "Malgun Gothic",
                "Noto Sans CJK KR",
                "Noto Sans KR",
                "NanumGothic",
                "Apple SD Gothic Neo",
                "SamsungKorean",
                "Droid Sans Fallback",
                "Arial"
            };

            cachedFont = Font.CreateDynamicFontFromOSFont(candidates, 28);
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return cachedFont;
        }
    }
}
