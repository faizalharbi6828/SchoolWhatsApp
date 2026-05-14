using SchoolWhatsApp.Domain.Entities;
using System.Text.RegularExpressions;

namespace SchoolWhatsApp.Application.Services
{
    public class TemplateEngine
    {
        public string Render(string template, Dictionary<string, string> variables)
        {
            if (string.IsNullOrEmpty(template)) return template;
            var result = template;
            foreach (var (key, value) in variables)
            {
                result = result.Replace($"{{{key}}}", value ?? "");
            }
            return result;
        }

        public List<string> ExtractVariables(string template)
        {
            if (string.IsNullOrEmpty(template)) return new List<string>();
            var matches = Regex.Matches(template, @"\{(\w+)\}");
            return matches.Select(m => m.Groups[1].Value).Distinct().ToList();
        }
    }
}