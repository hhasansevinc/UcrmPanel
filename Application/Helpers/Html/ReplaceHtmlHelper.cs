using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helpers.Html
{
    public static class ReplaceHtmlHelper
    {
        /// <summary>
        /// HTML içeriğinde {{key}} formatındaki placeholder'ları verilen dictionary ile değiştirir.
        /// </summary>
        /// <param name="htmlTemplate">HTML string template</param>
        /// <param name="replacements">Değiştirilecek anahtar-değer çiftleri</param>
        /// <returns>Replacements uygulanmış HTML string</returns>
        public static string ReplacePlaceholders(string htmlTemplate, Dictionary<string, string> replacements)
        {
            if (string.IsNullOrEmpty(htmlTemplate) || replacements == null || replacements.Count == 0)
                return htmlTemplate;

            var sb = new StringBuilder(htmlTemplate);

            foreach (var kvp in replacements)
            {
                // Placeholder formatı: {{key}}
                sb.Replace($"{{{{{kvp.Key}}}}}", kvp.Value ?? string.Empty);
            }

            return sb.ToString();
        }
        /// <summary>
        /// List'teki nesneleri, verilen property isimlerine göre HTML tablosu satırları olarak oluşturur.
        /// Satır formatını, kolonları ve sıralamayı propertyNames ile belirleyebilirsin.
        /// </summary>
        /// <typeparam name="T">Model tipi</typeparam>
        /// <param name="items">Veri listesi</param>
        /// <param name="propertyNames">Modeldeki property isimleri, sıralı</param>
        /// <param name="formatters">Opsiyonel. Property adına göre değer formatlama fonksiyonu</param>
        /// <returns>Oluşturulan HTML satırları</returns>
        public static string GenerateTableRows<T>(IEnumerable<T> items, IEnumerable<string> propertyNames, Dictionary<string, Func<object, string>>? formatters = null)
        {
            if (items == null || !items.Any() || propertyNames == null)
                return string.Empty;

            var sb = new StringBuilder();

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                 .Where(p => propertyNames.Contains(p.Name))
                                 .ToDictionary(p => p.Name, p => p);

            foreach (var item in items)
            {
                sb.AppendLine("<tr>");
                foreach (var propName in propertyNames)
                {
                    if (!props.TryGetValue(propName, out var prop))
                    {
                        sb.AppendLine("<td></td>");
                        continue;
                    }

                    var value = prop.GetValue(item, null);

                    string text = string.Empty;
                    if (formatters != null && formatters.TryGetValue(propName, out var formatter))
                    {
                        text = formatter(value);
                    }
                    else
                    {
                        text = value?.ToString() ?? string.Empty;
                    }

                    sb.AppendLine($"<td>{text}</td>");
                }
                sb.AppendLine("</tr>");
            }

            return sb.ToString();
        }
    }
}
