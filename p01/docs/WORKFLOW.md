# FixIt: the service-request workflow

*WSU-COS 108, Practical 1. This is the specification the program is built from. Keep it up to date: when the
program and this page disagree, one of them is wrong.*

## 1. The problem

Students and staff report faults (a dead socket, a leaking tap, a projector that will not start) by e-mail, by
phone and in person. Reports are lost, nobody knows who is fixing what, and urgent jobs wait behind easy ones.
FixIt gives every report a number, a priority, a due time and a history.

## 2. Who uses it

| Who | What they do |
|---|---|
| Reporter (student or staff) | logs a request and follows it |
| Help desk officer | checks new requests, assigns a technician, closes resolved requests |
| Technician | starts work and records what was done |
| Supervisor | watches the queue, what is overdue, and the monthly figures |

## 3. What a request holds

| Field | Rule | Example |
|---|---|---|
| Number | given by FixIt, 1 upwards; shown as SR-0001 | SR-0042 |
| Category | Electrical, Plumbing, IT, Furniture or Cleaning | IT |
| Priority | Low, Normal, High or Urgent (or 1 to 4) | High |
| Location | room code: three letters, a dash, three digits | LIB-104 |
| Description | what is wrong, 10 to 300 characters | Projector does not switch on |
| Reported by | a @wellspring.edu.ng address | ada.obi@wellspring.edu.ng |
| Created | the time it was logged | 2027-03-01 09:00 |
| Due by | created + the time the priority allows (section 5) | 2027-03-02 09:00 |

## 4. The workflow

A request moves through these states. Any move not listed is refused.

| From | May move to | Who | Needs |
|---|---|---|---|
| New | Assigned, Cancelled | help desk | the technician's name / a reason |
| Assigned | InProgress, Cancelled | technician / help desk | / a reason |
| InProgress | Resolved | technician | a note saying what was done |
| Resolved | Closed, InProgress (reopened) | help desk | / a reason |
| Closed | nothing (final) | | |
| Cancelled | nothing (final) | | |

## 5. Service levels

| Priority | Must be resolved within |
|---|---|
| Urgent | 4 hours |
| High | 1 day |
| Normal | 3 days |
| Low | 7 days |

A request is **overdue** when it is still open (New, Assigned or InProgress) after its due time. Exactly on the due
time is not overdue.

## 6. Events

Whenever a request is logged or changes state, FixIt announces it. The console prints a line, the log keeps it, and
(from Practical 9) the store saves the book.
