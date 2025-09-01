using Task.Interfaces;
using Task.Models;
using Task.Services;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ILogger = Task.Services.ILogger;

namespace Task.Effects
{
    public class Blur : IImageEffect
    {
        private readonly ILogger _logger;

        public Blur(ILogger logger) => _logger = logger;

        public string Name => "Blur";

        public void Apply(ImageData image, Dictionary<string, object> parameters)
        {
            if (!parameters.ContainsKey("radius"))
            {
                _logger.Log($"Blur: missing 'radius' parameter for Image {image.Id}, using default 5");
                parameters["radius"] = 5;
            }

            var radius = parameters["radius"];
            image.AppliedEffects.Add($"Blurred with radius {radius}");
            _logger.Log($"Blur applied to Image {image.Id} with radius {radius}");
        }
    }
}
