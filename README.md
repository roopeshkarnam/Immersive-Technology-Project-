AR Solar System Explorer

About the Project

We developed an **AR Solar System Explorer** using Unity and C#. The main idea behind this project is to make exploring the Solar System more interactive with the help of Augmented Reality.

Using an Android smartphone, users can view and explore a 3D Solar System through the phone's camera. They can select different planets, zoom in, view information about them and interact with different simulation controls.

Through this project, we wanted to combine 3D visualisation, Augmented Reality and user interaction into one application.

What We Wanted to Achieve

Our main objectives were:

- To create a 3D representation of the Solar System.
- To bring the Solar System into an Augmented Reality environment.
- To show the planets and their orbital movements.
- To include moons and their movements.
- To allow users to select and explore individual planets.
- To provide controls for zooming and following planets.
- To make the simulation interactive through different controls.
- To build and test the application on an Android smartphone.

Technologies We Used

Here are the main technologies and tools used in our project:


Unity -  To develop the application and create the 3D environment 
C# -  To write the scripts and handle application functionality 
AR Foundation - To implement the Augmented Reality features 
ARCore - To support Augmented Reality on Android devices 
Android - As our target platform 

Unity Version:'ProjectSettings/ProjectVersion.txt'

Package Versions:'Packages/manifest.json' & 'Packages/packages-lock.json'

Features of Our Application

Some of the main features we implemented are:

- Solar System: A 3D representation of the Sun and planets.
- Planetary Movement: Planets rotate and move along their respective orbits.
- Moons: Includes moons and their orbital movements.
- Planet Selection: Users can tap on planets to select them.
- Zoom and Follow: Users can zoom in and follow a selected planet.
- Planet Information: Displays information about the selected celestial body.
- Simulation Controls: Users can modify available parameters such as radius, mass and orbital speed.
- Pause and Resume: Allows users to pause and continue the simulation.
- Reset and Overview: Users can reset the simulation and return to the overall view.
- Android Application: The project has been built and tested on a physical Android smartphone.

Project Folder Structure

We have organised our scripts into different folders based on their functionality, so that the project is easier to understand and work with.

ARSolarSystem/
│
├── Assets/
│   ├── Scenes/
│   │   └── SampleScene.unity
│   │
│   └── SolarSystem/
│       └── Scripts/
│           ├── Core/
│           │   ├── PlanetData.cs
│           │   ├── SolarSystemBuilder.cs
│           │   └── SolarSystemManager.cs
│           │
│           ├── Interaction/
│           │   ├── CelestialInfo.cs
│           │   ├── PlanetSelectionController.cs
│           │   ├── SolarSystemInputController.cs
│           │   └── SolarSystemZoomController.cs
│           │
│           ├── Moons/
│           │   └── MoonOrbit.cs
│           │
│           ├── Planets/
│           │   ├── PlanetOrbit.cs
│           │   └── PlanetSpin.cs
│           │
│           └── UI/
│               └── SolarSystemUIController.cs
│
├── Packages/
├── ProjectSettings/
└── README.md


Scripts and Their Purpose

We have separated the C# scripts according to the tasks they handle.

PlanetData.cs - Stores the data related to planets. 
SolarSystemBuilder.cs - Handles the creation of the Solar System. 
SolarSystemManager.cs - Manages the overall Solar System functionality.
CelestialInfo.cs - Handles information related to celestial bodies. 
PlanetSelectionController.cs - Handles the selection of planets. 
SolarSystemInputController.cs - Handles user input. 
SolarSystemZoomController.cs - Handles zooming and camera-follow functionality. 
MoonOrbit.cs - Controls the orbital movement of moons. 
PlanetOrbit.cs - Controls the orbital movement of planets. 
PlanetSpin.cs - Controls the rotation of planets. 
SolarSystemUIController.cs - Handles the user interface and simulation controls. 

How to Run the Project

If you want to open and run our project on your computer, follow these steps.

Requirements
- Unity Hub
- The Unity Editor version specified in 'ProjectSettings/ProjectVersion.txt'
- Android Build Support (if building for Android)
- A compatible Android smartphone for testing the AR application

Opening the Project in Unity
1. Clone or download this repository from GitHub.
2. Open Unity Hub.
3. Click on 'Add Project from Disk'.
4. Select the downloaded 'ARSolarSystem' folder.
5. Open the project using the required Unity version.
6. Wait for Unity to import the project files and load the required packages.
7. Open 'Assets/Scenes/SampleScene.unity'.
8. Press Play to run the project in Unity.

Building and Running on Android

To run the application on an Android smartphone:
1. Open the project in Unity.
2. Go to 'File → Build Profiles' (or Build Settings, depending on the Unity version).
3. Select Android as the target platform.
4. Make sure Android Build Support is installed.
5. Check that the required AR Foundation and ARCore packages are configured.
6. Connect an ARCore-supported Android smartphone.
7. Enable USB debugging on the phone.
8. Build and run the application.

The application requires camera permission to access the smartphone camera and provide its AR functionality.

How to Use the Application

Once the application is installed:

1. Open the application on your Android smartphone.
2. Allow camera permission when prompted.
3. Explore the Solar System through the application.
4. Tap on a planet to select it.
5. Use the zoom and follow controls to explore the selected planet.
6. View the information displayed for the selected celestial body.
7. Try the available simulation controls to change the parameters.
8. Use the Pause, Resume and Reset options whenever required.

Assets and References

We have used Unity packages and other resources as part of the development process. The relevant sources and licences should be acknowledged below.


AR Foundation : https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@latest 
ARCore XR Plugin : https://docs.unity3d.com/Packages/com.unity.xr.arcore@latest 
Other 3D models, textures and assets Add the original asset names and source links here. 

We will include the original source links and applicable licences for all third-party assets used in the project.

Testing

We tested the project in the Unity Editor and also built and ran it on a physical Android smartphone.

During testing, we checked:

- Whether the application launches correctly.
- Camera access and AR functionality.
- Solar System visualisation.
- Planet selection.
- Zooming and camera-follow functionality.
- Display of planet information.
- Simulation controls.
- Pause, Resume and Reset functionality.

GitHub Repository

We have uploaded the Unity project to GitHub so that our team members and others can access the project files and work with the code.

Repository Link: https://github.com/roopeshkarnam/Immersive-Technology-Project-

The repository contains the project assets, C# scripts, scene files, packages and Unity project settings.

Project Details

- Project Name:AR Solar System Explorer
- Course:Foundations of Immersive Technology
- University:Mahindra University
- Platform:Android
- Development Tool:Unity
- Programming Language:C#

