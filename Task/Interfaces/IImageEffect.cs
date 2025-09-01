using Task.Models;
using System.Collections.Generic;

namespace Task.Interfaces
{
    public interface IImageEffect
    {
        string Name { get; }
        void Apply(ImageData image, Dictionary<string, object> parameters);
    }
}
