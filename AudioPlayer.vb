Imports NAudio.Wave

Public NotInheritable Class AudioPlayer
    Implements IDisposable

    Private ReadOnly reader As AudioFileReader
    Private ReadOnly waveOut As WaveOut
    Private isLooping As Boolean = False
    Private disposedValue As Boolean
    Private ReadOnly _lock As New Object

    Public Sub New(filename As String)
        reader = New AudioFileReader(filename)
        If OperatingSystem.IsWindows() Then
            waveOut = New WaveOut
            waveOut.Init(reader)
            AddHandler waveOut.PlaybackStopped, AddressOf OnPlaybackStopped
        Else
            Throw New NotSupportedException("AudioPlayer is only supported on Windows")
        End If
    End Sub

    Public Sub PlayOnce()
        SyncLock _lock
            If waveOut IsNot Nothing Then
                isLooping = False
                If reader IsNot Nothing Then reader.Position = 0
                If OperatingSystem.IsWindows() Then waveOut.Play()
            End If
        End SyncLock
    End Sub

    Public Sub PlayLooping()
        SyncLock _lock
            If waveOut IsNot Nothing Then
                isLooping = True
                If reader IsNot Nothing Then reader.Position = 0
                If OperatingSystem.IsWindows() Then waveOut.Play()
            End If
        End SyncLock
    End Sub

    Public Sub [Stop]()
        SyncLock _lock
            If waveOut IsNot Nothing Then
                isLooping = False
                If OperatingSystem.IsWindows() Then waveOut.Stop()
            End If
        End SyncLock
    End Sub

    Public Sub OnPlaybackStopped(sender As Object, e As StoppedEventArgs)
        SyncLock _lock
            If isLooping AndAlso waveOut IsNot Nothing Then
                reader.Position = 0
                If OperatingSystem.IsWindows() Then waveOut.Play()
            End If
        End SyncLock
    End Sub

    Private Sub Dispose(disposing As Boolean)
        If Not disposedValue Then
            If disposing Then
                If OperatingSystem.IsWindows() Then
                    If waveOut IsNot Nothing Then
                        RemoveHandler waveOut.PlaybackStopped, AddressOf OnPlaybackStopped
                        waveOut.Dispose()
                    End If
                End If
                reader?.Dispose()
            End If

            disposedValue = True
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code. Put cleanup code in 'Dispose(disposing As Boolean)' method
        Dispose(disposing:=True)
        GC.SuppressFinalize(Me)
    End Sub
End Class