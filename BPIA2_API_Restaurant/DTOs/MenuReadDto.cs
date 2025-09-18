using BPIA2_API_Restaurant.Models;

namespace BPIA2_API_Restaurant.DTOs
{
    public class MenuReadDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public float PrixHT { get; set; }
        public float PrixTTC { get; set; }
        public float TauxTva { get; set; }

        public List<ArticleMenuDto> Articles { get; set; }
    }

    public class ArticleMenuDto
    {
        public int Id { get; set; }
    }

}
