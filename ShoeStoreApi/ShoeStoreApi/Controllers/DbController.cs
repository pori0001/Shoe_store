using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoeStoreApi;
using System.IO;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ShoeStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DbController : ControllerBase
    {
        private readonly ShoeStoreContext _context;
        private readonly IWebHostEnvironment _env;

        public DbController(ShoeStoreContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public class LoginRequest
        {
            public string Login { get; set; } = null!;
            public string Password { get; set; } = null!;
        }

        [HttpPost("login")]
        public async Task<ActionResult<User>> Login(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.IdRoleFkNavigation)
                .FirstOrDefaultAsync(u => u.Login == request.Login && u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Неверный логин или пароль" });
            }

            return Ok(user);
        }

        [HttpGet("products")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts([FromQuery] string? searchTerm = null, [FromQuery] int? manufacturerId = null, [FromQuery] bool sorted = false)
        {
            var query = _context.Products
                .Include(p => p.IdCategoryFkNavigation)
                .Include(p => p.IdManufacturerFkNavigation)
                .Include(p => p.IdNameProductFkNavigation)
                .Include(p => p.IdSuppliersFkNavigation)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var words = searchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    var s = word.ToLower();
                    query = query.Where(p =>
                    (p.IdNameProductFkNavigation.Name.ToLower().Contains(s)) ||
                    (p.Description.ToLower().Contains(s)) ||
                    (p.IdManufacturerFkNavigation.NameManufacturer.ToLower().Contains(s)) ||
                    (p.IdSuppliersFkNavigation.NameSupplier.ToLower().Contains(s)) ||
                    (p.Article.ToLower().Contains(s)));
                }
            }
            if (manufacturerId.HasValue)
            {
                query = query.Where(p => p.IdManufacturerFk == manufacturerId.Value);
            }
            if (sorted)
            {
                query = query.OrderByDescending(p => p.Count);
            }
            else
            {
                query = query.OrderBy(p => p.Count);
            }
                return await query.ToListAsync();
        }

        [HttpGet("manufacturer")]
        public async Task<ActionResult<IEnumerable<Manufacturer>>> GetManufacturers()
        {
            return await _context.Manufacturers.ToListAsync();
        }

        [HttpGet("nameproducts")]
        public async Task<ActionResult<IEnumerable<NameProduct>>> GetNameProducts()
        {
            return await _context.NameProducts.ToListAsync();
        }

        [HttpGet("suppliers")]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers()
        {
            return await _context.Suppliers.ToListAsync();
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        [HttpGet("orders")]
        public async Task<ActionResult> GetOrders()
        {
            var orders =  await _context.Orders.Include(o => o.IdPickUpPointFkNavigation).ToListAsync();
            return Ok(orders);
        }

        [HttpGet("pickuppoints")]
        public async Task<ActionResult> GetPickUpPoints()
        {
            return Ok(await _context.PickUpPoints.ToListAsync());
        }

        [HttpPost("orders/save")]
        public async Task<ActionResult> SaveOrder([FromBody] Order order)
        {
            if (order.IdOrder == 0)
            {
                _context.Orders.Add(order);
            }
            else
            {
                _context.Entry(order).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("orders/{id}")]
        public async Task<ActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("createproduct")]
        public async Task<ActionResult<Product>> CreateProduct(
            [FromForm]string productData,
            IFormFile? imageFile)
        {
            Product product = JsonSerializer.Deserialize<Product>(productData);
            if (imageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(_env.WebRootPath, "images", fileName);

                using(var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                product.Photo = fileName;
            }
            var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.Article == product.Article);

            if (existingProduct != null)
            {
                existingProduct.Price = product.Price;
                existingProduct.Discount = product.Discount;
                existingProduct.Count = product.Count;
                existingProduct.Description = product.Description;
                existingProduct.IdNameProductFk = product.IdNameProductFk;
                existingProduct.IdCategoryFk = product.IdCategoryFk;
                existingProduct.IdManufacturerFk = product.IdManufacturerFk;
                existingProduct.IdSuppliersFk = product.IdSuppliersFk;

                if (!string.IsNullOrEmpty(product.Photo))
                {
                    existingProduct.Photo = product.Photo;
                }

                _context.Products.Update(existingProduct);
            }
            else
            {
                _context.Products.Add(product);
            }

            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpDelete("products/{article}")]
        public async Task<IActionResult> DeleteProduct(string article)
        {
            try
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Article == article);
                if (product == null) return NotFound("Товар не найден");

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("Этот товар нельзя удалить, так как он уже добавлен в заказы.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка сервера: {ex.Message}");
            }
        }
    }
}
