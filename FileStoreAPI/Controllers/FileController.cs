using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace FileStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IConfiguration _config;
        public FileController(IConfiguration config)
        {
            _config = config;
        }

        // POST: api/File/Upload
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            string base64String = Convert.ToBase64String(ms.ToArray());

            using SqlConnection conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using SqlCommand cmd = new SqlCommand("INSERT INTO UploadedFiles (FileName, ContentType, FileBase64) VALUES (@name, @type, @data)", conn);
            cmd.Parameters.AddWithValue("@name", file.FileName);
            cmd.Parameters.AddWithValue("@type", file.ContentType);
            cmd.Parameters.AddWithValue("@data", base64String);
            conn.Open();
            await cmd.ExecuteNonQueryAsync();

            return Ok(new { message = "File uploaded successfully" });
        }

        // GET: api/File/Download/{id}
        [HttpGet("Download/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            using SqlConnection conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using SqlCommand cmd = new SqlCommand("SELECT FileName, ContentType, FileBase64 FROM UploadedFiles WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            if (reader.Read())
            {
                string fileName = reader.GetString(0);
                string contentType = reader.GetString(1);
                string base64Data = reader.GetString(2);
                byte[] fileBytes = Convert.FromBase64String(base64Data);

                return File(fileBytes, contentType, fileName);
            }
            else
            {
                return NotFound("File not found.");
            }
        }
    }
}
