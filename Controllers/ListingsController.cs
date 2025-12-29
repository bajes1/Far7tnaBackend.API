//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace Far7tnaBackend.Api.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ListingsController : ControllerBase
//    {
//        private readonly IListingService _service;

//        public ListingsController(IListingService service)
//        {
//            _service = service;
//        }

//        // GET: api/Listings
//        [HttpGet]
//        [AllowAnonymous] // ممكن تخليها مفتوحة للكل يستعرض الإعلانات
//        public async Task<ActionResult<IEnumerable<ListingDto>>> GetAll(CancellationToken ct)
//        {
//            var items = await _service.GetAllAsync(ct);
//            return Ok(items);
//        }

//        // GET: api/Listings/{id}
//        [HttpGet("{id:guid}")]
//        [AllowAnonymous]
//        public async Task<ActionResult<ListingDto>> GetById(Guid id, CancellationToken ct)
//        {
//            var item = await _service.GetByIdAsync(id, ct);
//            return item is null ? NotFound() : Ok(item);
//        }

//        // POST: api/Listings
//        [HttpPost]
//        [Authorize(Roles = "Admin,Vendor")]
//        public async Task<ActionResult<ListingDto>> Create([FromBody] ListingCreateDto dto, CancellationToken ct)
//        {
//            var created = await _service.CreateAsync(dto, ct);
//            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
//        }

//        // PUT: api/Listings/{id}
//        [HttpPut("{id:guid}")]
//        [Authorize(Roles = "Admin,Vendor")]
//        public async Task<ActionResult<ListingDto>> Update(Guid id, [FromBody] ListingUpdateDto dto, CancellationToken ct)
//        {
//            var updated = await _service.UpdateAsync(id, dto, ct);
//            return updated is null ? NotFound() : Ok(updated);
//        }

//        // DELETE: api/Listings/{id}
//        [HttpDelete("{id:guid}")]
//        [Authorize(Roles = "Admin,Vendor")]
//        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
//        {
//            var ok = await _service.DeleteAsync(id, ct);
//            return ok ? NoContent() : NotFound();
//        }
//    }
//}

using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListingsController : ControllerBase
    {
        private readonly IListingService _service;

        public ListingsController(IListingService service)
        {
            _service = service;
        }

        // GET: api/Listings
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ListingDto>>> GetAll(CancellationToken ct)
        {
            var items = await _service.GetAllAsync(ct);
            return Ok(items);
        }

        // GET: api/Listings/{id}
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<ListingDto>> GetById(Guid id, CancellationToken ct)
        {
            var item = await _service.GetByIdAsync(id, ct);
            return item is null ? NotFound() : Ok(item);
        }

        // POST: api/Listings
        [HttpPost]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<ActionResult<ListingDto>> Create([FromBody] ListingCreateDto dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/Listings/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<ActionResult<ListingDto>> Update(Guid id, [FromBody] ListingUpdateDto dto, CancellationToken ct)
        {
            var updated = await _service.UpdateAsync(id, dto, ct);
            return updated is null ? NotFound() : Ok(updated);
        }

        // DELETE: api/Listings/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var ok = await _service.DeleteAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}

