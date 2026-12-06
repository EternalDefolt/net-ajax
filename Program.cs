using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Minimal authentication: Cookie scheme only
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".Auth";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/forbidden";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Minimal endpoints
app.MapGet("/login", () => Results.Redirect("/"));
app.MapPost("/login", (HttpContext ctx) => {
    // Здесь должна быть проверка логина/пароля
    return Results.SignIn(new ClaimsPrincipal(new ClaimsIdentity(
        new[] { new Claim(ClaimTypes.Name, "user") },
        CookieAuthenticationDefaults.AuthenticationScheme)));
});

app.MapPost("/logout", (HttpContext ctx) => {
    return Results.SignOut(CookieAuthenticationDefaults.AuthenticationScheme);
});

app.MapGet("/me", (HttpContext ctx) =>
    ctx.User.Identity?.IsAuthenticated == true
        ? Results.Ok(new { name = ctx.User.Identity.Name })
        : Results.Unauthorized());

app.MapGet("/admin", () => "admin area")
    .RequireAuthorization();

app.Run();