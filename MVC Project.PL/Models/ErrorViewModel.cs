namespace MVC_Project.PL.Models
{
public class ErrorViewModel
    {

        public required string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }


}
