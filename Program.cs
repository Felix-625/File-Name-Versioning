using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace FileNameVersioning
{
    class FileName
    {
        public string BaseName { get; set; }
        public int Version { get; set; }

        private static Regex versionRegex = new Regex(@"\(v(\d+)\)$", RegexOptions.IgnoreCase);

        public FileName(string name)
        {
            // Parse base name + version if exists
            var match = versionRegex.Match(name);
            if (match.Success)
            {
                BaseName = name.Substring(0, match.Index).Trim();
                Version = int.Parse(match.Groups[1].Value);
            }
            else
            {
                BaseName = name.Trim();
                Version = 0;
            }
        }

        public string GetFullName()
        {
            return Version == 0 ? BaseName : $"{BaseName}(v{Version})";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<string> existingFiles = new List<string>
            {
                "Report", "Report(v1)", "Summary", "Data(v2)"
            };

            List<string> newFiles = new List<string>
            {
                "report", "Data", "Summary", "Notes", "Report"
            };

            HashSet<string> finalNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Load existing files
            foreach (var f in existingFiles)
                finalNames.Add(f);

            Console.WriteLine("Incoming file processing...");
            foreach (var f in newFiles)
            {
                FileName file = new FileName(f);
                string candidate = file.GetFullName();

                // Check for conflicts and assign next version
                while (finalNames.Contains(candidate))
                {
                    file.Version++;
                    candidate = file.GetFullName();
                }

                finalNames.Add(candidate);
                Console.WriteLine($"Assigned: {candidate}");
            }

            Console.WriteLine("\nFinal File List:");
            foreach (var name in finalNames.OrderBy(x => x))
                Console.WriteLine(name);
        }
    }
}

