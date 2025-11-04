using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace ConcurrentFileDownloader
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Step 1: Create a list of URLs
            List<string> urls = new List<string>
            {
                "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
                "https://jsonplaceholder.typicode.com/posts/1",
                "https://upload.wikimedia.org/wikipedia/commons/4/47/PNG_transparency_demonstration_1.png"
            };

            Console.WriteLine("Starting downloads...\n");

            var stopwatch = Stopwatch.StartNew();

            // Step 2: Start a Task for each download
            List<Task> downloadTasks = new List<Task>();

            int fileNumber = 1;
            foreach (string url in urls)
            {
                int currentFile = fileNumber++;
                downloadTasks.Add(Task.Run(() => DownloadFileAsync(url, $"File_{currentFile}")));
            }

            // Step 3: Use Task.WhenAll() to wait for all downloads
            await Task.WhenAll(downloadTasks);

            stopwatch.Stop();

            // Step 4: Display total time taken
            Console.WriteLine($"\nAll downloads completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds.");
        }

        static async Task DownloadFileAsync(string url, string fileName)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var data = await client.GetByteArrayAsync(url);

                    // Save the file locally
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(), $"{fileName}{GetFileExtension(url)}");
                    File.WriteAllBytes(filePath, data);

                    Console.WriteLine($"{fileName} downloaded successfully from {url}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading from {url}: {ex.Message}");
            }
        }

        static string GetFileExtension(string url)
        {
            string ext = Path.GetExtension(url);
            return string.IsNullOrEmpty(ext) ? ".dat" : ext;
        }
    }
}


