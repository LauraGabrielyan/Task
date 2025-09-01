using Microsoft.AspNetCore.Mvc;
using Task.Models;
using Task.Services;
using System.Collections.Generic;
using ILogger = Task.Services.ILogger;

namespace Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly Plugin _pluginManager;

       
        public ImageController(Plugin pluginManager, ILogger logger)
        {
            _pluginManager = pluginManager;
            _logger = logger;
        }

        [HttpPost("apply")]
        public IActionResult ApplyEffects([FromBody] List<ImageRequest> requests)
        {
            var results = new List<ImageData>();

            foreach (var req in requests)
            {
                var image = new ImageData { Id = req.ImageId, FileName = req.FileName };

                foreach (var effect in req.Effects)
                {
                    var plugin = _pluginManager.Get(effect.Name);

                    if (plugin == null)
                    {
                        _logger.Log($"Error: Plugin '{effect.Name}' not found for Image {req.ImageId}");
                        continue;
                    }

                    if (effect.Parameters == null)
                    {
                        _logger.Log($"Error: Parameters missing for plugin '{effect.Name}' on Image {req.ImageId}");
                        effect.Parameters = new Dictionary<string, object>();
                    }

                    _logger.Log($"Applying plugin '{effect.Name}' to Image {req.ImageId} with parameters: {string.Join(", ", effect.Parameters)}");
                    plugin.Apply(image, effect.Parameters);
                }

                results.Add(image);
            }

            return Ok(results);
        }
    }


    public class ImageRequest
    {
        public int ImageId { get; set; }
        public string FileName { get; set; }
        public List<EffectRequest> Effects { get; set; }
    }

    public class EffectRequest
    {
        public string Name { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
    }
}
