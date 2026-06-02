Overview

This project is a grid-based puzzle game developed in Unity 6. The player routes colored luggage from spawn points to matching goal boxes using conveyor belts and interactive puzzle elements.

The objective is to ensure every luggage reaches its correct destination. If any luggage reaches the wrong goal box, the level ends in failure.

Core Gameplay

The game is built around a tile-based routing system.

Implemented Mechanics
Conveyor Belts
Direct luggage movement.
Can be rotated by clicking.
Free Path Tiles
Allow luggage to travel between conveyors.
Luggage continues moving in its current direction until another conveyor is reached.
Teleporters
Instantly transport luggage to a linked teleporter.
Luggage exits through a nearby conveyor.
Color Goals
Luggage must reach a goal box with the matching color.
Incorrect destinations trigger Game Over.
Blockers
Interactive barrier gates that can be opened or closed by clicking.
Included as an experimental puzzle element.

Architecture

The project follows a simple component-based architecture.

GameManager

Responsible for:

Win condition
Loss condition
Level progression
Restart functionality
UI management

Tradeoffs

Several tradeoffs were made to keep the project focused and achievable within the available time.

Grid-Based Movement

A grid-based system was chosen instead of a full physics solution.

Pros:

Easier to debug
Predictable movement
Better suited for puzzle gameplay

Cons:

Less flexible for complex path interactions


Improvements With More Time

If additional development time were available, I would improve the project in the following areas:

1. More Advanced Blocker System

The current blocker implementation is experimental.

Future improvements:

Reliable path reversal
Better integration with free path movement
Additional gate types

2. More Puzzle Elements

Examples:

Direction switches
Timed gates
One-way conveyors
Color filters
Conveyor speed modifiers

3. Audio
Conveyor sounds
Goal completion effects
Teleporter sounds
UI feedback
