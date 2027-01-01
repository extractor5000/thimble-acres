using System;
using System.IO;
using ThimbleAcres.Sim.Architecture;
using UnityEngine;

namespace ThimbleAcres.Unity.Bootstrap
{
    /// <summary>Unity-alapú időforrás az IClock szerződéshez.</summary>
    public sealed class UnityClock : IClock
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

        public double ElapsedSeconds => Time.realtimeSinceStartupAsDouble;
    }

    /// <summary>Application.persistentDataPath alapú fájlrendszer adapter az IStorage szerződéshez.</summary>
    public sealed class UnityStorage : IStorage
    {
        private readonly string _rootPath;

        public UnityStorage(string rootPath = null)
        {
            _rootPath = string.IsNullOrWhiteSpace(rootPath)
                ? Application.persistentDataPath
                : rootPath;
        }

        public string RootPath => _rootPath;

        public bool Exists(string relativePath)
        {
            return File.Exists(Resolve(relativePath));
        }

        public string ReadAllText(string relativePath)
        {
            return File.ReadAllText(Resolve(relativePath));
        }

        public void WriteAllText(string relativePath, string content)
        {
            string fullPath = Resolve(relativePath);
            string dir = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            File.WriteAllText(fullPath, content ?? string.Empty);
        }

        public void Delete(string relativePath)
        {
            string fullPath = Resolve(relativePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private string Resolve(string relativePath)
        {
            return Path.Combine(_rootPath, relativePath ?? string.Empty);
        }
    }
}
