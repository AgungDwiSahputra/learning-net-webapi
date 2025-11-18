using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/stores
        /// <summary>
        /// Gets all stores.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Store>>> GetStores()
        {
            return await _context.Stores.OrderBy(s => s.Id).ToListAsync();
        }

        // GET: api/stores/5
        /// <summary>
        /// Gets a specific store by id.
        /// </summary>
        /// <param name="id">The store id.</param>
        [HttpGet("{id}")]
        public async Task<ActionResult<Store>> GetStore(int id)
        {
            var store = await _context.Stores.FindAsync(id);

            if (store == null)
            {
                return NotFound();
            }

            return store;
        }

        // POST: api/stores
        /// <summary>
        /// Creates a new store.
        /// </summary>
        /// <param name="store">The store object to create.</param>
        [HttpPost]
        public async Task<ActionResult<Store>> PostStore(Store store)
        {
            store.CreateDate = DateTime.UtcNow;
            _context.Stores.Add(store);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStore), new { id = store.Id }, store);
        }

        // PUT: api/stores/5
        /// <summary>
        /// Updates an existing store.
        /// </summary>
        /// <param name="id">The id of the store to update.</param>
        /// <param name="store">The updated store object.</param>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStore(int id, Store store)
        {
            if (id != store.Id)
            {
                return BadRequest();
            }

            var existing = await _context.Stores.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            // Update fields
            existing.NamaToko = store.NamaToko;
            existing.AlamatToko = store.AlamatToko;
            existing.Keterangan = store.Keterangan;
            existing.Latitude = store.Latitude;
            existing.Longitude = store.Longitude;
            // Do not change CreateDate

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/stores/5
        /// <summary>
        /// Deletes an existing store.
        /// </summary>
        /// <param name="id">The id of the store to delete.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStore(int id)
        {
            var store = await _context.Stores.FindAsync(id);
            if (store == null)
            {
                return NotFound();
            }

            _context.Stores.Remove(store);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}