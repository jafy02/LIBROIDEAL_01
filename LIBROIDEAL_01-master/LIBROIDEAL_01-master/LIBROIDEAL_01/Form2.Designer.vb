<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblPregunta = New Label()
        rb1 = New RadioButton()
        rb2 = New RadioButton()
        rb3 = New RadioButton()
        rb4 = New RadioButton()
        btnSiguiente = New Button()
        SuspendLayout()
        ' 
        ' lblPregunta
        ' 
        lblPregunta.BackColor = Color.Transparent
        lblPregunta.Font = New Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPregunta.ForeColor = Color.FromArgb(CByte(76), CByte(95), CByte(73))
        lblPregunta.ImageAlign = ContentAlignment.MiddleLeft
        lblPregunta.Location = New Point(53, 35)
        lblPregunta.Margin = New Padding(2, 0, 2, 0)
        lblPregunta.Name = "lblPregunta"
        lblPregunta.Size = New Size(852, 44)
        lblPregunta.TabIndex = 1
        lblPregunta.Text = "¿Qué pista seguirías primero?"""
        ' 
        ' rb1
        ' 
        rb1.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        rb1.Font = New Font("Segoe UI", 10.8F)
        rb1.ForeColor = Color.FromArgb(CByte(70), CByte(55), CByte(45))
        rb1.Location = New Point(60, 155)
        rb1.Margin = New Padding(2)
        rb1.Name = "rb1"
        rb1.Padding = New Padding(15, 0, 0, 0)
        rb1.Size = New Size(840, 52)
        rb1.TabIndex = 2
        rb1.TabStop = True
        rb1.Text = "Qué ocurrió durante una desaparición"
        rb1.UseVisualStyleBackColor = False
        ' 
        ' rb2
        ' 
        rb2.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        rb2.Font = New Font("Segoe UI", 10.8F)
        rb2.ForeColor = Color.FromArgb(CByte(70), CByte(55), CByte(45))
        rb2.Location = New Point(60, 220)
        rb2.Margin = New Padding(2)
        rb2.Name = "rb2"
        rb2.Padding = New Padding(15, 0, 0, 0)
        rb2.Size = New Size(840, 52)
        rb2.TabIndex = 3
        rb2.TabStop = True
        rb2.Text = vbTab & "Cómo funciona un mundo con otras reglas."
        rb2.UseVisualStyleBackColor = False
        ' 
        ' rb3
        ' 
        rb3.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        rb3.Font = New Font("Segoe UI", 10.8F)
        rb3.ForeColor = Color.FromArgb(CByte(70), CByte(55), CByte(45))
        rb3.Location = New Point(60, 285)
        rb3.Margin = New Padding(2)
        rb3.Name = "rb3"
        rb3.Padding = New Padding(15, 0, 0, 0)
        rb3.Size = New Size(840, 52)
        rb3.TabIndex = 4
        rb3.TabStop = True
        rb3.Text = "Cómo una decisión cambia la vida de alguien."
        rb3.UseVisualStyleBackColor = False
        ' 
        ' rb4
        ' 
        rb4.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        rb4.Font = New Font("Segoe UI", 10.8F)
        rb4.ForeColor = Color.FromArgb(CByte(70), CByte(55), CByte(45))
        rb4.Location = New Point(60, 350)
        rb4.Margin = New Padding(2)
        rb4.Name = "rb4"
        rb4.Padding = New Padding(15, 0, 0, 0)
        rb4.Size = New Size(840, 52)
        rb4.TabIndex = 5
        rb4.TabStop = True
        rb4.Text = vbTab & "Qué enseña un viaje a un lugar real."
        rb4.UseVisualStyleBackColor = False
        ' 
        ' btnSiguiente
        ' 
        btnSiguiente.BackColor = Color.FromArgb(CByte(122), CByte(145), CByte(116))
        btnSiguiente.Cursor = Cursors.Hand
        btnSiguiente.FlatAppearance.BorderSize = 0
        btnSiguiente.FlatStyle = FlatStyle.Flat
        btnSiguiente.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSiguiente.ForeColor = Color.White
        btnSiguiente.Location = New Point(740, 424)
        btnSiguiente.Margin = New Padding(2)
        btnSiguiente.Name = "btnSiguiente"
        btnSiguiente.Size = New Size(165, 48)
        btnSiguiente.TabIndex = 6
        btnSiguiente.Text = "Siguiente →"
        btnSiguiente.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(9F, 23F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(236))
        ClientSize = New Size(942, 483)
        Controls.Add(btnSiguiente)
        Controls.Add(rb4)
        Controls.Add(rb3)
        Controls.Add(rb2)
        Controls.Add(rb1)
        Controls.Add(lblPregunta)
        Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        MaximizeBox = False
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Cuestionario - Libro Ideal"
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblPregunta As Label
    Friend WithEvents rb1 As RadioButton
    Friend WithEvents rb2 As RadioButton
    Friend WithEvents rb3 As RadioButton
    Friend WithEvents rb4 As RadioButton
    Friend WithEvents btnSiguiente As Button
End Class
