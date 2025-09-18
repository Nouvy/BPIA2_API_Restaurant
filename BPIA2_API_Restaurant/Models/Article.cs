using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BPIA2_API_Restaurant.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public float PrixHT { get; set; }
        public float PrixTTC { get; set; }
        public float TauxTva { get; set; }

        [JsonIgnore]
        public List<Menu> Menus { get; set; } = new List<Menu>();

        [JsonIgnore]
        public List<Commande> Commandes { get; set; } = new List<Commande>();
    }
}
