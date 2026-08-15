using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CicekSepeti.Helpers
{
    public static class EnumExtensions
    {
        // Enum uzerindeki [Display(Name=...)] etiketini doner; yoksa enum adini doner.
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            var display = member?.GetCustomAttribute<DisplayAttribute>();
            return display?.Name ?? value.ToString();
        }
    }
}
