namespace POC.Ajax.Models.Error;

public class ErrorViewModel
{
    public string RequestId { get; init; }
    
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}