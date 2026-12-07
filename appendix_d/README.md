# Appendix D: C# and Visual Basic side by side

The same small part of FixIt (enums, the service levels and a shortened ServiceRequest) written twice.
Both programs print the same four lines.

```bash
dotnet run --project CsFixIt
dotnet run --project VbFixIt
```

Expected output:

```text
SR-0007 [Urgent] at LIB-104: Projector does not switch on
Due by 2027-03-01 13:00
Overdue at 14:00? True
Refused: number
```

WSU-COS 108 is taught in C#. Visual Basic is here so that you can read it when you meet it.
Note `Me.Number = number` in ServiceRequest.vb: Visual Basic ignores the case of names.
