namespace Offers.Api.Application.DTOs.SectionsDTOs
{
    public class SectionResponseDTO
    {
        public int Id { get; set; }
        public string SectionName { get; set; }
        public string SectionDescription { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
