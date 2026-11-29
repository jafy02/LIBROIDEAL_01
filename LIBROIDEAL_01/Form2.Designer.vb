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
        lblPregunta.AutoSize = True
        lblPregunta.Font = New Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPregunta.Location = New Point(59, 29)
        lblPregunta.Name = "lblPregunta"
        lblPregunta.Size = New Size(478, 44)
        lblPregunta.TabIndex = 1
        lblPregunta.Text = "¿Qué pista seguirías primero?"""
        ' 
        ' rb1
        ' 
        rb1.AutoSize = True
        rb1.Location = New Point(70, 117)
        rb1.Name = "rb1"
        rb1.Size = New Size(336, 29)
        rb1.TabIndex = 2
        rb1.TabStop = True
        rb1.Text = "Qué ocurrió durante una desaparición"
        rb1.UseVisualStyleBackColor = True
        ' 
        ' rb2
        ' 
        rb2.AutoSize = True
        rb2.Location = New Point(70, 187)
        rb2.Name = "rb2"
        rb2.Size = New Size(382, 29)
        rb2.TabIndex = 3
        rb2.TabStop = True
        rb2.Text = vbTab & "Cómo funciona un mundo con otras reglas."
        rb2.UseVisualStyleBackColor = True
        ' 
        ' rb3
        ' 
        rb3.AutoSize = True
        rb3.Location = New Point(70, 246)
        rb3.Name = "rb3"
        rb3.Size = New Size(399, 29)
        rb3.TabIndex = 4
        rb3.TabStop = True
        rb3.Text = "Cómo una decisión cambia la vida de alguien."
        rb3.UseVisualStyleBackColor = True
        ' 
        ' rb4
        ' 
        rb4.AutoSize = True
        rb4.Location = New Point(70, 308)
        rb4.Name = "rb4"
        rb4.Size = New Size(316, 29)
        rb4.TabIndex = 5
        rb4.TabStop = True
        rb4.Text = vbTab & "Qué enseña un viaje a un lugar real."
        rb4.UseVisualStyleBackColor = True
        ' 
        ' btnSiguiente
        ' 
        btnSiguiente.Location = New Point(691, 421)
        btnSiguiente.Name = "btnSiguiente"
        btnSiguiente.Size = New Size(112, 34)
        btnSiguiente.TabIndex = 6
        btnSiguiente.Text = "Siguiente"
        btnSiguiente.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(961, 531)
        Controls.Add(btnSiguiente)
        Controls.Add(rb4)
        Controls.Add(rb3)
        Controls.Add(rb2)
        Controls.Add(rb1)
        Controls.Add(lblPregunta)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPregunta As Label
    Friend WithEvents rb1 As RadioButton
    Friend WithEvents rb2 As RadioButton
    Friend WithEvents rb3 As RadioButton
    Friend WithEvents rb4 As RadioButton
    Friend WithEvents btnSiguiente As Button
End Class
