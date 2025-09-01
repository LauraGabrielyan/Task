using Task.Interfaces;
using Task.Models;
using Task.Services;
using System.Collections.Generic;

namespace Task.Services
{
    public class Plugin
    {
        private readonly Dictionary<string, IImageEffect> _plugins = new();
        private readonly ILogger _logger;

        public Plugin(ILogger logger)
        {
            _logger = logger;
        }

        public void Register(IImageEffect plugin)
        {
            _plugins[plugin.Name] = plugin;
            _logger.Log($"Registered plugin {plugin.Name}");
        }

        public IImageEffect Get(string name)
        {
            if (_plugins.ContainsKey(name))
                return _plugins[name];

            _logger.Log($"Plugin {name} not found!");
            return null;
        }
    }
}
