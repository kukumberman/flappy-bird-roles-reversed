using System;
using System.Text;
using Game.Core;

public sealed class Base64SaveEncoderDecoder : ISaveEncoderDecoder
{
    private static readonly Encoding CurrentEncoding = Encoding.UTF8;

    public string Decode(string data)
    {
        return CurrentEncoding.GetString(Convert.FromBase64String(data));
    }

    public string Encode(string data)
    {
        return Convert.ToBase64String(CurrentEncoding.GetBytes(data));
    }
}
