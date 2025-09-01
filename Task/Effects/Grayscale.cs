using Task.Interfaces;
using Task.Models;
using Task.Services;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ILogger = Task.Services.ILogger;

namespace Task.Effects
{
    public class Grayscale : IImageEffect
    {
        private readonly ILogger _logger;
        public Grayscale(ILogger logger) => _logger = logger;

        public string Name => "Grayscale";

        public void Apply(ImageData image, Dictionary<string, object> parameters)
        {
            image.AppliedEffects.Add("Converted to grayscale");
            _logger.Log($"Grayscale applied to Image {image.Id}");
        }
    }
}
