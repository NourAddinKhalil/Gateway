using System;
using System.Collections.Generic;
using System.Linq;

namespace EBS.GeoDirectory.Translations;

public static class GeoTranslationHelper
{
    public static void ApplyTranslations<TDto>(
        List<TDto> dtos,
        Dictionary<Guid, Dictionary<string, string>> translations,
        Func<TDto, Guid> idSelector,
        string fieldName,
        Action<TDto, string> setter)
    {
        foreach (var dto in dtos)
        {
            var id = idSelector(dto);
            if (translations.TryGetValue(id, out var entityTranslations) && 
                entityTranslations.TryGetValue(fieldName, out var translatedValue) && 
                !string.IsNullOrWhiteSpace(translatedValue))
            {
                setter(dto, translatedValue);
            }
        }
    }

    public static void ApplyTranslation<TDto>(
        TDto dto,
        List<GeoTranslation> translations,
        string currentLanguage,
        string fieldName,
        Action<TDto, string> setter)
    {
        if (dto == null) return;
        
        var translation = translations.FirstOrDefault(x => x.LanguageCode == currentLanguage && x.FieldName == fieldName);
        if (translation != null && !string.IsNullOrWhiteSpace(translation.Value))
        {
            setter(dto, translation.Value);
        }
    }
}
