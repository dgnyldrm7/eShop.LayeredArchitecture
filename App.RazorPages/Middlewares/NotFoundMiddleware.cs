namespace App.RazorPages.Middlewares
{
    public class NotFoundMiddleware
    {
        private readonly RequestDelegate _next;

        public NotFoundMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            if (context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                context.Response.ContentType = "text/html";

                await context.Response.WriteAsync(@"
                <html lang=""tr"">
                <head>
                    <meta charset=""UTF-8"" />
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
                    <title>Sayfa Bulunamadı - Morlido</title>
                    <style>
                        body {
                            margin: 0;
                            font-family: 'Segoe UI', Arial, sans-serif;
                            background-color: #fff;
                            color: #333;
                            display: flex;
                            justify-content: center;
                            align-items: center;
                            height: 100vh;
                        }
                        .container {
                            text-align: center;
                            max-width: 600px;
                            padding: 20px;
                        }
                        .image {
                            margin-bottom: 20px;
                        }
                        .image img {
                            max-width: 280px;
                            width: 100%;
                        }
                        h1 {
                            font-size: 64px;
                            margin: 0;
                            font-weight: 700;
                            color: #FF6000; /* Trendyol turuncusu */
                        }
                        p {
                            font-size: 18px;
                            margin: 16px 0 32px;
                            color: #666;
                        }
                        a {
                            display: inline-block;
                            background-color: #FF6000;
                            color: #fff;
                            padding: 14px 28px;
                            border-radius: 8px;
                            font-size: 16px;
                            font-weight: 600;
                            text-decoration: none;
                            transition: background 0.3s ease;
                        }
                        a:hover {
                            background-color: #e04e00;
                        }
                    </style>
                </head>
                <body>
                    <div class=""container"">
                        <div class=""image"">
                            <img src=""https://morlido.com/siteimage/morlido-logotype-gold@4x.png"" alt=""404 Not Found"" />
                        </div>
                        <h1>- 404 -</h1>
                        <br/>
                        <h2>Sanırım yanlış bir arama yaptınız,</h2>
                        <p>Aradığınız sayfa bulunamadı.<br/>Ama binlerce ürün sizi bekliyor! 🛍️</p>
                        <a href=""/"">Ana Sayfaya Dön</a>
                    </div>
                </body>
                </html>");
            }
        }
    }
}
