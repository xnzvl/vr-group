# 1 Simple simulator application and management application

Implement two console applications for simple simulation of entities and their management communicating over UDP datagrams:

* [Simple simulator application](#11-simple-simulator-application) - Simulating entity position in 3D vector space.
* [Simple management application](#12-simple-management-application) - Receiving simulated entity information and displaying information about active simulation in console.

The applications shall communicate using the [Simple Simulation Protocol](#2-simple-simulation-protocol-ssp) written in `Protobuf` (.proto) specification.

Both applications shall use configurable network settings, with loopback interface as defaults. The simulator's destination address and port must match the management application's listening configuration. For simple use, use localhost address (127.0.0.1).

## 1.1 Simple simulator application

Implement console application that will be responsible for simulating entity position in 3D vector space (positive X - `front`, positive Y - `right`, positive Z - `up`).

Application shall implement two threads:

* Simulation thread (50Hz default update rate). Thread will be responsible for calling `void Update(double delta)` method of the simulated entity object for updating entity state.
* Networking thread. Thread will be responsible for sending state of simulated entity via `Entity State Update PU`, according to the [2.2.1.1 Entity State Update PU Transmission Rules](#2211-entity-state-update-pu-transmission-rules).

Simulation will be simple moving of entity in 2D plane `(X, Y)`, where `Z` coordinate will be neglected and set to `0`.
Position and velocity shall be represented using the [`2.3.3 Vector Record`](#233-vector-record).

Simulate movement of the entity, where its velocity is set randomly (basic version) or keyboard (advanced version).

Every two seconds, randomly select one velocity component (`x` or `y`) and assign it a random value in the range $<-1.0,1.0>$ every two seconds.
Every ten seconds, enter a stationary period lasting five seconds, during which both velocity components are set to zero.

Manual entity movement will read cursor keys (up, down, left, right) and affect velocity of entity in following way:

* up - increase `x` by `1.0` up to `1.0`
* down - decrease `x` by `1.0` up to `-1.0`
* left - decrease `y` by `1.0` up to `-1.0`
* right - increase `y` by `1.0` up to `1.0`

The `Update` method will be responsible for calculation of new position based on previous position and actual velocity.

Calculate position using this formula:

$$\mathbf{p}_{t+\Delta t} = \mathbf{p}_t + \mathbf{v}_t \Delta t$$

> where:
> * $\mathbf{p}_{t+\Delta t}$ is calculated new position.
> * $\mathbf{p}_t$ is the current position.
> * $\mathbf{v}_t$ is the current velocity.
> * $\Delta t$ is the elapsed simulation time in seconds.

The application shall implement the `Simple Simulation Protocol` for each simulated entity and shall transmit the entity's current `Entity ID`, `IsActive`, `IsMoving`, `Position`, `Velocity`, and `Marking` using the [2.2.1 Entity State Update PU](#221-entity-state-update-pu).
 
Other properties have their logic, see below.

Entity State Update PUs shall be transmitted according to the [2.2.1.1 Entity State Update PU Transmission Rules](#2211-entity-state-update-pu-transmission-rules).

When closing the simulation application, one final `Entity State Update PU` should be issued with the `IsActive` field set to `Deactivated (2)` for each simulated entity.

---

## 1.2 Simple management (receiving) application

Implement secondary simple console application, that will be receiving `SSP` Protocol Units messages over UDP on specified network interface/address and port, writing to console currently simulated entities on network on the same exercise.

Application then will be listening on the specified network interface (or IP address) and port for incoming [`2.2.1 Entity State Update PU`](#221-entity-state-update-pu) messages.
Network interface (or IP address) and port should be provided from command line parameters.

The application shall receive `SSP` Protocol Units over UDP and displaying the current state of simulated entity or all simulated entities identified by their unique Entity ID (for extended variant).

When an Entity State Update PU for a previously unknown Entity ID is received, the application shall notify the user that a new entity has entered the simulation, including its Entity ID and Marking.

Application will periodically (once per second) write/update information about the entity (based on current [`2.2.1 Entity State Update PU`](#221-entity-state-update-pu) data) into console output:

* Entity ID
* Marking
* Position
* Indication whether the entity is stationary or moving, based on the `IsMoving` field of the `Entity State Update PU`.

Example displaying information into console (the output format is not strictly defined):

```text
EntityID (5.100), Pos (1.0; 5.0; 0.0), IsMoving (true), Marking [Alpha četa M536]
```

When an Entity State Update PU is received with the Entity IsActive field set to `Deactivated (2)`, the application shall notify the user that the entity has left the simulation and shall remove the entity from the list of active entities.
The entity shall be removed from the list of active entities also if no periodical `Entity State Update PU` is received for given period of time `TIMEOUT_ESU (5s)`.

---

## 1.3 Implementation requirements

The implementation shall provide a working end-to-end simulation using the Simple Simulation Protocol (`SSP`).

**Simple simulator application**

* Simulate one entity in a 2D plane using 3D position and velocity vectors, with the Z coordinate fixed at zero.
* Update the entity position using its current velocity and the elapsed simulation time.
* Generate movement inputs randomly, including periods of movement and periods without movement.
* Maintain the entity's unique `Entity ID`, marking, position, and velocity.
* Transmit `Entity State Update PU` over UDP according to the SSP transmission rules.

**Simple management application**

* Receive Entity State Update PUs over UDP.
* Identify entities by their unique Entity IDs.
* Display the Entity's ID, marking, position, and movement state in the console.
* Periodically refresh the displayed entity information.

**General requirements**

* Implement both console applications in `C#` using `.NET 9` or `.NET 10`.
* Use the supplied SSP protobuf definition as the basis for communication.
* Provide the minimum configuration needed to run both applications.
* Demonstrate that the management application can receive and display an entity simulated by the simulator application.
* Provide short `README.md` describing the applications.

**Note**

* For serialization/deserialization of protobuf messages use `.NuGet` [`protobuf-net`](https://www.nuget.org/packages/protobuf-net) or [`Grpc.Tools`](https://www.nuget.org/packages/grpc.tools/) or similar package. You can also compile the `.proto` files  using the [`Protobuf Compiler`](https://protobuf.dev/installation/) manually if necessary.
* You can use any `.NuGet` or other publicly available package/library if needed.
* Implementation of any GUI is not required.
* Implementation of any form of 2D/3D rendering is not required.
* Implementation of collision and terrain model is not required.
* You can use AI assistance - document significant AI-assisted decisions.

**Optional enhancement and function ideas**

You may optionally implement the following enhancements:

* **Testing:** Implement simple unit tests for the network communication, protocol validation, and other important behavior.
* **Multiple Entities Simulation:** Support simulation of multiple entities with unique `Entity IDs` whitin single instance.
* **Keyboard input:** Support keyboard input for controlling entity movement.
* **Additional PU messages:** Define and implement custom PU messages such as starting/pausing the simulation, teleportation...
* **Graceful shutdown:** Stop simulation and networking threads cleanly, release resources, and deactivate entities where appropriate.
* **Advanced architecture:** Introduce additional abstractions or design patterns where they provide a clear benefit to maintainability or extensibility (such as Dependency Injection, Logging...).
* **Custom idea:** Any individual enhacement that comes to mind.

---

# 2 Simple Simulation Protocol documentation (SSP)

Simple Simulation Protocol (SSP) is a network protocol used to exchange real-time simulation data between distributed simulators, systems and simulation entities. It defines `Protocol Units` (PUs) for communicating information such as entity state.

Protocol is defined using [`Protocol Buffers`](https://protobuf.dev), with message structures specified in. proto files. For more information, see the [Proto3 Language Guide](https://protobuf.dev/programming-guides/proto3/).

Each PU shall be put in `Protocol Unit` message envole containing one of defined PU message.

## 2.1 General Protocol Rules

SSP uses UDP datagrams for communication and, by default, operates on port `30000`.

### 2.1.1 Protocol Unit validation

Each received UDP datagram shall be deserialized as a `ProtocolUnit` message. The receiving application shall validate the following conditions before processing the procotol unit:

* The `ProtocolUnit` shall contain a `PUHeader`.
* The `ProtocolUnit` shall contain exactly one supported payload message.
* The `PUHeader.PUType` value shall correspond to the type of the payload message. For example, if the payload is `EntityStateUpdate`, `PUHeader.PUType` shall be `PU_TYPE_ENTITY_STATE_UPDATE`.
* The protocol version shall be supported by the receiving application.
* The prococol unit shall not be processed if deserialization fails, the header or payload is missing, the payload type does not match the PU type, or the protocol version is unsupported.

The receiving application shall discard invalid protocol units without updating the state of the affected entity.

### 2.1.2 Simulation Exercise

A simulation exercise consists of one or more simulations that are interfaced via a network to support an activity that required `SSP` distributed simulation environment.

The following general requirements shall apply to a `SSP` exercise and to `SSP` simulations:

* A single Exercise Identifier shall be used to denote those simulations that are participating in the same activity, such as participating in the same simulation exercise.
* If simulation is represented as an entity, an [2.3.2 Simulation Address Record](#232-simulation-address-record) shall be assigned and appropriate entity-related PUs issued for it.
* No two entities shall have the same simulation address.

## 2.2 Protocol Units for SSP

### 2.2.1 Entity State Update PU

The Entity State Update PU shall communicate information about an entity's state. This information shall contain the state required by a receiving simulation application to represent the issuing entity within its simulation.

#### 2.2.1.1 Entity State Update PU Transmission Rules

The `Entity State Update PU` shall be issued according to the following rules:

* For a stationary entity, an `Entity State Update PU` shall be issued at least once per two seconds (`HEARTBEAT_ESU (2s)`).

* For a moving entity, an `Entity State Update PU` shall be issued at intervals of 50 milliseconds (`MINIMUM_INTERVAL_ESU (50ms)`), corresponding to a maximum update rate of 20 updates per second.

* If an entity ceases to exist in the synthetic environment a final `Entity State Update PU` shall be issued with the `Entity IsActive` field set to `Deactivated (2)`.
The simulator responsible for the entity shall not send any additional `Entity State Update PU` after it's deactivation.

* If the receiving simulation does not receive `Entity State Update` for an `Active (1)` entity, it should remove the entity after `TIMEOUT_ESU (5s)` from its currently listed active entities.

Example:

```text
Stationary:
    ─────┬─────────[2 s]──────────┬──────────[2 s]──────────┬──────
        ESU                      ESU                       ESU

Moving:
    ──[50 ms]──┬──[50 ms]──┬──[50 ms]──┬──[50 ms]──┬──────
              ESU         ESU         ESU         ESU
```

#### 2.2.1.2 Information contained in the Entity State Update PU

The Entity State Update PU shall contain the following information:

* PU Header containing metadata (protocol version, PU type, and exercise identifier)
* Identification of the entity that issued the PU
* Information about the location of the entity in the simulated world, including:
  * Position
  * Velocity
  * Activity State
  * Indication if entity is moving or is stationary
* Marking of the Entity

| Field Name | Data Type | Comment |
|:---------- |:--------- |:------- |
| PU Header | [2.3.1 PU Header Record](#231-pu-header-record) | This field shall contain data common to all SSP PUs. |
| Entity ID | [2.3.2 Simulation Address Record](#232-simulation-address-record) | Unique identification of the entity in Simulation. |
| IsActive | [2.4.2 Entity IsActive Enumeration](#242-entity-isactive-enumeration) | Indication that the entity is live in simulation. Active live entity in simulation shall set this field to the `Active (1)` value. Setting this field to the `Deactivated (2)` state indicate, that the entity is left the simulation. For an entity that left the simulation, no additional Entity State Update PU shall be issued. |
| IsMoving | [2.4.3 Entity IsMoving Enumeration](#243-entity-ismoving-enumeration) | Indication that the entity is `Moving (2)` - entity have at least one velocity component set to non-zero or is `Stationary (1)` - entity's velocity is zero.  |
| Entity Position | [2.3.3 Vector Record](#233-vector-record) | Entity's physical location in the simulated world. |
| Entity Velocity | [2.3.3 Vector Record](#233-vector-record) | Entity's linear velocity in the simulated world. |
| Marking | UTF-8 string | Name of the entity in simulation. |

#### Note

> For some properties just generate some random values, but keep them the same for entire life of the entity instance:  
> * EntityID - First number is usualy ID of the Computer/Host/Application that is responsible for simulating the entity. Second number is usualy unique ID of the entity whittin the SimHost number (see [2.3.2 Simulation Address Record](#232-simulation-address-record)).
> * Marking - Name of the entity, for example: "`Alpha M77`", "`Beta B42`".

---

## 2.3 Record definitions

### 2.3.1 PU Header Record

A PU Header shall be the first part of each PU and shall contain data common to all PUs.

PU Header shall contain the following information:

* _Protocol Version_. This field shall specify the version of the protocol used in this PU and shall be specified by an [2.4.1 Protocol Version Enumeration](#241-protocol-version-enumeration).
* _PU Type_. This field shall specify the type of PU message specified by an [2.4.4 PU Type Enumeration](#244-pu-type-enumeration).
* _SSP Exercise identification_. This field shall specify the exercise to which the PU pertains and shall be represented by a 32-bit unsigned integer value.

| Field Name | Data Type |
|:---------- |:--------- |
| Protocol Version | [2.4.1 Protocol Version Enumeration](#241-protocol-version-enumeration) |
| PU Type | [2.4.4 PU Type Enumeration](#244-pu-type-enumeration) |
| Exercise Identifier | 32-bit unsigned integer |

### 2.3.2 Simulation Address Record

This record identifies a unique simulated entity.

| Field name | Data type | Description |
|:---------- |:--------- |:----------- |
| Simhost Number | 32-bit unsigned integer | The unique installation, such as a single simulation computer. |
| Entity Number | 32-bit unsigned integer | The unique designation of each entity simulated within a Simhost. |

For example, a simulation application consists of three simulated installations:

* `SIMHOST-1`  (Simhost Number: 1) simulating two entities:
  * `ENTITY-1` (Entity Number: 1) - Simulation Address (1.1)
  * `ENTITY-2` (Entity Number: 2) - Simulation Address (1.2)
* `SIMHOST-2`  (Simhost Number: 2) simulating one entity:
  * `ENTITY-1` (Entity Number: 1) - Simulation Address (2.1)
* `SIMHOST-3`  (Simhost Number: 3) simulating four entities:
  * `ENTITY-1` (Entity Number: 1) - Simulation Address (3.1)
  * `ENTITY-2` (Entity Number: 2) - Simulation Address (3.2)
  * `ENTITY-3` (Entity Number: 3) - Simulation Address (3.3)
  * `ENTITY-4` (Entity Number: 4) - Simulation Address (3.4)

Each simulated entity is uniquely identified in simulation with combination of Simhost Number and Entity Number.

---

### 2.3.3 Vector Record

Vector values such as entity position, linear velocity, and linear acceleration shall be represented using a Vector Record.

| Field name | Data type | Description |
|:---------- |:--------- |:----------- |
| X | 64-bit floating point number [IEEE 754 standard*](#-note) | First component of the vector data `(X)` |
| Y | 64-bit floating point number [IEEE 754 standard*](#-note)  | Second component of the vector data `(Y)` |
| Z | 64-bit floating point number [IEEE 754 standard*](#-note)  | Third component of the vector data `(Z)` |

#### (*) Note

> In C#, a 64-bit IEEE 754 floating-point value is represented by the `double` data type.

---

## 2.4 SSP Enumerations

This section contains definition of enumerations used in SSP protocol.

### 2.4.1 Protocol Version Enumeration

| Value | Description |
|:-----:|:----------- |
| 0 | Not applicable |
| 1 | SSP version 1.0 |

### 2.4.2 Entity IsActive Enumeration

| Value | Description |
|:-----:|:----------- |
| 0 | Unspecified |
| 1 | Active |
| 2 | Deactivated |

### 2.4.3 Entity IsMoving Enumeration

| Value | Description |
|:-----:|:----------- |
| 0 | Unspecified |
| 1 | Stationary |
| 2 | Moving |

### 2.4.4 PU Type Enumeration

| Value | Description |
|:-----:|:----------- |
| 0 | Other |
| 1 | Entity State Update |
| 2 | Set Data |
| 3 | Start/Resume |
| 4 | Stop/Freeze |
| 5 | Acknowledge |
