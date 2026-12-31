Imports VbPixelGameEngine

Public NotInheritable Class SpriteSheet

    Public ReadOnly FrameWidth As Integer
    Public ReadOnly FrameHeight As Integer
    Public ReadOnly FrameCount As Integer
    Private ReadOnly _sprite As Sprite
    Private ReadOnly _columns As Integer
    Private ReadOnly _rows As Integer

    Public Sub New(path As String, frameWidth As Integer, frameHeight As Integer)
        _sprite = New Sprite(path)
        If frameWidth <= 0 Then
            Throw New ArgumentException("FrameWidth must be greater than 0", NameOf(frameWidth))
        End If
        If frameHeight <= 0 Then
            Throw New ArgumentException("FrameHeight must be greater than 0", NameOf(frameHeight))
        End If
        Me.FrameWidth = frameWidth
        Me.FrameHeight = frameHeight
        ArgumentNullException.ThrowIfNull(_sprite)
        _columns = If(_sprite.Width > 0, Math.Max(1, _sprite.Width \ frameWidth), 1)
        _rows = If(_sprite.Height > 0, Math.Max(1, _sprite.Height \ frameHeight), 1)
        FrameCount = _columns * _rows
    End Sub


    Public Sub DrawFrame(game As PixelGameEngine, frameIndex As Integer, position As Vi2d,
                         Optional scale As Single = 1.0F, Optional color As Pixel? = Nothing)
        Dim texture = _sprite
        If color IsNot Nothing Then
            texture = _sprite.Duplicate()
            For y = 0 To texture.Height - 1
                For x = 0 To texture.Width - 1
                    texture.SetPixel(x, y, _sprite.GetPixel(x, y) * color.Value)
                Next x
            Next y
        End If
        Dim clampedIndex = Math.Max(0, Math.Min(frameIndex, FrameCount - 1))
        Dim sourceX = (clampedIndex Mod _columns) * FrameWidth
        Dim sourceY = (clampedIndex \ _columns) * FrameHeight
        game.DrawPartialSprite(
            position.x, position.y, texture, sourceX, sourceY, FrameWidth,
            FrameHeight, Math.Max(1, CInt(MathF.Round(scale))))
    End Sub

    Public ReadOnly Property Texture As Sprite
        Get
            Return _sprite
        End Get
    End Property

    Public ReadOnly Property Columns As Integer
        Get
            Return _columns
        End Get
    End Property

    Public ReadOnly Property Rows As Integer
        Get
            Return _rows
        End Get
    End Property
End Class

Public NotInheritable Class Animation
    Private ReadOnly _spriteSheet As SpriteSheet
    Private ReadOnly _frameIndices As Integer()
    Private _currentFrameIndex As Integer = 0
    Private _frameTimer As Single = 0

    Public ReadOnly FrameDuration As Single

    Public Sub New(spriteSheet As SpriteSheet, frameIndices As Integer(), frameDuration As Single)
        _spriteSheet = spriteSheet
        _frameIndices = If(frameIndices Is Nothing OrElse frameIndices.Length = 0, {0}, frameIndices)
        Me.FrameDuration = Math.Max(0.001F, frameDuration)
    End Sub

    Public Sub Update(deltaTime As Single)
        If _frameIndices.Length <= 1 Then Exit Sub

        _frameTimer += deltaTime
        If _frameTimer >= FrameDuration Then
            _frameTimer -= FrameDuration
            _currentFrameIndex = (_currentFrameIndex + 1) Mod _frameIndices.Length
        End If
    End Sub

    Public Sub Reset()
        _currentFrameIndex = 0
        _frameTimer = 0
    End Sub

    Public ReadOnly Property SpriteSheet As SpriteSheet
        Get
            Return _spriteSheet
        End Get
    End Property

    Public ReadOnly Property CurrentFrameIndex As Integer
        Get
            Return _frameIndices(_currentFrameIndex)
        End Get
    End Property
End Class