using System.Globalization;
using Verity.Data;

namespace Verity.UI
{
    internal static class VerityDisplay
    {
        public static string NameWithLevel(VerityDefinition definition, int level)
        {
            return level > 1
                ? definition.DisplayName + " ур. " + level
                : definition.DisplayName;
        }

        public static string Stats(int hp, int maxHp, int attack, float attackInterval)
        {
            return "HP " + hp + "/" + maxHp
                   + " | ATK " + attack
                   + " | " + attackInterval.ToString("0.0", CultureInfo.InvariantCulture) + "s";
        }

        public static string AppendLine(string text, string line)
        {
            return string.IsNullOrEmpty(text) ? line : text + "\n" + line;
        }

        public static string AffixLine(VerityAffix affix)
        {
            return DetailLine("Аффикс", affix.DisplayName, affix.Description);
        }

        public static string StatusLine(StatusEffect status)
        {
            return DetailLine("Статус", status.DisplayName, status.Description);
        }

        private static string DetailLine(string label, string name, string description)
        {
            string line = label + ": " + name;
            if (!string.IsNullOrWhiteSpace(description))
            {
                line += " — " + description;
            }

            return line;
        }
    }
}
