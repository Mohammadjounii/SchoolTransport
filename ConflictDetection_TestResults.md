# Conflict Detection – Test Results
**Task 10 | School Transportation System**
**Run date:** 2026-05-31
**Tester:** Automated (xUnit + Moq)
**Test project:** `SchoolTransport.Tests`
**Test file:** `ConflictDetection/BusRouteAssignmentConflictTests.cs`

---

## Summary

| Result | Count |
|--------|-------|
| ✅ Passed | 12 |
| ❌ Failed | 0 |
| ⏭ Skipped | 0 |
| **Total** | **12** |
| Execution time | 0.97 s |

**All 12 conflict scenarios were correctly blocked by the system.**

---

## Test Cases

### TC-01 — Bus ID does not exist
| Field | Detail |
|---|---|
| Input | `BusId = 99` (non-existent), `RouteId = 1` |
| Expected | `ArgumentException` thrown, message contains `"99"` |
| Database write | None (`AddAsync` never called) |
| **Result** | ✅ **PASSED** |

---

### TC-02 — Bus status is Maintenance
| Field | Detail |
|---|---|
| Input | Bus `BUS-002` with `Status = Maintenance`, valid route |
| Expected | `InvalidOperationException` thrown, message contains `"Maintenance"` |
| Database write | None |
| **Result** | ✅ **PASSED** |

---

### TC-03 — Bus status is Retired
| Field | Detail |
|---|---|
| Input | Bus `BUS-003` with `Status = Retired`, valid route |
| Expected | `InvalidOperationException` thrown, message contains `"Retired"` |
| Database write | None |
| **Result** | ✅ **PASSED** |

---

### TC-04 — Route ID does not exist
| Field | Detail |
|---|---|
| Input | Active bus, `RouteId = 99` (non-existent) |
| Expected | `ArgumentException` thrown, message contains `"99"` |
| Database write | None |
| **Result** | ✅ **PASSED** |

---

### TC-05 — Route is inactive
| Field | Detail |
|---|---|
| Input | Active bus, route `Route-2` with `IsActive = false` |
| Expected | `InvalidOperationException` thrown, message contains `"inactive"` |
| Database write | None |
| **Result** | ✅ **PASSED** |

---

### TC-06 — Bus already assigned to another route
| Field | Detail |
|---|---|
| Input | Bus `BUS-001` already on `Route-1`, admin tries to assign it to `Route-2` |
| Expected | `ConflictException` thrown, message names both the bus plate and the existing route |
| Database write | None |
| **Result** | ✅ **PASSED** |
| Error message sample | *"Bus 'BUS-001' is already assigned to route 'Route-1' (Assignment ID: 99). Deactivate that assignment before creating a new one."* |

---

### TC-07 — Route already has a different bus assigned
| Field | Detail |
|---|---|
| Input | `Route-1` already served by `BUS-001`, admin tries to assign `BUS-002` to it |
| Expected | `ConflictException` thrown, message names both the route and the existing bus |
| Database write | None |
| **Result** | ✅ **PASSED** |
| Error message sample | *"Route 'Route-1' already has bus 'BUS-001' assigned to it (Assignment ID: 99). Deactivate that assignment before creating a new one."* |

---

### TC-08 — Same bus re-assigned to the same route it already serves
| Field | Detail |
|---|---|
| Input | Bus `BUS-001` already on `Route-1`, admin tries to assign `BUS-001` to `Route-1` again |
| Expected | `ConflictException` thrown (bus conflict fires first) |
| Database write | None |
| **Result** | ✅ **PASSED** |

---

### TC-09 — All checks pass, assignment is created (happy path)
| Field | Detail |
|---|---|
| Input | Active bus with no assignment, active route with no assignment |
| Expected | Assignment saved, DTO returned with correct plate, route name, `IsActive = true` |
| Database write | `AddAsync` called exactly once |
| **Result** | ✅ **PASSED** |

---

### TC-10 — Deactivate a non-existent assignment
| Field | Detail |
|---|---|
| Input | `AssignmentId = 999` (does not exist) |
| Expected | Returns `false`, no DB write |
| **Result** | ✅ **PASSED** |

---

### TC-11 — Deactivate an already-inactive assignment
| Field | Detail |
|---|---|
| Input | Assignment `ID = 5` with `IsActive = false`, `EndedAt` set |
| Expected | `InvalidOperationException` thrown, `UpdateAsync` never called |
| **Result** | ✅ **PASSED** |

---

### TC-12 — Guard execution order verified
| Field | Detail |
|---|---|
| Input | Retired bus AND non-existent route (two problems at once) |
| Expected | Bus status error surfaces first; route lookup is never executed |
| Verified | `IRouteRepository.GetByIdAsync` was never called (confirmed via mock verification) |
| **Result** | ✅ **PASSED** |

---

## Conflict Detection Layers

All conflicts are blocked at **two independent layers**:

| Layer | Mechanism | When it fires |
|---|---|---|
| **Application** | `AssignmentService.CreateAsync` guards | Before any DB call — returns a clear error message to the admin |
| **Database** | Filtered unique indexes on `BusRouteAssignments` | Last-resort safety net for any race condition that bypasses the service |

The application layer was verified by these 12 test cases.
The database layer is enforced by the SQL Server schema constraints added in Task 01.

---

## Sign-off

| Item | Status |
|---|---|
| All conflict scenarios tested | ✅ |
| All blocked at application layer | ✅ |
| No DB writes on conflict | ✅ |
| Happy path verified | ✅ |
| Guard order verified | ✅ |
| Results documented | ✅ |
