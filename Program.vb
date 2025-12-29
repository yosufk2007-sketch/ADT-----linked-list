Imports System
Imports System.Drawing
Imports System.IO
Imports System.Numerics

Module Program

    Sub Main(args As String())
        Dim Horses(2) As Horse
        Horses(0) = New Horse("Beauty", 150, 72)
        Horses(1) = New Horse("Jet", 160, 65)

        Console.WriteLine(Horses(0).GetName())
        Console.WriteLine(Horses(1).GetName())
    End Sub
    Class Horse
        Private Name As String
        Private MaxFenceHeight As Integer
        Private PercentageSuccess As Integer
        Sub New(PName, pMaxFH, pPerSuccess)
            Name = PName
            MaxFenceHeight = pMaxFH
            PercentageSuccess = pPerSuccess
        End Sub
        Function GetName()
            Return Name
        End Function
        Function GetMaxFenceHeight()
            Return MaxFenceHeight

        End Function
    End Class
    Class Fence
        Dim Height As Integer
        Dim Risk As Integer
        Sub New(Height, Risk)
            Height = Height
            Risk = Risk
        End Sub
        Function GetHeight()
            Return Height
        End Function
        Function GetRisk()
            Return Risk
        End Function
    End Class
End Module
