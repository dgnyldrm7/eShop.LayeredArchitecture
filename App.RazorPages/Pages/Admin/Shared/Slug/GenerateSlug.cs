using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace App.RazorPages.Pages.Admin.Shared.Slug
{
    public class GenerateSlug
    {
        public string SlugForProduct(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return string.Empty;

            // Türkçe karakterleri İngilizce'ye çevir
            string normalized = productName
                .ToLower(new CultureInfo("tr-TR"))
                .Replace("ç", "c")
                .Replace("ğ", "g")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ü", "u");

            // Unicode normalization (örneğin aksanlı harfler için)
            normalized = normalized.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var ch in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(ch);
                }
            }

            string slug = builder.ToString();

            // Alfasayısal karakterler ve tire dışında her şeyi kaldır
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");

            // Boşlukları tire ile değiştir
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');

            return slug;
        }
    }
}
