// ============================================================
// Student Community Platform — ASP.NET Core Controllers
// University of Greenwich | COMP 1682
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BCrypt.Net;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// ============================================================
// MODELS
// ============================================================

public class User
{
    public int UserId { get; set; }
    public string UniversityEmail { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "student";
    public bool IsVerified { get; set; } = false;
    public DateTime CreatedAt { get; set; }
}

public class Listing
{
    public int ListingId { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string ItemCondition { get; set; } = "";
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
}

public class Message
{
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public int ListingId { get; set; }
    public string Content { get; set; } = "";
    public bool IsRead { get; set; } = false;
    public DateTime SentAt { get; set; }
}

public class HousingPost
{
    public int PostId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Rent { get; set; }
    public string Location { get; set; } = "";
    public DateTime AvailableFrom { get; set; }
    public string Status { get; set; } = "active";
}

public class Report
{
    public int ReportId { get; set; }
    public int ReporterId { get; set; }
    public int? ListingId { get; set; }
    public int? HousingPostId { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "pending";
}

// ---- Request DTOs ----
public record RegisterRequest(string UniversityEmail, string Password, string FullName);
public record LoginRequest(string UniversityEmail, string Password);
public record CreateListingRequest(int CategoryId, string Title, string Description, decimal Price, string ItemCondition);
public record UpdateListingRequest(string Title, string Description, decimal Price, string ItemCondition, string Status);
public record SendMessageRequest(int ReceiverId, int ListingId, string Content);
public record CreateHousingRequest(string Title, string Description, decimal Rent, string Location, DateTime AvailableFrom);
public record CreateReportRequest(int? ListingId, int? HousingPostId, string Reason);


// ============================================================
// AUTH CONTROLLER
// ============================================================

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    // In a real project, inject a DbContext or repository here
    // private readonly AppDbContext _db;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    /// <summary>
    /// POST /api/auth/register
    /// Validates university email domain, hashes password, stores user.
    /// </summary>
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        // 1. Validate university email domain
        if (!req.UniversityEmail.EndsWith("@greenwich.ac.uk", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "Only University of Greenwich email addresses are allowed." });

        // 2. Validate password strength (min 8 chars)
        if (req.Password.Length < 8)
            return BadRequest(new { error = "Password must be at least 8 characters." });

        // 3. Check email not already registered (replace with real DB query)
        // var existing = _db.Users.FirstOrDefault(u => u.UniversityEmail == req.UniversityEmail);
        // if (existing != null) return Conflict(new { error = "Email already registered." });

        // 4. Hash password using bcrypt
        string hash = BCrypt.Net.BCrypt.HashPassword(req.Password, workFactor: 12);

        // 5. Generate email verification token
        string verifyToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        // 6. Save user (replace with real DB insert)
        var user = new User
        {
            UniversityEmail = req.UniversityEmail.ToLower(),
            PasswordHash = hash,
            FullName = req.FullName,
            Role = "student",
            IsVerified = false,
            CreatedAt = DateTime.UtcNow
        };
        // _db.Users.Add(user); _db.SaveChanges();

        // 7. Send verification email (replace with real email service)
        // _emailService.SendVerificationEmail(user.UniversityEmail, verifyToken);

        return Ok(new { message = "Registration successful. Please check your university email to verify your account." });
    }

    /// <summary>
    /// POST /api/auth/login
    /// Verifies credentials and returns a JWT token.
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        // 1. Fetch user from DB (replace with real DB query)
        // var user = _db.Users.FirstOrDefault(u => u.UniversityEmail == req.UniversityEmail);
        // if (user == null) return Unauthorized(new { error = "Invalid credentials." });

        // 2. Verify password hash
        // bool valid = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
        // if (!valid) return Unauthorized(new { error = "Invalid credentials." });

        // 3. Check account is verified
        // if (!user.IsVerified) return Unauthorized(new { error = "Please verify your email first." });

        // 4. Generate JWT
        var token = GenerateJwt(userId: 1, email: req.UniversityEmail, role: "student");

        return Ok(new { token, expiresIn = 3600 });
    }

    /// <summary>
    /// GET /api/auth/verify?token=...
    /// Activates the user account via email verification token.
    /// </summary>
    [HttpGet("verify")]
    public IActionResult Verify([FromQuery] string token)
    {
        // Find user by token (replace with real DB query)
        // var user = _db.Users.FirstOrDefault(u => u.VerifyToken == token);
        // if (user == null) return BadRequest(new { error = "Invalid or expired token." });
        // user.IsVerified = true;
        // user.VerifyToken = null;
        // _db.SaveChanges();

        return Ok(new { message = "Email verified. You can now log in." });
    }

    // ---- Helper: build JWT ----
    private string GenerateJwt(int userId, string email, string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "replace-with-secure-key-in-appsettings"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        };
        var token = new JwtSecurityToken(
            issuer: "StudentPlatform",
            audience: "StudentPlatformUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}


// ============================================================
// LISTINGS CONTROLLER
// ============================================================

[ApiController]
[Route("api/listings")]
public class ListingController : ControllerBase
{
    /// <summary>
    /// GET /api/listings
    /// Returns all active listings. Supports optional query filters:
    ///   ?category=1 &minPrice=10 &maxPrice=100 &condition=good &search=textbook
    /// </summary>
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? condition,
        [FromQuery] string? search)
    {
        // Replace with real DB query using EF Core:
        // var query = _db.Listings.Where(l => l.Status == "active");
        // if (category.HasValue)   query = query.Where(l => l.CategoryId == category.Value);
        // if (minPrice.HasValue)   query = query.Where(l => l.Price >= minPrice.Value);
        // if (maxPrice.HasValue)   query = query.Where(l => l.Price <= maxPrice.Value);
        // if (!string.IsNullOrEmpty(condition)) query = query.Where(l => l.ItemCondition == condition);
        // if (!string.IsNullOrEmpty(search))    query = query.Where(l => l.Title.Contains(search));
        // return Ok(query.ToList());

        return Ok(new { message = "Returns filtered listings from DB." });
    }

    /// <summary>
    /// GET /api/listings/{id}
    /// Returns a single listing by ID.
    /// </summary>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        // var listing = _db.Listings.Include(l => l.Images).FirstOrDefault(l => l.ListingId == id);
        // if (listing == null) return NotFound(new { error = "Listing not found." });
        // return Ok(listing);

        return Ok(new { listingId = id, message = "Returns listing detail from DB." });
    }

    /// <summary>
    /// POST /api/listings
    /// Creates a new listing. Requires authentication.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "student,admin")]
    public IActionResult Create([FromBody] CreateListingRequest req)
    {
        // Server-side validation
        if (string.IsNullOrWhiteSpace(req.Title) || req.Title.Length > 200)
            return BadRequest(new { error = "Title must be between 1 and 200 characters." });

        if (req.Price < 0)
            return BadRequest(new { error = "Price cannot be negative." });

        // Get logged-in user ID from JWT claims
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var listing = new Listing
        {
            UserId = userId,
            CategoryId = req.CategoryId,
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            Price = req.Price,
            ItemCondition = req.ItemCondition,
            Status = "active",
            CreatedAt = DateTime.UtcNow
        };
        // _db.Listings.Add(listing); _db.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = listing.ListingId }, listing);
    }

    /// <summary>
    /// PUT /api/listings/{id}
    /// Updates a listing. Only the owner may edit.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "student,admin")]
    public IActionResult Update(int id, [FromBody] UpdateListingRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // var listing = _db.Listings.FirstOrDefault(l => l.ListingId == id);
        // if (listing == null)         return NotFound();
        // if (listing.UserId != userId) return Forbid(); // only owner can edit

        // listing.Title         = req.Title.Trim();
        // listing.Description   = req.Description.Trim();
        // listing.Price         = req.Price;
        // listing.ItemCondition = req.ItemCondition;
        // listing.Status        = req.Status;
        // _db.SaveChanges();

        return Ok(new { message = "Listing updated." });
    }

    /// <summary>
    /// DELETE /api/listings/{id}
    /// Soft-deletes (marks as 'removed') a listing. Owner or admin only.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "student,admin")]
    public IActionResult Delete(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        // var listing = _db.Listings.FirstOrDefault(l => l.ListingId == id);
        // if (listing == null) return NotFound();
        // if (listing.UserId != userId && userRole != "admin") return Forbid();

        // listing.Status = "removed"; // soft delete
        // _db.SaveChanges();

        return Ok(new { message = "Listing removed." });
    }
}


// ============================================================
// MESSAGES CONTROLLER
// ============================================================

[ApiController]
[Route("api/messages")]
[Authorize]
public class MessageController : ControllerBase
{
    /// <summary>
    /// GET /api/messages/inbox
    /// Returns all messages received by the logged-in user.
    /// </summary>
    [HttpGet("inbox")]
    public IActionResult Inbox()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        // var messages = _db.Messages.Where(m => m.ReceiverId == userId).OrderByDescending(m => m.SentAt).ToList();
        return Ok(new { message = "Returns inbox messages for user " + userId });
    }

    /// <summary>
    /// POST /api/messages
    /// Sends a message about a specific listing.
    /// </summary>
    [HttpPost]
    public IActionResult Send([FromBody] SendMessageRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Content))
            return BadRequest(new { error = "Message content cannot be empty." });

        var senderId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (senderId == req.ReceiverId)
            return BadRequest(new { error = "You cannot message yourself." });

        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = req.ReceiverId,
            ListingId = req.ListingId,
            Content = req.Content.Trim(),
            IsRead = false,
            SentAt = DateTime.UtcNow
        };
        // _db.Messages.Add(message); _db.SaveChanges();

        return Ok(new { message = "Message sent." });
    }

    /// <summary>
    /// PUT /api/messages/{id}/read
    /// Marks a message as read.
    /// </summary>
    [HttpPut("{id}/read")]
    public IActionResult MarkRead(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        // var msg = _db.Messages.FirstOrDefault(m => m.MessageId == id && m.ReceiverId == userId);
        // if (msg == null) return NotFound();
        // msg.IsRead = true; _db.SaveChanges();
        return Ok(new { message = "Message marked as read." });
    }
}


// ============================================================
// HOUSING CONTROLLER
// ============================================================

[ApiController]
[Route("api/housing")]
public class HousingController : ControllerBase
{
    /// <summary>
    /// GET /api/housing
    /// Returns all active housing posts. Supports ?minRent= &maxRent= &location=
    /// </summary>
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] decimal? minRent,
        [FromQuery] decimal? maxRent,
        [FromQuery] string? location)
    {
        // var query = _db.HousingPosts.Where(h => h.Status == "active");
        // if (minRent.HasValue)              query = query.Where(h => h.Rent >= minRent.Value);
        // if (maxRent.HasValue)              query = query.Where(h => h.Rent <= maxRent.Value);
        // if (!string.IsNullOrEmpty(location)) query = query.Where(h => h.Location.Contains(location));
        return Ok(new { message = "Returns all active housing posts." });
    }

    /// <summary>
    /// POST /api/housing
    /// Creates a housing post. Requires authentication.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "student,admin")]
    public IActionResult Create([FromBody] CreateHousingRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return BadRequest(new { error = "Title is required." });

        if (req.Rent < 0)
            return BadRequest(new { error = "Rent cannot be negative." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var post = new HousingPost
        {
            UserId = userId,
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            Rent = req.Rent,
            Location = req.Location.Trim(),
            AvailableFrom = req.AvailableFrom,
            Status = "active",
        };
        // _db.HousingPosts.Add(post); _db.SaveChanges();

        return Ok(new { message = "Housing post created." });
    }
}


// ============================================================
// REPORTS CONTROLLER
// ============================================================

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportController : ControllerBase
{
    /// <summary>
    /// POST /api/reports
    /// Submits a report on a listing or housing post.
    /// </summary>
    [HttpPost]
    public IActionResult Submit([FromBody] CreateReportRequest req)
    {
        if (req.ListingId == null && req.HousingPostId == null)
            return BadRequest(new { error = "Must report either a listing or a housing post." });

        if (string.IsNullOrWhiteSpace(req.Reason))
            return BadRequest(new { error = "Reason is required." });

        var reporterId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var report = new Report
        {
            ReporterId = reporterId,
            ListingId = req.ListingId,
            HousingPostId = req.HousingPostId,
            Reason = req.Reason.Trim(),
            Status = "pending"
        };
        // _db.Reports.Add(report); _db.SaveChanges();

        return Ok(new { message = "Report submitted. Our moderation team will review it." });
    }
}


// ============================================================
// ADMIN CONTROLLER
// ============================================================

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    /// <summary>
    /// GET /api/admin/reports
    /// Returns all pending reports for admin review.
    /// </summary>
    [HttpGet("reports")]
    public IActionResult GetReports([FromQuery] string status = "pending")
    {
        // var reports = _db.Reports.Where(r => r.Status == status).ToList();
        return Ok(new { message = "Returns all reports with status: " + status });
    }

    /// <summary>
    /// PUT /api/admin/listings/{id}/hide
    /// Admin hides (removes) a listing.
    /// </summary>
    [HttpPut("listings/{id}/hide")]
    public IActionResult HideListing(int id)
    {
        // var listing = _db.Listings.FirstOrDefault(l => l.ListingId == id);
        // if (listing == null) return NotFound();
        // listing.Status = "removed"; _db.SaveChanges();
        return Ok(new { message = $"Listing {id} has been removed by admin." });
    }

    /// <summary>
    /// PUT /api/admin/reports/{id}/resolve
    /// Marks a report as resolved.
    /// </summary>
    [HttpPut("reports/{id}/resolve")]
    public IActionResult ResolveReport(int id)
    {
        // var report = _db.Reports.FirstOrDefault(r => r.ReportId == id);
        // if (report == null) return NotFound();
        // report.Status = "resolved"; _db.SaveChanges();
        return Ok(new { message = $"Report {id} marked as resolved." });
    }

    /// <summary>
    /// GET /api/admin/users
    /// Returns all registered users.
    /// </summary>
    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        // return Ok(_db.Users.Select(u => new { u.UserId, u.FullName, u.UniversityEmail, u.Role, u.IsVerified }).ToList());
        return Ok(new { message = "Returns all users." });
    }
}

