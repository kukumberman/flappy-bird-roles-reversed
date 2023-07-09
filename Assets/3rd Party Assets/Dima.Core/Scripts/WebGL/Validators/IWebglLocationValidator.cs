using Newtonsoft.Json.Linq;

public interface IWebglLocationValidator
{
    bool Validate(JObject jsonObject);
}
