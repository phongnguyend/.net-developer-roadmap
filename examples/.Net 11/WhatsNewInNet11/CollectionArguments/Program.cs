string[] scans = ["Box-A", "BOX-A", "Box-B"];

#if NET10_0
HashSet<string> labels = [.. scans];
#else
HashSet<string> labels = [with(StringComparer.OrdinalIgnoreCase), .. scans];
#endif

Console.WriteLine($"{scans.Length} scans, {labels.Count} distinct labels.");
