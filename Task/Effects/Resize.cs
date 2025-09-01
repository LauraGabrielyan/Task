using Task.Interfaces;
using Task.Models;
using Task.Services;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ILogger = Task.Services.ILogger;

namespace Task.Effects
{
    public class Resize : IImageEffect
    {
        private readonly ILogger _logger;
        public Resize(ILogger logger) => _logger = logger;

        public string Name => "Resize";

        public void Apply(ImageData image, Dictionary<string, object> parameters)
        {
            if (!parameters.ContainsKey("size"))
            {
                _logger.Log($"Resize: missing 'size' parameter for Image {image.Id}, using default 100");
                parameters["size"] = 100;
            }

            var size = parameters["size"];
            image.AppliedEffects.Add($"Resized to {size}px");
            _logger.Log($"Resize applied to Image {image.Id} with size {size}px");
        }
    }
}
