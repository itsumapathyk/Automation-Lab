public static class Settings
{
    public static string BaseUrl => Environment.GetEnvironmentVariable("BASE_URL") ?? "https://www.saucedemo.com";
    public static string Browser => Environment.GetEnvironmentVariable("BROWSER") ?? "chrome";
    public static bool Headless => Environment.GetEnvironmentVariable("HEADLESS")?.Equals("true", StringComparison.OrdinalIgnoreCase) == true;
    public static string User => Environment.GetEnvironmentVariable("APP_USER") ?? "standard_user";
    public static string Password => Environment.GetEnvironmentVariable("APP_PASSWORD") ?? "secret_sauce";
}
