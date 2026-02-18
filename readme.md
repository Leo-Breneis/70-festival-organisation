# Assignment: "Beat-Sync" Festival Management System

## 1. Project Overview
The goal of this assignment is to develop a festival management system. You will focus on building a robust backend that enforces complex business rules, an importer for external data, and a frontend for managing artists and their schedules.

### Tech Stack Focus

The following order of implementation is recommended but not mandatory. The Focus should be on the Business Logic. The Importer is not as important and is more of an extra than a necessity

* **Web API:** Implementing data modification and validation.
* **Business Logic:** Ensuring the festival schedule is realistic and legally compliant.
* **Business Logic Tests:** Use the provided starter tests in `AppServicesTests` to cover the logic with unit tests.
* **Frontend:** Integrating existing components with the new API endpoints.
* **Importer:** Processing structured data from a single file

---

## 2. Data Models
All entities use **GUIDs** as primary identifiers and are given in your starter code.

### Artist
| Property | Type | Description |
| :--- | :--- | :--- |
| `id` | `Guid` | Unique Identifier |
| `name` | `string` | The artist's stage name |
| `adult` | `bool` | Whether the artist is 18+ |
| `description`| `string` | Artist bio/info |

### Stage
| Property | Type | Description |
| :--- | :--- | :--- |
| `id` | `Guid` | Unique Identifier |
| `name` | `string` | Name of the stage (e.g., "Main Stage", "Blue Tent") |

### Event
| Property | Type | Description |
| :--- | :--- | :--- |
| `id` | `Guid` | Unique Identifier |
| `type` | `Enum` | `soundcheck`, `performance`, or `featuring-performance` |
| `artist` | `Artist` | The linked Artist object |
| `artistid` | `Guid` | Foreign Key to Artist |
| `begin` | `DateTime` | Start of the slot |
| `end` | `DateTime` | End of the slot |
| `stage` | `Stage` | The linked Stage object |
| `stageid` | `Guid` | Foreign Key to Stage |

---

## 3. Requirements

### Web API
* **Existing:** `GET` endpoints for all entities.
* **To Implement:**
    * `POST /artists`: Create a new artist.
    * `PATCH /events/{id}`: Update an event's timing, type, or stage. 
    * **Note:** This endpoint must validate all business logic rules before saving.

### Data Importer
* Create a service that reads a single file (JSON) containing a list of artists and their respective events.
* The importer should gracefully handle duplicates and ensure data integrity.

### Frontend
* **Existing:** An "Artists List" view.
* **To Implement:**
    * **Artist Detail Page:** Display artist info and allow editing (`PATCH`).
    * **Logic Integration:** Ensure the UI displays error messages if the "Non-Trivial Logic" is violated during an update.

---

## 4. Non-Trivial Business Logic
**The system must enforce the following rules during import and updates: (make sure that this is enforced on the importer, as well as the PATCH on an event)**

### Stage & Logistics
* **Artist Collision:** An artist cannot be at two different stages at the same time. (mind the featuring-performances)
* **Stage Changeover:** On any given stage, there must be at least **15 minutes** of "empty" time between events for technical reconfiguration.
* **Artist Recovery:** An artist must have at least **60 minutes** of rest between performances. (mind featuring-performances)

#### Optional Extra (not part of the assignment)
* **Festival Efficiency:** Calculate an efficiency score based on how well-distributed events are across stages. Fewer simultaneous stage switches = better score.


### Soundcheck Protocol
* **Mandatory Soundcheck:** Every `performance` must be preceded by a `soundcheck` which has to be not more than 12 hours before the performance.
* **Sequence:** The soundcheck must end before the performance begins.
* **Duration:** Every soundcheck must last at least **30 minutes**.

### Legal & Safety Constraints
* **Festival Hours:** No event may start before **10:00 AM** or end after **03:00 AM** 
