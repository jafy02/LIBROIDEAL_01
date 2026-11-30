<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        lblResultado = New Label()
        SuspendLayout()
        ' 
        ' lblResultado
        ' 
        lblResultado.AutoSize = True
        lblResultado.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        lblResultado.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResultado.ForeColor = Color.FromArgb(CByte(70), CByte(55), CByte(45))
        lblResultado.Location = New Point(60, 65)
        lblResultado.Margin = New Padding(2, 0, 2, 0)
        lblResultado.Name = "lblResultado"
        lblResultado.Padding = New Padding(25)
        lblResultado.Size = New Size(73, 78)
        lblResultado.TabIndex = 0
        lblResultado.Text = "0"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(236))
        ClientSize = New Size(882, 533)
        Controls.Add(lblResultado)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2, 2, 2, 2)
        MaximizeBox = False
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Libro Ideal - Tus recomendaciones"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblResultado As Label
End Class
