namespace Firmeza.Api.Services;

public class JwtOptions
{
    public string Issuer { get; set; } = "Firmeza";
    public string Audience { get; set; } = "Firmeza.Client";
    public string Key { get; set; } = "CAMBIAR_ESTA_CLAVE_EN_PRODUCCION_MINIMO_32_CARACTERES";
    public int ExpiresMinutes { get; set; } = 120;
}
