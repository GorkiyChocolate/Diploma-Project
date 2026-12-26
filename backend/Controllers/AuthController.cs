using backend.Extensions;
using backend.Models;
using backend.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Superpower.Model;
using System.Security.Claims;

public static class AuthController
{
	public static async Task<IResult> Register(DevInitContext db , JWTService jwt , HttpContext context , UserRegisterDTO userDTO)
	{
		userDTO.Name = userDTO.Name.Trim();
		userDTO.Email = userDTO.Email.Trim();
		userDTO.Password = userDTO.Password.Trim();

		if(string.IsNullOrWhiteSpace(userDTO.Email)) return Results.BadRequest(new {error = "your email is empty"});
		bool isEmailExist = await db.Users.AnyAsync(u => u.Email == userDTO.Email);
		if(isEmailExist) return Results.BadRequest(new {error = "email is alredy exist"});

		string password = userDTO.Password;
		string passwordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(password);

		var user = new User()
		{
			Name = userDTO.Name,
			Email = userDTO.Email,
			Password = passwordHash
		};

		db.Users.Add(user);

		try
		{
			await db.SaveChangesAsync();
		}
		catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505"})
		{
			return Results.Conflict(new {error = "This email already registred"});
		}

		var token = jwt.GenerateToken(new TokenDTO{Id = user.Id.ToString() , Name = user.Name});
		
		jwt.CreateTokenCookie(context , token);

		return Results.Ok(token);
	}

	public static async Task<IResult> Login(DevInitContext db , JWTService jwt , HttpContext context , UserLoginDTO userDTO)
	{
		string email = userDTO.Email = userDTO.Email.Trim();
		string password = userDTO.Password = userDTO.Password.Trim();
		
		var user = await db.Users
		.AsNoTracking()
		.FirstOrDefaultAsync(u => u.Email == email);

		if(user == null) return Results.BadRequest(new {error = "no account with this email"});

		if(string.IsNullOrEmpty(user.Password)) return Results.BadRequest(new {error = "login with oAuth"});

		bool isPasswordsFits = BCrypt.Net.BCrypt.EnhancedVerify(password , user.Password);
		if(!isPasswordsFits) return Results.BadRequest(new {error = "password is incorrect"});

		var token = jwt.GenerateToken(new TokenDTO{Id = user.Id.ToString() , Name = user.Name});

		jwt.CreateTokenCookie(context , token);

		return Results.Ok(token);
	}

	public static async Task<IResult> Google() =>
	Results.Challenge(
        new AuthenticationProperties { RedirectUri = "/auth/callback" },
        new[] { "Google"}); 

	public static async Task<IResult> Github() =>
	Results.Challenge(
        new AuthenticationProperties { RedirectUri = "/auth/callback" },
        new[] { "GitHub"}); 

	public static async Task<IResult> Callback(HttpContext context , JWTService jwt)
	{
		var authResults = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

		if(!authResults.Succeeded) return Results.Unauthorized();

		var userId = authResults.Principal.FindFirst("user_id")?.Value;
		var name = authResults.Principal.FindFirst(ClaimTypes.Name)?.Value;

		var token = jwt.GenerateToken(new TokenDTO{Name = name, Id = userId});

		jwt.CreateTokenCookie(context , token);

		await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

		return Results.Redirect("/");
	}

	public static IResult Logout(HttpContext context, JWTService jwt)
	{
		jwt.DeleteTokenCookie(context);
		return Results.Ok(new { message = "logged out" });
	}

}