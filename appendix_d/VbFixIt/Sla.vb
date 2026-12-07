' WSU-COS 108 Application Design and Software Productivity Laboratory
' Appendix D: the first FixIt classes in Visual Basic (compare with ../CsFixIt)
Namespace FixIt.Core
    Public Module Sla
        ''' <summary>Urgent 4 hours, High 1 day, Normal 3 days, Low 7 days.</summary>
        Public Function Allowed(p As Priority) As TimeSpan
            Select Case p
                Case Priority.Urgent : Return TimeSpan.FromHours(4)
                Case Priority.High : Return TimeSpan.FromDays(1)
                Case Priority.Normal : Return TimeSpan.FromDays(3)
                Case Else : Return TimeSpan.FromDays(7)
            End Select
        End Function

        Public Function DueBy(p As Priority, created As DateTime) As DateTime
            Return created + Allowed(p)
        End Function

        Public Function IsOverdue(p As Priority, created As DateTime, now As DateTime) As Boolean
            Return now > DueBy(p, created)
        End Function
    End Module
End Namespace
