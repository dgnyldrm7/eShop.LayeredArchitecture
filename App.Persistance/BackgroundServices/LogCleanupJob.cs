using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Persistance.BackgroundServices
{
    public class LogCleanupJob
    {
        private readonly IWebHostEnvironment _env;

        public LogCleanupJob(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void Clean()
        {
            try
            {
                // publish root
                var root = _env.ContentRootPath;

                // logs folder
                var logFolder = Path.Combine(root, "logs");

                if (!Directory.Exists(logFolder))
                    return;

                var files = Directory.GetFiles(logFolder, "*.log");

                var threshold = DateTime.UtcNow.AddDays(-3);

                foreach (var file in files)
                {
                    var info = new FileInfo(file);

                    if (info.LastWriteTimeUtc < threshold)
                    {
                        info.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Log cleanup error: {ex.Message}");
            }
        }
    }
}
