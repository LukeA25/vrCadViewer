# VR CAD Viewer

A **virtual reality CAD visualization and interaction tool** built in **Unity**. It allows users to **inspect, manipulate, and annotate 3D models** in an immersive environment, which is perfect for exploring complex assemblies or mechanical parts.

![Explode Animation](media/ViewerBounce.gif)

---

## 🧠 Features

- 🧩 **Grab & Move Parts** – Select and manipulate individual components of a 3D model using VR hand controls.  
- 💥 **Exploded View** – Instantly separate parts of an assembly to examine internal structure and relationships.  
- ✏️ **3D Drawing Tool** – Draw or mark directly in 3D space (similar to Rec Room’s Maker Pen) for quick annotations or visual notes.  
- 🎯 **Pointer Tool** – Highlight and point at specific parts of the model for presentation or collaboration.  
- 🧰 **Simple Mode Switching** – Switch between laser, grab, slice, explode, and draw tools via an in-VR menu.

---

## 🛠️ Tech Stack

- **Engine:** Unity  
- **Platform:** Meta Quest 2
- **SDKs:** Meta XR Interaction Toolkit  
- **Language:** C#  
- **Version Control:** Git + GitHub

---

## 🎮 Controls

| Action | Description |
|--------|--------------|
| **Laser Mode** | Point at objects and interact via raycast |
| **Grab Mode** | Pick up and reposition model parts |
| **Slice Mode** | Cut through models for internal view |
| **Explode Mode** | Separate all parts for inspection |
| **Draw Mode** | Free-draw lines or annotations in 3D space |

---

## 🚀 Setup & Run

1. **Download the latest APK release**
   - Go to the [Releases](https://github.com/LukeA25/vrCadViewer/releases) page.
   - Download the newest `.apk` file.

2. **Install [SideQuest](https://sidequestvr.com/setup-howto)** on your computer
   - Follow SideQuest’s setup instructions for your operating system.
   - Enable **Developer Mode** on your headset (via the Meta mobile app).
   - Connect your Quest 2 to your computer with a USB-C cable and approve the connection prompt in the headset.

3. **Install the VR CAD Viewer APK**
   - In SideQuest, click the **“Install APK file from folder”** icon (📱⬆️).
   - Select the downloaded `.apk` file.
   - Wait for the installation to complete (progress bar in the top right).

4. **Launch the app on your headset**
   - Put on your Quest.
   - From your headset, open:
     **Apps → Unknown Sources → VR CAD Viewer**
   - The app will launch in VR.
