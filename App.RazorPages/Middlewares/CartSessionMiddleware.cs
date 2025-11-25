namespace App.RazorPages.Middlewares
{
    public class CartSessionMiddleware
    {
        private readonly RequestDelegate _next;

        public CartSessionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Cookies.ContainsKey("Morlido_Cart_SessionID"))
            {
                var sessionId = Guid.NewGuid().ToString("N");

                context.Response.Cookies.Append("Morlido_Cart_SessionID", sessionId, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(30),
                    HttpOnly = false,
                    Secure = true,
                    SameSite = SameSiteMode.Lax
                });
            }

            await _next(context);
        }
    }

}
