<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        btnComenzar = New Button()
        lblSubtitulo = New Label()
        lblDescripcion = New Label()
        lblIcono = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Georgia", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(70), CByte(55), CByte(45))
        Label1.ImageAlign = ContentAlignment.TopCenter
        Label1.Location = New Point(290, 154)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(339, 51)
        Label1.TabIndex = 0
        Label1.Text = "LIBRO IDEAL"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnComenzar
        ' 
        btnComenzar.BackColor = Color.FromArgb(CByte(122), CByte(145), CByte(116))
        btnComenzar.Cursor = Cursors.Hand
        btnComenzar.FlatAppearance.BorderSize = 0
        btnComenzar.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnComenzar.ForeColor = Color.White
        btnComenzar.Location = New Point(340, 390)
        btnComenzar.Margin = New Padding(4, 4, 4, 4)
        btnComenzar.Name = "btnComenzar"
        btnComenzar.Size = New Size(260, 55)
        btnComenzar.TabIndex = 1
        btnComenzar.Text = "Comenzar cuestionario"
        btnComenzar.UseVisualStyleBackColor = False
        ' 
        ' lblSubtitulo
        ' 
        lblSubtitulo.AutoSize = True
        lblSubtitulo.Location = New Point(315, 243)
        lblSubtitulo.Margin = New Padding(6, 0, 6, 0)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Size = New Size(295, 38)
        lblSubtitulo.TabIndex = 2
        lblSubtitulo.Text = "¿Qué libro va contigo?"
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDescripcion
        ' 
        lblDescripcion.AutoSize = True
        lblDescripcion.Font = New Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDescripcion.ForeColor = Color.FromArgb(CByte(110), CByte(95), CByte(85))
        lblDescripcion.Location = New Point(209, 325)
        lblDescripcion.Name = "lblDescripcion"
        lblDescripcion.Size = New Size(558, 25)
        lblDescripcion.TabIndex = 3
        lblDescripcion.Text = "Descubre nuevas historias según tus gustos y preferencias de lectura."
        ' 
        ' lblIcono
        ' 
        lblIcono.Font = New Font("Segoe UI Emoji", 31.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblIcono.Location = New Point(398, 56)
        lblIcono.Name = "lblIcono"
        lblIcono.Size = New Size(120, 75)
        lblIcono.TabIndex = 4
        lblIcono.Text = "📚"
        lblIcono.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(15.0F, 37.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(236))
        ClientSize = New Size(942, 573)
        Controls.Add(lblIcono)
        Controls.Add(lblDescripcion)
        Controls.Add(lblSubtitulo)
        Controls.Add(btnComenzar)
        Controls.Add(Label1)
        Font = New Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ForeColor = Color.FromArgb(CByte(76), CByte(95), CByte(73))
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 4, 4, 4)
        MinimizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Libro Ideal"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnComenzar As Button
    Friend WithEvents lblSubtitulo As Label
    Friend WithEvents lblDescripcion As Label
    Friend WithEvents lblIcono As Label

End Class
