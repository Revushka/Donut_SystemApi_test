using DonutSystemsApi_test.Models;
using DonutSystemsApi_test.Services;
using DonutSystemsApi_test.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Google.Apis.Services;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.YouTubeAnalytics.v2;
using System.Linq.Expressions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Mono.TextTemplating;

namespace DonutSystemsApi_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonatCollectionController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly JsonFileService _jsonFileService;
        public DonatCollectionController(IWebHostEnvironment env, JsonFileService jsonFileService)
        {
            _env = env;
            _jsonFileService = jsonFileService;
        }
        //[Authorize]
        [HttpPost("collection-create")]
        public IActionResult CreateCollection([FromBody] CollectionCreate collectionCreate)
        {
            try
            {
                
                var collections = _jsonFileService.GetCollection() ?? new List<CollectionCreate>();
                string rawId = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                collectionCreate.collectionPublicID = rawId.Replace("/", "_").Replace("+", "-").TrimEnd('=');

                collections.Add(collectionCreate);

                _jsonFileService.SaveCollections(collections);

                return Ok(new
                {
                    success = true,
                    message = "Collection created",
                    collection = collectionCreate,
                    collectioDate = collectionCreate.collectionDate.ToLocalTime().ToString("dd.MM.yyyy HH:mm")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
        [HttpGet("my-collections/{userId}")]
        public IActionResult GetMyCollections(string userId)
        {
            try
            {
                var allCollections = _jsonFileService.GetCollection();
                var userCollections = allCollections.Where(c => c.OwnerUserGuid == userId).ToList();
                return Ok(userCollections);
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("get-collection/{publicId}")]
        public IActionResult GetByPublicId(string publicId)
        {
            var collection = _jsonFileService.GetCollection().FirstOrDefault(c => c.collectionPublicID == publicId);

            if(collection == null)
            {
                return NotFound();
            }
            return Ok(collection);
        }
    }
}