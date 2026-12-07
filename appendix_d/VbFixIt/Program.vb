' WSU-COS 108 Application Design and Software Productivity Laboratory
' Appendix D: the first FixIt classes in Visual Basic (compare with ../CsFixIt)
Imports FixIt.Core

Module Program
    Sub Main()
        Dim created As New DateTime(2027, 3, 1, 9, 0, 0)
        Dim r As New ServiceRequest(7, Priority.Urgent, " lib-104 ", "Projector does not switch on", created)
        Console.WriteLine(r)
        Console.WriteLine($"Due by {r.Created + Sla.Allowed(r.Priority):yyyy-MM-dd HH:mm}")
        Console.WriteLine($"Overdue at 14:00? {r.IsOverdue(created.AddHours(5))}")
        Try
            Dim unused As New ServiceRequest(0, Priority.Low, "ENG-102", "Leak", created)
        Catch ex As ArgumentOutOfRangeException
            Console.WriteLine($"Refused: {ex.ParamName}")
        End Try
    End Sub
End Module
