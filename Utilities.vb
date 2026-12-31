Imports VbPixelGameEngine

Public Module Utilities
    Public Const SCREEN_WIDTH As Integer = 800
    Public Const SCREEN_HEIGHT As Integer = 600

    Public Enum GameState As Byte
        Title = 0
        Playing = 1
        Paused = 2
        GameOver = 3
    End Enum

    Public Function EuclideanDistance(vec1 As Vf2d, vec2 As Vf2d) As Single
        Return MathF.Sqrt(MathF.Pow(vec1.x - vec2.x, 2) + MathF.Pow(vec1.y - vec2.y, 2))
    End Function
End Module

Public Structure Rect
    Public X As Integer
    Public Y As Integer
    Public Width As Integer
    Public Height As Integer

    Public Sub New(x As Integer, y As Integer, width As Integer, height As Integer)
        Me.X = x
        Me.Y = y
        Me.Width = width
        Me.Height = height
    End Sub

    Public Function CollidesWith(other As Rect) As Boolean
        Return X < other.X + other.Width AndAlso X + other.Width > other.X AndAlso
               Y < other.Y + other.Height AndAlso Y + other.Height > other.Y
    End Function
End Structure