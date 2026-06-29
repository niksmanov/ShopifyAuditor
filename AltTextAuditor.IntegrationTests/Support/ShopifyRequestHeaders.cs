namespace AltTextAuditor.IntegrationTests.Support;

public static class ShopifyRequestHeaders
{
    public const string Shop = "test-shop.myshopify.com";

    public const string AccessToken = "test-access-token";

    public static void AddTo(HttpRequestMessage request)
    {
        request.Headers.Add("X-Shopify-Shop-Domain", Shop);
        request.Headers.Add("X-Shopify-Access-Token", AccessToken);
    }
}
