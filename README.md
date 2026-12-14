# Mad Island Uncensor
<img width="609" height="350" alt="WindowsTerminal_ScMXK1NYNr" src="https://github.com/user-attachments/assets/a6f29807-16de-4aa7-8197-e1aa2f2b1e9c" />


## :inbox_tray: Download
Get the latest version in [releases](https://github.com/BarnTheKnee/Mad-Island-Uncensor/releases/latest)
  
## :hammer_and_wrench: Installation and Use
### Windows

1. Download and extract the .zip file into your game's main folder.
2. Run the executable.

### Linux
> [!WARNING]
> If you execute the binary in a GUI, it will work but you won't see the output and you won't know when it's finished.
> It's recommended to run it from the terminal.

1. Download and extract the .zip file into the game's main folder.
2. Open a terminal in that directory and run the following command:
```text
chmod +x ./MIUncensor && ./MIUncensor
```


## :information_source: What the patch does
* Creates an empty file in 'Mad Island_Data/StreamingAssets/XML/none.bat'.
* Loads the file 'Mad Island_Data/data.unity3d'.
* Looks for a shaders that contain the text "MosaicField".
* Replaces all 'val = 15' entries with 'val = 0' in those shaders.
* Saves and compresses the file.


## Arguments
    Usage: MIUncensor.exe [options]
    Options:
    -b, --backup    Creates a backup of the asset bundles.
    -c [type]       Sets the compression type for output bundles.
                    Using -c without a type disables compression.
                    Available types: lz4fast (default), lz4, lzma.
    -d, --dlc       Processes the DLC bundle as well.
                    Note: Currently not necessary, the empty 'none.bat' already uncensors DLC content.
                          The DLC bundle needs to be unpacked before loading; 
                          the program handles this without needing the -u flag.
    -e, --empty     Skips creating the empty 'none.bat' file.  
    -u, --unpack    Forces unpacking of bundles to disk.
                    Note: This option does not significantly reduce RAM usage
                          The highest memory consumption occurs during the final save phase. 
                          It is also slower and requires extra disk space.  
    -h, --help      Displays this help message.

## :package: Dependencies
[AssetsTools.NET](https://github.com/nesrak1/AssetsTools.NET)  
[classdata.tpk](https://github.com/nesrak1/UABEA/blob/master/ReleaseFiles/classdata.tpk)