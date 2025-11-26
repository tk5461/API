namespace lessoon1.Dto
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string prodName { get; set; }
    }

    public class ProuducteWithCategory
    {
        public int Id { get; set; }
        public string prodName { get; set; }
        public string title { get; set; }
    }
    public class CraeteProducteDto
    {
        public int Id { get; set; }
        public string prodName { get; set; }
        public int cost { get; set; }
        public string prodDescription { get; set; }

    }
}

