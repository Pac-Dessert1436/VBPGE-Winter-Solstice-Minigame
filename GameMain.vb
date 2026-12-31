Imports VbPixelGameEngine

Public NotInheritable Class GameMain
    Inherits PixelGameEngine

    Private _gameManager As GameManager
    Private _renderer As Renderer
    Private _soundManager As SoundManager

    Public Sub New()
        AppName = "Pac-Dessert1436's Winter Solstice Minigame"
    End Sub

    Protected Overrides Function OnUserCreate() As Boolean
        Font = PgeFont.Vga()
        SetPixelMode(Pixel.Mode.Mask)
        _soundManager = New SoundManager
        _soundManager.LoadContent()
        _gameManager = New GameManager(_soundManager)
        _renderer = New Renderer(Me)
        _renderer.LoadContent()
        Return True
    End Function

    Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean
        _gameManager.Update(elapsedTime, Me)
        _renderer.Render(_gameManager)
        Return Not GetKey(Key.ESCAPE).Pressed
    End Function

    Protected Overrides Function OnUserDestroy() As Boolean
        _soundManager?.Dispose()
        Return True
    End Function

    <STAThread>
    Friend Shared Sub Main()
        With New GameMain
            If .Construct(SCREEN_WIDTH, SCREEN_HEIGHT) Then .Start()
        End With
    End Sub
End Class
