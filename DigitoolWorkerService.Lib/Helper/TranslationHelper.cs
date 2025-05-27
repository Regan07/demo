using DigitoolService.Lib.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace DigitoolService.Lib.Helper
{
    public class TranslationHelper
    {
        public static string GetTextByTranslationKey(string translationKey, string lang, IEnumerable<Translation> translations)
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(translationKey))
            {
                lang = lang.ToLower();

                string[] keyValues = translationKey.Split('.');
                var sectionKey = keyValues[1];
                var key = keyValues[2];

                var translationObj = translations.FirstOrDefault(x => x.SectionKey == sectionKey && x.Key == key);
                if (translationObj != null)
                {
                    switch (lang)
                    {
                        case "en":
                            result = translationObj.En_Value;
                            break;
                        case "no":
                            result = translationObj.No_Value;
                            break;
                        case "po":
                            result = translationObj.Po_Value;
                            break;
                        case "sw":
                            result = translationObj.Sw_Value;
                            break;
                        default:
                            result = translationObj.No_Value;
                            break;
                    }
                }
            }

            return result;
        }
    }
}
