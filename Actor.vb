Imports VbPixelGameEngine

Public MustInherit Class Actor
    Public Property Position As Vf2d
    Public Property Radius As Single

    Public NotInheritable Class Player
        Inherits Actor

        Public Property Direction As Vf2d
        Public Property Speed As Single = 96.0F
        Public Property InvincibilityRemaining As Single
    End Class

    Public NotInheritable Class Enemy
        Inherits Actor

        Public Property Velocity As Vf2d
        Public Property Speed As Single
        Public Property IsDying As Boolean
        Public Property DeathTimer As Single
        Public ReadOnly Property Color As Pixel

        Public Sub New()
            Color = Pixel.FromHsv(Random.Shared.Next(360), 0.7F, 0.9F)
        End Sub
    End Class

    Public NotInheritable Class Collectible
        Inherits Actor

        Public Property FrameIndex As Integer
        Public Property IsPowerUp As Boolean
        Public Property PulseTime As Single
    End Class
End Class
