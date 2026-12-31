namespace SampleLibPhoneNumber.WebApi;

public class PhoneValidateResponse
{
    public string E164 { get; set; } = default!;
    public string International { get; set; } = default!;
    public string National { get; set; } = default!;
    public string RFC3966 { get; set; } = default!;
}
