namespace Talabat.APIs.Errors
{
    public class APIValidationResponse:APIResponse
    {
        public IEnumerable<string> Errors { get; set; }

        public APIValidationResponse()
        {
            Errors = [];
        }
    }
}
