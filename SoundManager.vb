Imports System.IO

Public NotInheritable Class SoundManager
    Implements IDisposable

    Private _music As AudioPlayer
    Private _collectible As AudioPlayer
    Private _enemyHit As AudioPlayer
    Private _gameOver As AudioPlayer
    Private _playerHit As AudioPlayer
    Private _powerUp As AudioPlayer
    Private disposedValue As Boolean

    Public Sub LoadContent()
        Dim assets = Path.Combine(AppContext.BaseDirectory, "Assets")
        _music = New AudioPlayer(Path.Combine(assets, "main_theme.mp3"))
        _collectible = New AudioPlayer(Path.Combine(assets, "collectible.wav"))
        _enemyHit = New AudioPlayer(Path.Combine(assets, "enemy_hit.wav"))
        _gameOver = New AudioPlayer(Path.Combine(assets, "game_over.wav"))
        _playerHit = New AudioPlayer(Path.Combine(assets, "player_hit.wav"))
        _powerUp = New AudioPlayer(Path.Combine(assets, "powerup.wav"))
    End Sub

    Public Sub PlayMusic()
        _music.PlayLooping()
    End Sub

    Public Sub StopMusic()
        _music.Stop()
    End Sub

    Public Sub PlayCollectible()
        _collectible.PlayOnce()
    End Sub

    Public Sub PlayEnemyHit()
        _enemyHit.PlayOnce()
    End Sub

    Public Sub PlayGameOver()
        _gameOver.PlayOnce()
    End Sub

    Public Sub PlayPlayerHit()
        _playerHit.PlayOnce()
    End Sub

    Public Sub PlayPowerUp()
        _powerUp.PlayOnce()
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

    Private Sub Dispose(disposing As Boolean)
        If Not disposedValue Then
            If disposing Then
                _music?.Dispose()
                _collectible?.Dispose()
                _enemyHit?.Dispose()
                _gameOver?.Dispose()
                _playerHit?.Dispose()
                _powerUp?.Dispose()
                disposedValue = True
            End If
        End If
    End Sub
End Class
