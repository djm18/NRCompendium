using System.ComponentModel.DataAnnotations;

namespace NRCompendium.Models
{
    public class Weapon
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? ImagePath { get; set; }

        public int StatusBuildup { get; set; }
        public int WeaponCategory { get; set; }
        public int PhysicalSplit {get; set;}
        public int FireSplit {get; set;}
        public int MagicSplit {get; set;}
        public int HolySplit {get; set;}
        public int LightningSplit {get; set;}


    }
}