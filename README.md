# BADABUM — Music Player

BADABUM is a desktop music player built with C# and Windows Forms. 
The application provides a modern dark-themed interface for playing local audio files and managing playlists.

## Technologies & Tools

- **C#** — Programming language
- **.NET** — Application framework
- **Windows Forms (WinForms)** — Desktop user interface
- **WMPLib / AxWMPLib** — Audio playback
- **TagLibSharp** — Audio metadata and album artwork extraction
- **Figma** — UI/UX design
- **Visual Studio** — Development environment
- **Git & GitHub** — Version control

## Features

### Audio Playback
- Play, Pause, Next and Previous controls
- Repeat mode
- Automatic track switching
- Playlist looping
- Volume control
- Playback progress and time display

### Playlist Management
- Adding multiple audio files
- Removing tracks from the playlist
- Duplicate track prevention
- Automatic track numbering
- Dynamic track counter
- Playback by clicking on a track
- Playback handling when the active track is removed

### Audio Metadata
- Track title and artist extraction
- Track duration extraction
- Embedded album artwork extraction
- Default album cover for tracks without artwork

### User Interface
- Custom dark-themed design
- Custom playback icons
- Dynamic Play/Pause button
- Currently playing track highlighting
- Interactive hover effects
- Scrollable playlist
- Dynamic track information display

## Screenshots

### Main Interface
<img width="696" height="734" alt="image" src="https://github.com/user-attachments/assets/9d50a7e5-5127-4edd-81bd-8ed0c5fba12c" />

### Music Playback
<img width="701" height="735" alt="image" src="https://github.com/user-attachments/assets/aaf1fa92-fb33-4ba3-9cc4-cdaf6d1ad385" />
<img width="693" height="727" alt="image" src="https://github.com/user-attachments/assets/45ace7e9-da6d-4bb9-81ec-ed52b47f3d98" />

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/20Amir04/MusicPlayer.git
   ```

2. Open `MusicPlayer.slnx` in Visual Studio.
3. Restore NuGet packages.
4. Make sure Windows Media Player components are available.
5. Build and run the application.

## Project Purpose

BADABUM was developed as part of an academic course project in software engineering. 
The main objective was to design and implement a functional desktop music player.
