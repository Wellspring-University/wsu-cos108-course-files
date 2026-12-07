' WSU-COS 108 Application Design and Software Productivity Laboratory
' Appendix D: the first FixIt classes in Visual Basic (compare with ../CsFixIt)
Namespace FixIt.Core
    ''' <summary>What kind of problem a request is about.</summary>
    Public Enum Category
        Electrical
        Plumbing
        IT
        Furniture
        Cleaning
    End Enum

    ''' <summary>How urgent a request is. Urgent is the highest.</summary>
    Public Enum Priority
        Low
        Normal
        High
        Urgent
    End Enum
End Namespace
