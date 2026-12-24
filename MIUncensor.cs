using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using static UnityColMaskUncensor.ColMaskUncensor;

namespace MIUncensor
{
    public class MIUncensor
    {
        private static void Main(string[] args)
        {
            Stopwatch sw = new();
            sw.Start();
            DateTime newVersionCutoffDate = new DateTime(2026, 12, 22);
            string[] keywords = ["MosaicField"];
            string noneBatPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mad Island_Data", "StreamingAssets", "XML", "none.bat");
            string unityPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mad Island_Data", "data.unity3d");
            string dlcPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mad Island_Data", "StreamingAssets", "DLC", "dlc_00");
            // Default arguments
            bool backup = false;
            bool createNoneBat = true;
            bool patchUnity = false;
            bool patchDLC = false;
            bool elapsedTime = false;
            bool unPack = false;
            CompressionType compType = CompressionType.LZ4Fast;
            // Parse command-line arguments
            if (args.Contains("-b") || args.Contains("--backup")) backup = !backup;
            if (args.Contains("-f") || args.Contains("--force")) patchUnity = !patchUnity;
            if (args.Contains("-d") || args.Contains("--dlc")) patchDLC = !patchDLC;
            if (args.Contains("-e") || args.Contains("--empty")) createNoneBat = !createNoneBat;
            if (args.Contains("-t") || args.Contains("--time")) elapsedTime = !elapsedTime;
            if (args.Contains("-h") || args.Contains("--help"))
            {
                ShowHelp();
                return;
            }
            if (args.Contains("-u") || args.Contains("--unpack")) unPack = !unPack;
            int cIndex = Array.IndexOf(args, "-c");            
            if (cIndex != -1)
            {
                // Check if -c has a value after it AND that value doesn't start with '-' (which would be another flag like -d)
                if (cIndex + 1 < args.Length && !args[cIndex + 1].StartsWith("-"))
                {
                    string typeStr = args[cIndex + 1].ToLower();
                    switch (typeStr)
                    {
                        case "lzma":
                            compType = CompressionType.LZMA;
                            break;
                        case "lz4":
                            compType = CompressionType.LZ4;
                            break;
                        case "none":
                            compType = CompressionType.None;
                            break;
                        case "lz4fast":
                        default:
                            compType = CompressionType.LZ4Fast;
                            break;
                    }
                }
                else
                {
                    // -c without [type] will toggle between compression and not compression
                    if (compType != CompressionType.None)
                        compType = CompressionType.None;
                    else 
                        compType = CompressionType.LZ4Fast;
                }
            }
            Log();
            Log("Mad Island Uncensor v1.1.4");
            Log();
            
            if (createNoneBat)
            {
                // Create an empty none.bat file
                Log($"Creating 'Mad Island_Data\\StreamingAssets\\XML\\none.bat'");
                CreateEmptyNoneBat(noneBatPath);
            }
            Log();

            if (!File.Exists(unityPath))
            {
                Log($"\'Mad Island_Data\\data.unity3d' doesn't exist. Make sure this tool is in the game's root directory", 0, LogType.Error);
            }
            else if (!patchUnity && File.GetLastWriteTime(unityPath) > newVersionCutoffDate)
            {
                Log("Game version 0.6.1 or newer", 0, LogType.Skip);
                Log("Modifying game assets is not needed anymore.", 0, LogType.Skip);
            }
            else
            {
                Log("Modifying game assets");
                if (PatchUnityBundle(unityPath, keywords, compType, unPack, backup))
                    Log($"{Path.GetFileName(unityPath)} successfully patched", 0, LogType.Ok);
            }
            
            if (patchDLC)
            {
                if (File.Exists(dlcPath))
                {
                    File.Move(dlcPath, dlcPath + ".zip", true);
                    dlcPath += ".zip";
                }
                else if (File.Exists(dlcPath + ".zip"))
                    dlcPath += ".zip";
                Log();
                if (!File.Exists(dlcPath))
                    Log("[dlc_00 or dlc_00.zip] don't exist", 0, LogType.Error);
                else if (PatchUnityBundle(dlcPath, keywords, compType, true, backup))
                    Log($"{Path.GetFileName(dlcPath)} successfully patched", 0, LogType.Ok);
            }
            sw.Stop();
            if (elapsedTime)
            {
                Log();
                Log($"Time elapsed: {sw.Elapsed:ss\\.fff}s");
            }
            Log();
            Log("Press ENTER to exit");
            Log();
            Console.ReadLine();
        }
        /// <summary>
        /// Prints the available arguments
        /// </summary>
        private static void ShowHelp()
        {
            Log();
            Log("Usage: MIexe [options]");
            Log("Options:");
            Log("  -b, --backup     Creates a backup of the asset bundles.");
            Log("  -c [type]        Sets the compression type for output bundles.");
            Log("                   Available types: lz4fast (default), lz4, lzma.");
            Log("                   Using -c without a type disables compression.");
            Log("  -f, --force      Forces to process the data.unity3d bundle.");
            Log("  -d, --dlc        Processes the DLC bundle too.");
            Log("  -e, --empty      Skips creating the empty 'none.bat' file.");
            Log("  -t, --time       Shows the elapsed time.");
            Log("  -u, --unpack     Forces the unpacking of bundles to disk.");
            Log("  -h, --help       Displays this help message.");
            Log();
            Log("Press ENTER to exit");
            Log();
            Console.ReadLine();
        }
        /// <summary>
        /// Creates an empty none.bat if it doesn't already exist.
        /// </summary>
        public static bool CreateEmptyNoneBat(string noneBat)
        {
            string directory = Path.GetDirectoryName(noneBat);
            if (File.Exists(noneBat))
            {
                Log($"{Path.GetFileName(noneBat)} already exists", 0, LogType.Skip);
                return true;
            }
            try
            {
                if (!Directory.Exists(directory))
                {
                    Log($"\'Mad Island_Data\\StreamingAssets\\XML\' doesn't exist. Make sure this tool is in the game's root directory", 0, LogType.Error);
                    return false;
                }
                Directory.CreateDirectory(directory);
                File.WriteAllBytes(noneBat, []);
                Log($"Empty {Path.GetFileName(noneBat)} successfully created.", 0, LogType.Ok);
                return true;
            }
            catch (Exception ex)
            {
                Log($"Failed to create {Path.GetFileName(noneBat)}: {ex.Message}", 0, LogType.Error);
                return false;
            }
        }
    }
}