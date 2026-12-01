
# Planet Interaction and Selection System

## Contributor
Aredla Sai Charan Reddy

## Module Overview
This module covers planet selection and celestial
information management in the AR Solar System Explorer.

## Planet Selection
The selection system identifies celestial objects
when users interact with planets through touch input.

## Raycasting
Raycasting is used to detect objects in the direction
of the user's screen touch position.

## Celestial Information
Each celestial body has associated information,
including its name and description.

## Object Detection
Colliders are used to detect interactions with
planet GameObjects.

## Information Retrieval
The selected object's components are accessed to
retrieve its corresponding celestial information.

## Assigned Scripts

1. PlanetSelectionController.cs
2. CelestialInfo.cs

## Implementation Workflow

1. Receive user touch input.
2. Generate a ray from the camera.
3. Detect the selected celestial object.
4. Retrieve its information.
5. Display the corresponding information.

## Module Responsibilities
- Planet selection through touch.
- Raycasting and object detection.
- Celestial information management.
- Selected planet information retrieval.
