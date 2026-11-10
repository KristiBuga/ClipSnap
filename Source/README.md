# Source layout

- `Core`: application window and shared controls.
- `UI`: navigation, input controls, appearance and output settings.
- `Downloads`: task scheduling, download processes and metadata preparation.
- `Media`: previews and FFmpeg video export.
- `Storage`: history and persistent task options.

Run `Build.ps1` from this folder to build with the Windows .NET Framework compiler. Close the application before rebuilding. The runtime executables and assets remain in the application root.
