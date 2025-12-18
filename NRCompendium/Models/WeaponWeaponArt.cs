using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NRCompendium.Models
{
    public class WeaponWeaponArt
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Weapon")]
        public int WeaponId { get; set; }
        public Weapon? Weapon { get; set; }

        [ForeignKey("WeaponArt")]
        public int WeaponArtId { get; set; }
        public WeaponArt? WeaponArt { get; set; }
    }
}