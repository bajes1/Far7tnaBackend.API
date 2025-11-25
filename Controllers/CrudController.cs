//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Api.Controllers;

//[ApiController][Route("api/vendor")]
//public class VendorController:ControllerBase{
//  private readonly AppDbContext _db; public VendorController(AppDbContext db){_db=db;}
//  [HttpGet("search")]
//  public async Task<IActionResult> Search(string? query=null,int page=1,int pageSize=20){
//    var q=_db.Vendors.AsNoTracking().AsQueryable(); if(!string.IsNullOrWhiteSpace(query)) q=q.Where(x=>x.Name.Contains(query));
//    var total=await q.CountAsync(); var data=await q.OrderBy(x=>x.Name).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
//    return Ok(new{success=true,data,page,pageSize,total});
//  }
//  [HttpPost,Authorize(Roles="Admin")] public async Task<IActionResult> Create(VendorDto dto){var v=new Vendor{Name=dto.Name,Description=dto.Description,Address=dto.Address,ContactPhone=dto.ContactPhone,ContactEmail=dto.ContactEmail};_db.Vendors.Add(v);await _db.SaveChangesAsync();return Ok(new{success=true,data=v});}
//  [HttpPut("{id:guid}"),Authorize(Roles="Admin")] public async Task<IActionResult> Update(Guid id,VendorDto dto){var v=await _db.Vendors.FindAsync(id); if(v==null) return NotFound(new{message="Not found"}); v.Name=dto.Name; v.Description=dto.Description; v.Address=dto.Address; v.ContactPhone=dto.ContactPhone; v.ContactEmail=dto.ContactEmail; await _db.SaveChangesAsync(); return Ok(new{success=true,data=v});}
//  [HttpDelete("{id:guid}"),Authorize(Roles="Admin")] public async Task<IActionResult> Delete(Guid id){var v=await _db.Vendors.FindAsync(id); if(v==null) return NotFound(new{message="Not found"}); _db.Vendors.Remove(v); await _db.SaveChangesAsync(); return Ok(new{success=true,data="Deleted"});}
//}

//[ApiController][Route("api/product")]
//public class ProductController:ControllerBase{
//  private readonly AppDbContext _db; public ProductController(AppDbContext db){_db=db;}
//  [HttpGet("search")]
//  public async Task<IActionResult> Search(string? query=null,int page=1,int pageSize=20){
//    var q=_db.Products.AsNoTracking().AsQueryable(); if(!string.IsNullOrWhiteSpace(query)) q=q.Where(x=>x.Name.Contains(query));
//    var total=await q.CountAsync(); var data=await q.OrderByDescending(x=>x.CreatedAt).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
//    return Ok(new{success=true,data,page,pageSize,total});
//  }
//  [HttpPost,Authorize(Roles="Admin,Vendor")] public async Task<IActionResult> Create(ProductDto dto){var p=new Product{Name=dto.Name,Description=dto.Description,Price=dto.Price,Stock=dto.Stock,VendorId=dto.VendorId};_db.Products.Add(p);await _db.SaveChangesAsync();return Ok(new{success=true,data=p});}
//  [HttpPut("{id:guid}"),Authorize(Roles="Admin,Vendor")] public async Task<IActionResult> Update(Guid id,ProductDto dto){var p=await _db.Products.FindAsync(id); if(p==null) return NotFound(new{message="Not found"}); p.Name=dto.Name; p.Description=dto.Description; p.Price=dto.Price; p.Stock=dto.Stock; p.VendorId=dto.VendorId; await _db.SaveChangesAsync(); return Ok(new{success=true,data=p});}
//  [HttpDelete("{id:guid}"),Authorize(Roles="Admin,Vendor")] public async Task<IActionResult> Delete(Guid id){var p=await _db.Products.FindAsync(id); if(p==null) return NotFound(new{message="Not found"}); _db.Products.Remove(p); await _db.SaveChangesAsync(); return Ok(new{success=true,data="Deleted"});}
//}

//[ApiController][Route("api/service")]
//public class ServiceController:ControllerBase{
//  private readonly AppDbContext _db; public ServiceController(AppDbContext db){_db=db;}
//  [HttpGet("search")]
//  public async Task<IActionResult> Search(string? query=null,int page=1,int pageSize=20){
//    var q=_db.Services.AsNoTracking().AsQueryable(); if(!string.IsNullOrWhiteSpace(query)) q=q.Where(x=>x.Title.Contains(query));
//    var total=await q.CountAsync(); var data=await q.OrderByDescending(x=>x.CreatedAt).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
//    return Ok(new{success=true,data,page,pageSize,total});
//  }
//  [HttpPost,Authorize(Roles="Admin,Vendor")] public async Task<IActionResult> Create(ServiceDto dto){var s=new Service{Title=dto.Title,Description=dto.Description,Price=dto.Price,IsBookable=dto.IsBookable,VendorId=dto.VendorId};_db.Services.Add(s);await _db.SaveChangesAsync();return Ok(new{success=true,data=s});}
//  [HttpPut("{id:guid}"),Authorize(Roles="Admin,Vendor")] public async Task<IActionResult> Update(Guid id,ServiceDto dto){var s=await _db.Services.FindAsync(id); if(s==null) return NotFound(new{message="Not found"}); s.Title=dto.Title; s.Description=dto.Description; s.Price=dto.Price; s.IsBookable=dto.IsBookable; s.VendorId=dto.VendorId; await _db.SaveChangesAsync(); return Ok(new{success=true,data=s});}
//  [HttpDelete("{id:guid}"),Authorize(Roles="Admin,Vendor")] public async Task<IActionResult> Delete(Guid id){var s=await _db.Services.FindAsync(id); if(s==null) return NotFound(new{message="Not found"}); _db.Services.Remove(s); await _db.SaveChangesAsync(); return Ok(new{success=true,data="Deleted"});}
//}