# Simple simulator application and management application

I divided the implementation into 4 main projects.

# Model

This project contains my models of the data the applications work with.

The reason for not using the classes generated from .proto directly is that
it makes the code working with my model classes completely independent of the .proto contract.
This allows the .proto contract to change without having to modify each individual class.
It is sufficient to only modify the classes providing the mapping (see [Serializer](#serializer)).

# Serializer

The purpose of this project is to create an abstraction over data serialization and deserialization.
Other parts of the code can simply use the exposed `EntitySerializer` and `Converter` classes.

## Converter

Fulfills the role of a mapper.

Maps classes from [Model](#model) to generated classes and vice versa.

# Simulator

The simulator application creates two tasks - a simulation thread and an observer thread.

The main classes are:

- `Simulation`
  - is responsible for simulation of entities
- `Observer`
  - observes the `Simulation` and sends the updates to a `Transmitter`
- `Transmitter`
  - sends serialized bytes over the network

> **Note:** see [diagram](#diagram)

## Features

I implemented the extended version - the simulation supports multiple entities and also the controllable entity.

On start there are 4 entities - `BrownianParticle`, `DyingEntity`,
`VolatileEntity`, `AssignmentEntity` and `ControllableEntity`.

- `BrownianParticle`
  - moves randomly in space along all 3 axes ([Wiki](https://en.wikipedia.org/wiki/Brownian_motion))
- `DyingEntity`
  - the entity dies after the specified time-to-live
- `VolatileEntity`
  - the entity evaporates after the specified time-to-live (which doesn't send Deactivated ESU)
- `AssignmentEntity`
  - implemented as the assignment described
- `ControllableEntity`
  - up arrow for positive X
  - down arrow for negative X
  - right arrow for positive Y
  - left arrow for negative Y
  - spacebar for positive Z
  - C for negative Z

There can be a lot more done, it's a simulation, the possibilities are almost endless.

## Simulator.Tests

Testing project for [Simulator](#simulator).
The project uses NUnit and Moq.

Due to the lack of time and already high level of over-engineering, this projects tests only `AssignmentEntity`.

# Management

The management application creates two tasks - a receiver thread and a display thread.

The main classes are:

- `EntityUpdates`
  - holds received updates and provides a summary
- `Receiver`
  - listens for ESUs and updates `EntityUpdates` accordingly
- `Display`
  - periodically displays `EntityUpdates` summary

> **Note:** see [diagram](#diagram)

# Diagram

```text
                 SIMULATOR                                           MANAGEMENT
                 ╔═════════╗                                         ╔═════════╗
                 ║ Program ║                                         ║ Program ║
                 ╚════╤════╝                                         ╚════╤════╝
                  v builds v                                          v builds v
               ╔══════╧══════╗                                     ╔══════╧══════╗
               ║ Application ║                                     ║ Application ║
               ╚══════╤══════╝                                     ╚══════╤══════╝
                   v runs v                                            v runs v
       ┌──────────────┴──────────────┐                                    │
  ┌────┴───┐                    ┌────┴───┐                                │
  │ Thread │                    │ Thread │                                │
╔═╧════════╧═╗                ╔═╧════════╧═╗                              │
║ Simulation ║ <- observes <- ║  Observer  ║                       ┌──────┴───────┐
╚════════════╝                ╚══════╤═════╝                  ┌────┴───┐     ┌────┴───┐
                                  v uses v                    │ Thread │     │ Thread │
                              ╔══════╧══════╗               ╔═╧════════╧═╗ ╔═╧════════╧═╗
                              ║ Transmitter ║ -> network -> ║  Receiver  ║ ║  Display   ║
                              ╚═════════════╝               ╚════════════╝ ╚════════════╝
                                                            |     ╔═══════════════╗     |
                                                       updates -> ║ EntityUpdates ║ <- reads
                                                                  ╚═══════════════╝
```

# How to run

Application can be gracefully stopped with CTRL+C (it takes a moment).

## Simulator

The [Simulator](#simulator) application:

```ps
cd .\Simulator\
dotnet run
```

The application is configured via `appsettings.json`.

> **Note:** Transmitter targets port 30000 by default.

## Management

The [Management](#management) application:

```ps
cd .\Management\
dotnet run <hostname> <port>
```

The application is configured via `appsettings.json`.
