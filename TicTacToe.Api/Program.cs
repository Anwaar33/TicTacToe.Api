using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TicTacToe.Api.Hubs;
using TicTacToe.Api.Middleware;
using TicTacToe.Application.Interfaces.Repositories;
using TicTacToe.Application.Interfaces.Services;
using TicTacToe.Application.Services;
using TicTacToe.Infrastructure.Data;
using TicTacToe.Infrastructure.Repositories;
using TicTacToe.Infrastructure.Services;
using Microsoft.OpenApi.Models;



namespace TicTacToe.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // ---------- Database (EF Core) ----------
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


            // ---------- Dependency Injection: bind interfaces to implementations ----------
            builder.Services.AddScoped<IGameRepository, GameRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IGameService, GameService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ITokenService, TokenService>();

            // ---------- Controllers + SignalR ----------
            builder.Services.AddControllers();
            builder.Services.AddSignalR();

            // ---------- Global exception handling ----------
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();



            // ---------- JWT Authentication ----------
            var jwt = builder.Configuration.GetSection("JwtSettings");
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    // Rules for validating an incoming token
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwt["Issuer"],
                        ValidAudience = jwt["Audience"],
                        IssuerSigningKey = signingKey
                    };

                    // SignalR can't send headers, so read the token from the query string
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/gamehub"))
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });

            builder.Services.AddAuthorization();


            // ---------- CORS: allow the Angular app to call this API ----------
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AngularApp", policy =>
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials()); // required for SignalR
            });





            // ---------- Swagger (API testing UI) with a JWT "Authorize" button ----------

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options => 
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Paste your JWT token here"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {

                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }


                        },
                        Array.Empty<string>()
                    }
                
                });
    

            });
            var app = builder.Build();

            // ---------- Middleware pipeline (ORDER MATTERS) ----------
            app.UseExceptionHandler(); // catch errors first

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AngularApp");

            app.UseAuthentication(); // who are you? (checks the token)
            app.UseAuthorization();  // are you allowed?

            app.MapControllers();
            app.MapHub<GameHub>("/gamehub"); // real-time endpoint

            app.Run();
        }
    }
}
