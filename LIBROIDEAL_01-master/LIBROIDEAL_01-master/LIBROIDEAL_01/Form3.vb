Public Class Form3

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Libros recomendados"
        Me.AutoScroll = True

        lblResultado.AutoSize = True
        lblResultado.MaximumSize = New System.Drawing.Size(
            Math.Max(100, Me.ClientSize.Width - lblResultado.Left - 30), 0)
    End Sub

End Class