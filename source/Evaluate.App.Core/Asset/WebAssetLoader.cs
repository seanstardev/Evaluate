using System;
using System.IO;

namespace Evaluate.App.Core
{
    /// <summary>Locates standalone content copied by the host build; contains no application policy.</summary>
    public static class WebAssetLoader
    {
        public static Uri EntryPoint(string directory)
        {
            if (directory == null)
                throw new ArgumentNullException(nameof(directory));

            string path = Path.GetFullPath(Path.Combine(directory, "index.html"));

            if (File.Exists(path) == false)
            {
                throw new FileNotFoundException(
                    "The shared presentation files are missing.", path);
            }

            return new Uri(path);
        }
    }
}
