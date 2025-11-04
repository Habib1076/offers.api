namespace Offers.Api.Application.DTOs.SectionsDTOs
{
    public class GetSectionsDTO
    {
        public int Id { get; set; }
        public string SectionName { get; set; }
        public string SectionDescription { get; set; }
        //public ICollection<GetOffersDTO> Offers { get; set; } = new List<GetOffersDTO>();
        public int OffersCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
