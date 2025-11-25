using System.Security.Cryptography; using System.Text;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers;
[ApiController][Route("api/dev/seed")]
public class DevSeedController:ControllerBase{
  private readonly AppDbContext _db; public DevSeedController(AppDbContext db){_db=db;}
  [HttpPost] public async Task<IActionResult> Seed(){
    var env=Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")??"Production";
    if(env.Equals("Production",StringComparison.OrdinalIgnoreCase)) return Forbid("Seeding disabled in Production.");
    var adminEmail="admin@far7tna.dev";
    if(!await _db.Users.AnyAsync(u=>u.Email==adminEmail)){
      using var sha=SHA256.Create(); var pwd=Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes("Admin@123")));
      _db.Users.Add(new User{FullName="Admin",Email=adminEmail,Phone="0000000000",PasswordHash=pwd,Role="Admin"});
    }
    var vendor=await _db.Vendors.FirstOrDefaultAsync();
    if(vendor==null){ vendor=new Vendor{Name="Demo Vendor",Description="Seeded vendor"}; _db.Vendors.Add(vendor); await _db.SaveChangesAsync(); }
    if(!await _db.Services.AnyAsync()){ _db.Services.Add(new Service{Title="Demo Service",Description="Test",Price=50,IsBookable=true,VendorId=vendor.Id}); }
    if(!await _db.Products.AnyAsync()){ _db.Products.Add(new Product{Name="Demo Product",Description="Test",Price=25,Stock=10,VendorId=vendor.Id}); }
    await _db.SaveChangesAsync();
    return Ok(new{success=true,data="Seeded (admin@far7tna.dev / Admin@123)"});
  }
}