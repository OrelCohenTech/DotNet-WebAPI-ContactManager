using MegaTec_Task.Data;
using MegaTec_Task.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MegaTec_Task.Services
{
    public class PersonService
    {
        private readonly AppDbContext _context;
        public PersonService(AppDbContext context) => _context = context;

        // מנגנון תרגום מקלדת (דרישה 27)
        private string TranslateReverseKeyboard(string input)
        {
            // שימוש במילון של מחרוזות כדי למנוע בעיות עם גרש בודד ותווים מיוחדים
            var mapping = new Dictionary<string, string> {
                {"q", "/"}, {"w", "'"}, {"e", "ק"}, {"r", "ר"}, {"t", "א"}, {"y", "ט"}, {"u", "ו"}, {"i", "ן"}, {"o", "ם"}, {"p", "פ"},
                {"a", "ש"}, {"s", "ד"}, {"d", "ג"}, {"f", "כ"}, {"g", "ע"}, {"h", "י"}, {"j", "ח"}, {"k", "ל"}, {"l", "ך"},
                {"z", "ז"}, {"x", "ס"}, {"c", "ב"}, {"v", "ה"}, {"b", "נ"}, {"n", "מ"}, {"m", "צ"}, {",", "ת"}, {".", "ץ"}
            };

            string result = "";
            foreach (var c in input.ToLower())
            {
                var key = c.ToString();
                result += mapping.ContainsKey(key) ? mapping[key] : key;
            }
            return result;
        }

        public async Task<List<Person>> GetPeopleAsync(string? query, bool? isActive)
        {
            var dbQuery = _context.People.AsQueryable();

            // סינון לפי סטטוס (דרישה 24)
            if (isActive.HasValue)
                dbQuery = dbQuery.Where(p => p.IsActive == isActive.Value);

            // חיפוש חכם (דרישה 26, 27)
            if (!string.IsNullOrEmpty(query))
            {
                string translated = TranslateReverseKeyboard(query);
                dbQuery = dbQuery.Where(p => 
                    p.FirstName.Contains(query) || p.LastName.Contains(query) ||
                    p.FirstName.Contains(translated) || p.LastName.Contains(translated));
            }

            return await dbQuery.ToListAsync();
        }

        public byte[] GeneratePdf(List<Person> people)
        {
            // הגדרת רישיון QuestPDF (חובה בגרסאות חדשות)
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Header().Text("People List").FontSize(20);
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                        foreach (var p in people) 
                        { 
                            table.Cell().Text(p.FirstName); 
                            table.Cell().Text(p.LastName); 
                            table.Cell().Text(p.Email); 
                        }
                    });
                });
            }).GeneratePdf();
        }
    }
}