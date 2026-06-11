using System;
using System.Collections.Generic;
using System.Linq;

namespace EBS.GeoDirectory.Translations;

public static class GeoTranslationHelper
{
    public static void ApplyTranslations<TDto>(
        List<TDto> dtos,
        Dictionary<Guid, string> translations,
        Func<TDto, Guid> idSelector,
        Action<TDto, string> nameSetter)
    {
        foreach (var dto in dtos)
        {
            var id = idSelector(dto);
            if (translations.TryGetValue(id, out var translatedName) && !string.IsNullOrWhiteSpace(translatedName))
            {
                nameSetter(dto, translatedName);
            }
        }
    }

    public static void ApplyTranslation<TDto>(
        TDto dto,
        List<GeoTranslation> translations,
        string currentLanguage,
        Action<TDto, string> nameSetter)
    {
        if (dto == null) return;
        
        var translation = translations.FirstOrDefault(x => x.LanguageCode == currentLanguage);
        if (translation != null && !string.IsNullOrWhiteSpace(translation.Name))
        {
            nameSetter(dto, translation.Name);
        }
    }
}
