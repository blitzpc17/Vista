using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;

namespace Vista
{
    public static class CompressionService
    {
        public static void CreateZip(string folder, string zipPath)
        {
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            ZipFile.CreateFromDirectory(folder, zipPath);
        }

        public static void CreateRar(string winrarPath, string folder, string rarPath)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = winrarPath,
                Arguments = $"a \"{rarPath}\" \"{folder}\\*.*\"",
                CreateNoWindow = true,
                UseShellExecute = false
            };

            var p = Process.Start(psi);
            p.WaitForExit();
        }
    }
}