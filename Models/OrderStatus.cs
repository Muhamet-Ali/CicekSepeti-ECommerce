using System.ComponentModel.DataAnnotations;

namespace CicekSepeti.Models
{
    public enum OrderStatus
    {
        [Display(Name = "Beklemede")]
        Beklemede,

        [Display(Name = "Hazirlaniyor")]
        Hazirlaniyor,

        [Display(Name = "Kargoda")]
        Kargoda,

        [Display(Name = "Teslim Edildi")]
        TeslimEdildi,

        [Display(Name = "Iptal")]
        Iptal
    }
}
