' WSU-COS 108 Application Design and Software Productivity Laboratory
' Appendix D: the first FixIt classes in Visual Basic (compare with ../CsFixIt)
Namespace FixIt.Core
    Public Class ServiceRequest
        Public ReadOnly Property Number As Integer
        Public ReadOnly Property Priority As Priority
        Public ReadOnly Property Location As String
        Public ReadOnly Property Description As String
        Public ReadOnly Property Created As DateTime

        Public ReadOnly Property Id As String
            Get
                Return $"SR-{Number:D4}"
            End Get
        End Property

        Public Sub New(number As Integer, priority As Priority, location As String,
                       description As String, created As DateTime)
            If number < 1 Then
                Throw New ArgumentOutOfRangeException(NameOf(number), "The request number must be 1 or more.")
            End If
            If String.IsNullOrWhiteSpace(location) Then
                Throw New ArgumentException("A location is required.", NameOf(location))
            End If
            Me.Number = number
            Me.Priority = priority
            Me.Location = location.Trim().ToUpperInvariant()
            Me.Description = description.Trim()
            Me.Created = created
        End Sub

        Public Function IsOverdue(now As DateTime) As Boolean
            Return Sla.IsOverdue(Priority, Created, now)
        End Function

        Public Overrides Function ToString() As String
            Return $"{Id} [{Priority}] at {Location}: {Description}"
        End Function
    End Class
End Namespace
