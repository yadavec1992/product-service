using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Helper;
using ProductService.Data;
using ProductService.Model;
using ProductService.Model.Entities;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDBContext dbContext;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        public ProductController(BlobServiceClient blobServiceClient, ApplicationDBContext dbContext, IConfiguration config)
        {
            _blobServiceClient = blobServiceClient;
            this.dbContext = dbContext;
            _containerName = config["BlobContainerName"];
        }
        [HttpGet]
        public IActionResult GetALLProduct()
        {
            var AllProducts = dbContext.Products.ToList();
            return Ok(AllProducts);
        }

        [HttpGet("{Id}")]
        public IActionResult GetALLProductbyId(int Id)
        {
            var product = dbContext.Products.FirstOrDefault(x => x.ProductId == Id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public IActionResult AddProduct(ProductDto productdto)
        {
            var productentity = new Product() {
            ProductId= productdto.ProductId,
            Name= productdto.Name,
            Price= productdto.Price,
            StockQty= productdto.StockQty
                //ImageURl= productdto.ImageURl

            };

            dbContext.Products.Add(productentity);
            dbContext.SaveChanges();
            return CreatedAtAction(nameof(GetALLProductbyId),new{Id= productentity.ProductId}, productentity);
        }
        [HttpPut("{Id}")]
        public IActionResult UpdateProduct(int Id, ProductDto productdto)
        {
            var product = dbContext.Products.FirstOrDefault(x => x.ProductId == Id);
            if (product == null)
            {
                return BadRequest();
            }
            product.Name = productdto.Name;
            product.Price = productdto.Price;
            product.StockQty = productdto.StockQty;
            product.ImageURl = productdto.ImageURl;

            dbContext.SaveChanges();

            return Ok();
        }
        [HttpPost("products/{Id}/image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> products([FromForm]int Id, IFormFile Image)
        {
            if (Image == null || Image.Length == 0)
                return BadRequest("No file uploaded.");
            try
            {
                // 1. Get container and blob client
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                await containerClient.CreateIfNotExistsAsync();

                var fileName = $"{Guid.NewGuid()}_{Image.FileName}";
                var blobClient = containerClient.GetBlobClient(fileName);

                // 2. Upload to Azure Blob Storage
                using (var stream = Image.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, overwrite: true);
                }

                // 3. Get the Blob URL
                string imageUrl = blobClient.Uri.ToString();

                //update image uri intto DB
                var product = dbContext.Products.FirstOrDefault(x => x.ProductId == Id);
                if (product == null)
                {
                    return BadRequest();
                }
                product.ImageURl = imageUrl;
                dbContext.SaveChanges();

                return Ok(new { Uri = imageUrl, Message = "File uploaded successfully!" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    
    }
}
