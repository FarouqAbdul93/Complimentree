namespace Complimentree.Models
{
    public class Tree
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Species { get; set; }
        public string? Size { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<Compliment> Compliments { get; set; } = new List<Compliment>();
    }
}
