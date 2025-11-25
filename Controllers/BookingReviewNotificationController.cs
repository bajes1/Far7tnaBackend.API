//using System.Security.Claims;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Far7tnaBackend.Infrastructure.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Api.Controllers;

//[ApiController][Route("api/booking")]
//public class BookingController:ControllerBase{
//  private readonly AppDbContext _db; private readonly INotificationSender _notify;
//  public BookingController(AppDbContext db, INotificationSender notify){_db=db;_notify=notify;}
//  [HttpPost,Authorize(Roles="Customer")] public async Task<IActionResult> Create(BookingCreateDto dto){
//    var me=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
//    var svc=await _db.Services.FindAsync(dto.ServiceId); if(svc==null) return NotFound(new{message="Service not found"});
//    var b=new Booking{ServiceId=svc.Id,VendorId=svc.VendorId,CustomerId=me,DateUtc=dto.DateUtc,Notes=dto.Notes}; _db.Bookings.Add(b); await _db.SaveChangesAsync();
//    var vendor=await _db.Users.FirstOrDefaultAsync(u=>u.Role=="Vendor"); if(vendor!=null) await _notify.SendAsync(vendor.Id,"New booking",$"Service booking on {dto.DateUtc:u}");
//    return Ok(new{success=true,data=b});
//  }
//  [HttpGet("my"),Authorize(Roles="Customer")] public async Task<IActionResult> My(int page=1,int pageSize=50){
//    var me=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
//    var q=_db.Bookings.AsNoTracking().Where(x=>x.CustomerId==me).OrderByDescending(x=>x.CreatedAt);
//    var total=await q.CountAsync(); var data=await q.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
//    return Ok(new{success=true,data,page,pageSize,total});
//  }
//  [HttpPut("{id:guid}/status"),Authorize(Roles="Vendor,Admin")] public async Task<IActionResult> UpdateStatus(Guid id,BookingUpdateStatusDto dto){
//    var b=await _db.Bookings.FindAsync(id); if(b==null) return NotFound(new{message="Not found"});
//    b.Status=dto.Status; await _db.SaveChangesAsync(); await _notify.SendAsync(b.CustomerId,"Booking update",$"Status changed to {dto.Status}");
//    return Ok(new{success=true,data="OK"});
//  }
//}

//[ApiController][Route("api/review")]
//public class ReviewController:ControllerBase{
//  private readonly AppDbContext _db; public ReviewController(AppDbContext db){_db=db;}
//  [HttpPost,Authorize] public async Task<IActionResult> Create(ReviewCreateDto dto){
//    var me=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
//    var r=new Review{TargetType=dto.TargetType,TargetId=dto.TargetId,Rating=dto.Rating,Comment=dto.Comment,UserId=me};
//    _db.Reviews.Add(r); await _db.SaveChangesAsync(); return Ok(new{success=true,data=r});
//  }
//  [HttpGet("for")] public async Task<IActionResult> For(string targetType, System.Guid targetId, int page=1, int pageSize=20){
//    var q=_db.Reviews.AsNoTracking().Where(x=>x.TargetType==targetType && x.TargetId==targetId).OrderByDescending(x=>x.CreatedAt);
//    var total=await q.CountAsync(); var data=await q.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
//    return Ok(new{success=true,data,page,pageSize,total});
//  }
//  [HttpGet("summary")] public async Task<IActionResult> Summary(string targetType, System.Guid targetId){
//    var q=_db.Reviews.AsNoTracking().Where(x=>x.TargetType==targetType && x.TargetId==targetId);
//    var total=await q.CountAsync(); if(total==0) return Ok(new{success=true,data=new{avg=0,total=0,bars=new System.Collections.Generic.Dictionary<int,int>()}});
//    var avg=await q.AverageAsync(x=>x.Rating); var bars=await q.GroupBy(x=>x.Rating).Select(g=>new{k=g.Key,v=g.Count()}).ToDictionaryAsync(x=>x.k,x=>x.v);
//    return Ok(new{success=true,data=new{avg,total,bars}});
//  }
//}

//[ApiController][Route("api/notification")][Authorize]
//public class NotificationController:ControllerBase{
//  private readonly AppDbContext _db; public NotificationController(AppDbContext db){_db=db;}
//  [HttpGet] public async Task<IActionResult> List(int page=1,int pageSize=20){
//    var me=Guid.Parse(User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier)!);
//    var q=_db.Notifications.AsNoTracking().Where(n=>n.UserId==me).OrderByDescending(n=>n.CreatedAt);
//    var total=await q.CountAsync(); var data=await q.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
//    return Ok(new{success=true,data,page,pageSize,total});
//  }
//  [HttpPut("{id:guid}/read")] public async Task<IActionResult> MarkRead(System.Guid id){
//    var me=Guid.Parse(User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier)!);
//    var n=await _db.Notifications.FirstOrDefaultAsync(x=>x.Id==id && x.UserId==me); if(n==null) return NotFound(new{message="Not found"});
//    n.IsRead=true; await _db.SaveChangesAsync(); return Ok(new{success=true,data="OK"});
//  }
//}
