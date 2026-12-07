# HD-POL-01: Help Desk Information Security Policy

*Wellspring University, Directorate of ICT. Version 1.2, January 2027. A synthetic policy written for
WSU-COS 108 (track B). It is not a real university document.*

## 1. Purpose

The help desk stores the names, e-mail addresses and problems of students and staff. This policy says who may see
and change that information, what must never be stored, and how long records are kept.

## 2. Roles

| Role | Who |
|---|---|
| Reporter | any student or member of staff who logs a request |
| Technician | Works Department and ICT technicians |
| Supervisor | the help desk supervisor and their deputy |
| Auditor | the internal auditor, read-only |

## 3. Access

Each role may do only what the table allows. Anything not listed is refused (deny by default).

| Permission | Reporter | Technician | Supervisor | Auditor |
|---|:-:|:-:|:-:|:-:|
| LogRequest: log a new request | yes | yes | yes | - |
| ViewOwn: see their own requests | yes | yes | yes | - |
| ViewAll: see every request | - | yes | yes | yes |
| Assign: assign a technician | - | - | yes | - |
| WorkOn: start, resolve, reopen | - | yes | yes | - |
| Close: close a resolved request | - | - | yes | - |
| Cancel: cancel a request | - | - | yes | - |
| Export: copy data out of FixIt | - | - | yes | yes |
| ViewEmails: see full e-mail addresses | - | - | yes | - |

## 4. What must not be stored

4.1 A request must not contain a password, passcode or PIN. Technicians never need one; a user who needs a reset
is sent to the ICT service desk in person.

4.2 A request must not contain a phone number. Technicians reply by e-mail.

4.3 FixIt must refuse such a description and tell the user why, before anything is saved.

## 5. Retention

A request that has been closed or cancelled for 12 months or more must be deleted. Each quarter the supervisor
produces the list of requests due for deletion.

## 6. Handover and export

6.1 Whenever data leaves FixIt (an export, a report, a handover to another team or system) e-mail addresses must be
masked, except in an export made by the Supervisor for help desk use.

6.2 A masked address shows the first character and the domain only, for example `a***@wellspring.edu.ng`. The
number of stars must not show the length of the name.

6.3 A handover pack contains: the masked requests, the access table, and the retention list.

## 7. Users must be told

Every user must be able to read a short notice that says what FixIt stores about them, why, who can see it and for
how long (the user notice, written in Practical 10).
