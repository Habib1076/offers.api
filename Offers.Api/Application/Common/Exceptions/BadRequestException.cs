namespace Offers.Api.Application.Common.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message = "The request is invalid.") : base(message) { }

    }
}
