namespace Offers.Api.Application.DTOs.SectionsDTOs
{
    public class SectionRequestDTO
    {
        public string SectionName { get; set; }
        public string SectionDescription { get; set; }
        public bool IsValid()
        {
            if (string.IsNullOrEmpty(SectionName))
            {
                return false;
            }
            if (string.IsNullOrEmpty(SectionDescription))
            {
                return false;
            }
            return true;
        }
    }
}
