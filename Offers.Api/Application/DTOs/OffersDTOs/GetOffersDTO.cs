namespace Offers.Api.Application.DTOs
{
    public class GetOffersDTO
    {
        public int Id { get; set; }
        public string OfferName { get; set; }
        public string OfferDescription { get; set; }
        public string SectionName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
