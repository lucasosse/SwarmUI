# Desktop Interoperability Architecture (DIA)

## Overview
This document outlines the standard for Inter-Process Communication (IPC) across local AI desktop applications. The goal is to build an ecosystem of standalone, specialized programs that can broadcast and react to events without tightly coupling their codebases.

SwarmUI acts as the central generation engine, broadcasting events locally. Other programs act as listeners or trigger nodes.

## Core Roster of Applications
- **SwarmUI**: The core generation engine and prompt builder.
- **EagleClone**: The image viewer, indexer, and gallery manager. (Now taking ownership of the Local GraphQL Indexer feature).
- **SwarmLoraManager**: (Currently being absorbed into SwarmUI to natively handle LoRA metadata, AniList GraphQL scraping, and Danbooru tag retrieval).

## IPC Standard: The WebSocket Bridge
We rely on WebSocket event streaming over local ports. Rather than hard-coded file watchers or manual polling, applications will connect to the `/API/Desktop/EventStream` endpoint hosted by SwarmUI.

### Event: `ImageGenerated`
Broadcast immediately after a successful render is written to disk.
```json
{
  "event": "ImageGenerated",
  "timestamp": "2026-06-11T12:00:00Z",
  "data": {
    "file_path": "E:/AI/SwarmUI/Output/local/raw/image_001.png",
    "prompt": "masterpiece, 1girl...",
    "metadata": {
      "model": "ponyDiffusionV6_v6.safetensors",
      "seed": 123456789
    }
  }
}
```
**EagleClone Use Case**: EagleClone listens for this event. When received, EagleClone instantly reads the file at `file_path`, ingests it into `eagle_clone.db`, moves the file to its permanent structured directory, and notifies SwarmUI that the file was relocated.

### Event: `FileRelocated`
Broadcast by a storage manager (EagleClone) back to SwarmUI, allowing SwarmUI's internal image history to maintain valid links without generating 404 errors.
```json
{
  "event": "FileRelocated",
  "data": {
    "original_path": "E:/AI/SwarmUI/Output/local/raw/image_001.png",
    "new_path": "C:/_Agent/eagle-clone/library/image_001.png"
  }
}
```

## Proposal: Integration with Existing Ecosystem Programs
Because this IPC architecture relies on simple WebSockets and REST payloads, we can easily integrate with powerful, existing desktop software without writing bespoke plugins for each:

1. **Local LLMs (Ollama / LMStudio / GPT4All)**
   - **Use Case**: The shelved "Jules enhance with Ollama plan". SwarmUI can send a raw prompt string over REST to a locally running Ollama instance, returning a beautifully enriched prompt ready for generation.

2. **Upscalers (Topaz Gigapixel / Upscayl)**
   - **Use Case**: Add a button in SwarmUI/EagleClone that triggers the Command-Line Interface (CLI) or API of a local upscaler, directly passing the `file_path`.

3. **External Editors (Adobe Photoshop / Krita)**
   - **Use Case**: Using plugins like Auto-Photoshop-SD or Krita AI, these apps can send generation requests *in* to SwarmUI, and SwarmUI sends the rendered layers back. 

4. **OBS Studio (Streaming Overlays)**
   - **Use Case**: Using OBS WebSockets, SwarmUI can broadcast its current generation progress (`50%... 80%...`) directly to a streaming overlay in real-time, letting viewers see when an image is about to pop.

5. **Discord Rich Presence**
   - **Use Case**: A lightweight desktop listener that catches `GenerationStarted` events and updates your Discord status to "Generating a Masterpiece in SwarmUI".
