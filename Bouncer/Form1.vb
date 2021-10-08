
Public Class Form1


    Dim g As Graphics
    Dim a As Graphics
    Dim b As Graphics
    Dim c As Graphics

    Dim i As Integer = 0

    Dim backbuffer As New Bitmap(1280, 720)
    Dim redsqr As New Bitmap(50, 50)
    Dim graysqr1 As New Bitmap(2, 50)
    Dim graysqr2 As New Bitmap(50, 1)

    Dim x As Integer
    Dim y As Integer

    Dim xp As Boolean = True
    Dim yp As Boolean = True

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        If i = 0 Then
            Me.CreateGraphics.DrawImage(backbuffer, New Point(0, 0))
            i = 1
        Else

            b.Clear(Color.LightGray)
            c.Clear(Color.LightGray)

            If x >= 1179 Then
                xp = False
            ElseIf x <= 51 Then
                xp = True
            End If

            If y >= 620 Then
                yp = False
            ElseIf y <= 50 Then
                yp = True
            End If



            If xp = True Then
                Me.CreateGraphics.DrawImage(graysqr1, New Point(x, y))
                x += 2
            Else
                Me.CreateGraphics.DrawImage(graysqr1, New Point(x + 48, y))
                x -= 2
            End If

            If yp = True Then
                Me.CreateGraphics.DrawImage(graysqr2, New Point(x, y))
                y += 1
            Else
                Me.CreateGraphics.DrawImage(graysqr2, New Point(x, y + 49))
                y -= 1
            End If

            a.Clear(Color.Red)
            Me.CreateGraphics.DrawImage(redsqr, New Point(x, y))
        End If

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        x = CInt(Math.Floor((1180 - 50 + 1) * Rnd())) + 50
        y = CInt(Math.Floor((620 - 50 + 1) * Rnd())) + 50

        If CInt(Math.Floor((1 - 0 + 1) * Rnd())) = 0 Then
            xp = True
        Else
            xp = False
        End If

        If CInt(Math.Floor((1 - 0 + 1) * Rnd())) = 0 Then
            yp = True
        Else
            yp = False
        End If

        backbuffer = My.Resources.Resources.back
        g = Graphics.FromImage(backbuffer)

        a = Graphics.FromImage(redsqr)
        b = Graphics.FromImage(graysqr1)
        c = Graphics.FromImage(graysqr2)

        g.FillRectangle(Brushes.LightGray, New Rectangle(50, 50, 1180, 620))

        Me.CreateGraphics.DrawImage(backbuffer, New Point(0, 0))



    End Sub

End Class
