Imports VbPixelGameEngine

Public NotInheritable Class GameManager
    Private Const StartingTime As Single = 45.0F
    Private Const PowerUpDuration As Single = 5.0F
    Private Const EnemyDeathDuration As Single = 0.4F
    Private Const LevelClearTimeBonus As Single = 10.0F
    Private Const EnemyKilledTimeBonus As Single = 2.0F
    Private Const EnemyHitTimePenalty As Single = 5.0F
    Private Const BumpCooldownDuration As Single = 1.5F
    Private Const ImpactRecoilDistance As Single = 28.0F
    Private Const EnemySeparationDistance As Single = 36.0F

    Private ReadOnly _random As New Random()
    Private ReadOnly _enemies As New List(Of Actor.Enemy)
    Private ReadOnly _collectibles As New List(Of Actor.Collectible)
    Private ReadOnly _soundManager As SoundManager
    Private _bumpCooldown As Single

    Public ReadOnly Property Player As Actor.Player
    Public ReadOnly Property Enemies As IReadOnlyList(Of Actor.Enemy)
        Get
            Return _enemies
        End Get
    End Property
    Public ReadOnly Property Collectibles As IReadOnlyList(Of Actor.Collectible)
        Get
            Return _collectibles
        End Get
    End Property
    Public Property State As GameState
    Public Property Score As Integer
    Public Property BestScore As Integer
    Public Property Level As Integer
    Public Property TimeRemaining As Single
    Public Property EndMessage As String

    Public Sub New(soundManager As SoundManager)
        _soundManager = soundManager
        Player = New Actor.Player With {.Radius = 14.0F, .Speed = 96.0F}
        State = GameState.Title
        ResetRound()
    End Sub

    Public Sub Update(elapsedTime As Single, game As PixelGameEngine)
        Dim deltaTime = Math.Max(0.0F, elapsedTime)
        Dim leftMouse = game.GetMouse(0)
        Dim startPressed = leftMouse.Pressed OrElse game.GetKey(PixelGameEngine.Key.ENTER).Pressed OrElse game.GetKey(PixelGameEngine.Key.SPACE).Pressed

        Select Case State
            Case GameState.Title
                If startPressed Then StartRound()
            Case GameState.Playing
                If game.GetKey(PixelGameEngine.Key.P).Pressed Then
                    State = GameState.Paused
                    Return
                End If
                UpdateRound(deltaTime, game, leftMouse.Held)
            Case GameState.Paused
                If game.GetKey(PixelGameEngine.Key.P).Pressed OrElse startPressed Then State = GameState.Playing
            Case GameState.GameOver
                If startPressed Then StartRound()
        End Select
    End Sub

    Private Sub StartRound()
        ResetRound()
        State = GameState.Playing
        _soundManager.PlayMusic()
    End Sub

    Private Sub ResetRound()
        Player.Position = New Vf2d(SCREEN_WIDTH / 2.0F, SCREEN_HEIGHT * 0.58F)
        Player.Direction = New Vf2d(0.0F, 0.0F)
        Player.InvincibilityRemaining = 0.0F
        Score = 0
        Level = 1
        TimeRemaining = StartingTime
        EndMessage = String.Empty
        _bumpCooldown = 0.0F

        _enemies.Clear()
        _collectibles.Clear()
        SpawnCollectibles(8)
        SpawnEnemies(3)
    End Sub

    Private Sub UpdateRound(deltaTime As Single, game As PixelGameEngine, pointerHeld As Boolean)
        TimeRemaining = Math.Max(0.0F, TimeRemaining - deltaTime)
        If TimeRemaining <= 0.0F Then
            FinishRound("TIME'S UP")
            Return
        End If

        Player.InvincibilityRemaining = Math.Max(0.0F, Player.InvincibilityRemaining - deltaTime)
        _bumpCooldown = Math.Max(0.0F, _bumpCooldown - deltaTime)

        If pointerHeld Then
            Dim pointer = game.GetMousePos()
            Dim dx = pointer.x - Player.Position.x
            Dim dy = pointer.y - Player.Position.y
            Dim distance = MathF.Sqrt(dx * dx + dy * dy)
            If distance > 4.0F Then Player.Direction = New Vf2d(dx / distance, dy / distance)
        End If

        Player.Position = New Vf2d(
            Math.Clamp(Player.Position.X + Player.Direction.X * Player.Speed * deltaTime, Player.Radius, SCREEN_WIDTH - Player.Radius),
            Math.Clamp(Player.Position.Y + Player.Direction.Y * Player.Speed * deltaTime, 76.0F + Player.Radius, SCREEN_HEIGHT - Player.Radius)
        )

        UpdateCollectibles(deltaTime)
        If State <> GameState.Playing Then Return

        UpdateEnemies(deltaTime)
    End Sub

    Private Sub UpdateCollectibles(deltaTime As Single)
        For i = _collectibles.Count - 1 To 0 Step -1
            Dim collectible = _collectibles(i)
            collectible.PulseTime += deltaTime
            If EuclideanDistance(collectible.Position, Player.Position) >= collectible.Radius + Player.Radius Then Continue For

            _collectibles.RemoveAt(i)
            If collectible.IsPowerUp Then
                Player.InvincibilityRemaining = PowerUpDuration
                Score += 50
                _soundManager.PlayPowerUp()
            Else
                Score += 10
                _soundManager.PlayCollectible()
            End If
        Next

        If Not _collectibles.Any(Function(item) Not item.IsPowerUp) Then
            Level += 1
            TimeRemaining += LevelClearTimeBonus
            SpawnCollectibles(8 + Level * 2)
            SpawnEnemies(2)
        End If
    End Sub

    Private Sub UpdateEnemies(deltaTime As Single)
        For Each enemy In _enemies
            If enemy.IsDying Then
                enemy.DeathTimer -= deltaTime
                If enemy.DeathTimer <= 0.0F Then RespawnEnemy(enemy)
                Continue For
            End If

            Dim dx = Player.Position.X - enemy.Position.X
            Dim dy = Player.Position.Y - enemy.Position.Y
            Dim distance = MathF.Sqrt(dx * dx + dy * dy)
            If distance > 0.001F Then
                enemy.Velocity = New Vf2d(
                    enemy.Velocity.X + (dx / distance) * 1.8F * deltaTime + (CSng(_random.NextDouble()) - 0.5F) * 7.2F * deltaTime,
                    enemy.Velocity.Y + (dy / distance) * 1.8F * deltaTime + (CSng(_random.NextDouble()) - 0.5F) * 7.2F * deltaTime
                )
            End If

            Dim velocityLength = MathF.Sqrt(enemy.Velocity.X * enemy.Velocity.X + enemy.Velocity.Y * enemy.Velocity.Y)
            If velocityLength > 0.001F Then
                enemy.Velocity = New Vf2d(enemy.Velocity.X / velocityLength, enemy.Velocity.Y / velocityLength)
            Else
                enemy.Velocity = New Vf2d(1.0F, 0.0F)
            End If

            enemy.Position = New Vf2d(
                enemy.Position.X + enemy.Velocity.X * enemy.Speed * deltaTime,
                enemy.Position.Y + enemy.Velocity.Y * enemy.Speed * deltaTime
            )

            If enemy.Position.X < enemy.Radius OrElse enemy.Position.X > SCREEN_WIDTH - enemy.Radius Then
                enemy.Velocity = New Vf2d(-enemy.Velocity.X, enemy.Velocity.Y)
                enemy.Position = New Vf2d(Math.Clamp(enemy.Position.X, enemy.Radius, SCREEN_WIDTH - enemy.Radius), enemy.Position.Y)
            End If
            If enemy.Position.Y < 76.0F + enemy.Radius OrElse enemy.Position.Y > SCREEN_HEIGHT - enemy.Radius Then
                enemy.Velocity = New Vf2d(enemy.Velocity.X, -enemy.Velocity.Y)
                enemy.Position = New Vf2d(enemy.Position.X, Math.Clamp(enemy.Position.Y, 76.0F + enemy.Radius, SCREEN_HEIGHT - enemy.Radius))
            End If

            If EuclideanDistance(enemy.Position, Player.Position) < enemy.Radius + Player.Radius Then
                If Player.InvincibilityRemaining > 0.0F Then
                    enemy.IsDying = True
                    enemy.DeathTimer = EnemyDeathDuration
                    Score += 20
                    _soundManager.PlayEnemyHit()
                    TimeRemaining += EnemyKilledTimeBonus
                ElseIf _bumpCooldown <= 0.0F Then
                    _soundManager.PlayPlayerHit()
                    TimeRemaining = Math.Max(0.0F, TimeRemaining - EnemyHitTimePenalty)
                    _bumpCooldown = BumpCooldownDuration
                    If distance > 0.001F Then
                        Dim nx = dx / distance
                        Dim ny = dy / distance
                        Player.Position = New Vf2d(
                            Math.Clamp(Player.Position.X + nx * ImpactRecoilDistance, Player.Radius, SCREEN_WIDTH - Player.Radius),
                            Math.Clamp(Player.Position.Y + ny * ImpactRecoilDistance, 76.0F + Player.Radius, SCREEN_HEIGHT - Player.Radius)
                        )
                        enemy.Position = New Vf2d(
                            Math.Clamp(enemy.Position.X - nx * ImpactRecoilDistance, enemy.Radius, SCREEN_WIDTH - enemy.Radius),
                            Math.Clamp(enemy.Position.Y - ny * ImpactRecoilDistance, 76.0F + enemy.Radius, SCREEN_HEIGHT - enemy.Radius)
                        )
                    End If
                    If TimeRemaining <= 0.0F Then
                        FinishRound("TIME'S UP")
                        Return
                    End If
                End If
            End If
        Next

        SeparateEnemies()
    End Sub

    Private Sub SeparateEnemies()
        For i = 0 To _enemies.Count - 1
            Dim a = _enemies(i)
            If a.IsDying Then Continue For
            For j = i + 1 To _enemies.Count - 1
                Dim b = _enemies(j)
                If b.IsDying Then Continue For
                Dim sx = b.Position.X - a.Position.X
                Dim sy = b.Position.Y - a.Position.Y
                Dim separationDistance = MathF.Sqrt(sx * sx + sy * sy)
                If separationDistance >= EnemySeparationDistance OrElse separationDistance <= 0.001F Then Continue For
                Dim push = (EnemySeparationDistance - separationDistance) * 0.5F
                Dim nx = sx / separationDistance
                Dim ny = sy / separationDistance
                a.Position = New Vf2d(
                    Math.Clamp(a.Position.X - nx * push, a.Radius, SCREEN_WIDTH - a.Radius),
                    Math.Clamp(a.Position.Y - ny * push, 76.0F + a.Radius, SCREEN_HEIGHT - a.Radius)
                )
                b.Position = New Vf2d(
                    Math.Clamp(b.Position.X + nx * push, b.Radius, SCREEN_WIDTH - b.Radius),
                    Math.Clamp(b.Position.Y + ny * push, 76.0F + b.Radius, SCREEN_HEIGHT - b.Radius)
                )
            Next
        Next
    End Sub

    Private Sub FinishRound(message As String)
        EndMessage = message
        BestScore = Math.Max(BestScore, Score)
        State = GameState.GameOver
        _soundManager.StopMusic()
        _soundManager.PlayGameOver()
    End Sub

    Private Sub SpawnCollectibles(regularCount As Integer)
        _collectibles.Clear()
        For i = 0 To regularCount - 1
            _collectibles.Add(New Actor.Collectible With {
                .Position = RandomPosition(),
                .Radius = 10.0F,
                .FrameIndex = _random.Next(0, 2),
                .IsPowerUp = False
            })
        Next

        _collectibles.Add(New Actor.Collectible With {
            .Position = RandomPosition(),
            .Radius = 12.0F,
            .FrameIndex = _random.Next(2, 4),
            .IsPowerUp = True
        })
    End Sub

    Private Sub SpawnEnemies(count As Integer)
        For i = 0 To count - 1
            Dim enemy As New Actor.Enemy With {
                .Radius = 12.0F,
                .Speed = 42.0F + CSng(_random.NextDouble()) * 24.0F
            }
            RespawnEnemy(enemy)
            _enemies.Add(enemy)
        Next
    End Sub

    Private Sub RespawnEnemy(enemy As Actor.Enemy)
        Dim edge = _random.Next(0, 4)
        Dim x As Single
        Dim y As Single

        Select Case edge
            Case 0
                x = enemy.Radius
                y = 76.0F + enemy.Radius + CSng(_random.NextDouble()) * (SCREEN_HEIGHT - 76.0F - enemy.Radius * 2.0F)
            Case 1
                x = SCREEN_WIDTH - enemy.Radius
                y = 76.0F + enemy.Radius + CSng(_random.NextDouble()) * (SCREEN_HEIGHT - 76.0F - enemy.Radius * 2.0F)
            Case 2
                x = enemy.Radius + CSng(_random.NextDouble()) * (SCREEN_WIDTH - enemy.Radius * 2.0F)
                y = 76.0F + enemy.Radius
            Case Else
                x = enemy.Radius + CSng(_random.NextDouble()) * (SCREEN_WIDTH - enemy.Radius * 2.0F)
                y = SCREEN_HEIGHT - enemy.Radius
        End Select

        Dim angle = CSng(_random.NextDouble()) * MathF.Tau
        enemy.Position = New Vf2d(x, y)
        enemy.Velocity = New Vf2d(MathF.Cos(angle), MathF.Sin(angle))
        enemy.IsDying = False
        enemy.DeathTimer = 0.0F
    End Sub

    Private Function RandomPosition() As Vf2d
        Return New Vf2d(
            36.0F + CSng(_random.NextDouble()) * (SCREEN_WIDTH - 72.0F),
            94.0F + CSng(_random.NextDouble()) * (SCREEN_HEIGHT - 130.0F)
        )
    End Function
End Class