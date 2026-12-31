Imports System.IO
Imports VbPixelGameEngine

Public NotInheritable Class Renderer
    Private ReadOnly _game As PixelGameEngine
    Private _playerSprite As Sprite
    Private _titleSprite As Sprite
    Private _enemySheet As SpriteSheet
    Private _itemSheet As SpriteSheet
    Private _numberSheet As Sprite

    Public Sub New(game As PixelGameEngine)
        _game = game
    End Sub

    Public Sub LoadContent()
        Dim assets = Path.Combine(AppContext.BaseDirectory, "Assets")
        _playerSprite = New Sprite(Path.Combine(assets, "player.png"))
        _titleSprite = New Sprite(Path.Combine(assets, "title_card.png"))
        _enemySheet = New SpriteSheet(Path.Combine(assets, "enemy_sheet.png"), 24, 24)
        _itemSheet = New SpriteSheet(Path.Combine(assets, "item_sheet.png"), 36, 36)
        _numberSheet = New Sprite(Path.Combine(assets, "number_sheet.png"))
    End Sub

    Public Sub Render(manager As GameManager)
        _game.Clear(New Pixel(26, 26, 47))
        DrawBackground()

        Select Case manager.State
            Case GameState.Title
                DrawTitle(manager)
            Case GameState.Playing, GameState.Paused, GameState.GameOver
                DrawWorld(manager)
                DrawHud(manager)
                If manager.State = GameState.Paused Then
                    DrawOverlay("PAUSED", "Press P or Enter to continue")
                ElseIf manager.State = GameState.GameOver Then
                    DrawOverlay(manager.EndMessage, $"Score: {manager.Score}   Highest: {manager.BestScore}")
                    _game.DrawString(SCREEN_WIDTH \ 2 - 88, SCREEN_HEIGHT \ 2 + 22, "Click or press ENTER to restart")
                End If
        End Select
    End Sub

    Private Sub DrawBackground()
        For x = 0 To SCREEN_WIDTH Step 40
            _game.DrawLine(x, 70, x, SCREEN_HEIGHT, Presets.VeryDarkGrey)
        Next x
        For y = 70 To SCREEN_HEIGHT Step 40
            _game.DrawLine(0, y, SCREEN_WIDTH, y, Presets.VeryDarkGrey)
        Next y
    End Sub

    Private Sub DrawTitle(gameState As GameManager)
        _game.DrawSprite((SCREEN_WIDTH - 300) \ 2, 48, _titleSprite)
        _game.DrawString(SCREEN_WIDTH \ 2 - 119, 280, "Steer with the mouse while holding the left button")
        _game.DrawString(SCREEN_WIDTH \ 2 - 126, 305, "Collect dumplings for points and snacks for a shield")
        _game.DrawString(SCREEN_WIDTH \ 2 - 180, 330, "Bump a tangyuan: -5 sec. Clear a level: +10 sec")
        _game.DrawString(SCREEN_WIDTH \ 2 - 72, 388, "CLICK OR PRESS ENTER")
        _game.DrawString(SCREEN_WIDTH \ 2 - 59, 430, $"Highest score: {gameState.BestScore}")
    End Sub

    Private Sub DrawWorld(gameState As GameManager)
        For Each collectible In gameState.Collectibles
            Dim offsetY = If(collectible.IsPowerUp, CSng(Math.Sin(collectible.PulseTime * 4.0F) * 2.0F), 0.0F)
            _itemSheet.DrawFrame(
                _game,
                collectible.FrameIndex,
                New Vi2d(CInt(collectible.Position.X) - 18, CInt(collectible.Position.Y + offsetY) - 18)
            )
        Next

        For Each enemy In gameState.Enemies
            Dim frame = 0
            If enemy.IsDying Then
                frame = Math.Clamp(1 + CInt(Math.Floor((0.4F - enemy.DeathTimer) / 0.1F)), 1, 4)
            End If
            _enemySheet.DrawFrame(
                _game,
                frame,
                New Vi2d(CInt(enemy.Position.x) - 12, CInt(enemy.Position.y) - 12),
                color:=enemy.Color
            )
        Next

        If gameState.Player.InvincibilityRemaining > 0.0F Then
            _game.DrawCircle(gameState.Player.Position, 24, Presets.Cyan)
        End If
        _game.DrawSprite(
            CInt(gameState.Player.Position.X) - 18,
            CInt(gameState.Player.Position.Y) - 18,
            _playerSprite
        )
    End Sub

    Private Sub DrawHud(manager As GameManager)
        _game.FillRect(0, 0, SCREEN_WIDTH, 70, Presets.Black)
        _game.DrawString(16, 10, $"Score: {manager.Score,6}", Presets.White)
        _game.DrawString(250, 10, $"Highest: {manager.BestScore,6}", Presets.White)
        _game.DrawString(500, 10, $"Level: {manager.Level,2}", Presets.White)
        _game.DrawString(16, 42, "Press 'P' to pause", Presets.Yellow)
        Dim powerRemaining = manager.Player.InvincibilityRemaining
        If powerRemaining > 0 Then
            _game.DrawString(346, 42, "Power", Presets.White)
            _game.DrawRect(395, 40, 154, 14, Presets.White)
            Dim powerFraction = Math.Clamp(powerRemaining / 5.0F, 0.0F, 1.0F)
            If powerFraction > 0.0F Then
                _game.FillRect(397, 42, CInt(150 * powerFraction), 10, Presets.Cyan)
            End If
        End If

        _game.DrawString(590, 42, "Time Left:", Presets.White)
        DrawTime(manager.TimeRemaining)
    End Sub

    Private Sub DrawTime(timeRemaining As Single)
        Dim tenths = Math.Max(0, CInt(Math.Floor(timeRemaining * 10.0F + 0.001F)))
        Dim seconds = Math.Min(99, tenths \ 10)
        Dim decimalDigit = tenths Mod 10
        DrawNumberGlyph(seconds \ 10, 695, 36, False)
        DrawNumberGlyph(seconds Mod 10, 711, 36, False)
        DrawNumberGlyph(decimalDigit, 727, 36, True)
    End Sub

    Private Sub DrawNumberGlyph(digit As Integer, x As Integer, y As Integer, decimalRow As Boolean)
        Dim sourceY = If(decimalRow, 16, 0)
        _game.DrawPartialSprite(x, y, _numberSheet, digit * 16, sourceY, 16, 16)
    End Sub

    Private Sub DrawOverlay(title As String, subtitle As String)
        _game.FillRect(120, SCREEN_HEIGHT \ 2 - 60, SCREEN_WIDTH - 240, 140, Presets.Black)
        _game.DrawRect(120, SCREEN_HEIGHT \ 2 - 60, SCREEN_WIDTH - 240, 140, Presets.White)
        _game.DrawString(SCREEN_WIDTH \ 2 - title.Length * 4, SCREEN_HEIGHT \ 2 - 35, title, Presets.Yellow)
        _game.DrawString(SCREEN_WIDTH \ 2 - subtitle.Length * 4, SCREEN_HEIGHT \ 2 - 8, subtitle, Presets.White)
    End Sub
End Class