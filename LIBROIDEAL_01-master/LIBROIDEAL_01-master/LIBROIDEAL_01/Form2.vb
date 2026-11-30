Imports Microsoft.Data.Sqlite
Imports System.Collections.Generic
Imports System.IO
Imports System.Text

Public Class Form2

    Private ReadOnly respuestasElegidas As New List(Of Integer)
    Private ReadOnly rutaBD As String = Path.Combine(AppContext.BaseDirectory, "libros.db")

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        respuestasElegidas.Clear()
        MostrarPregunta(1)
    End Sub

    Private Sub MostrarPregunta(idPregunta As Integer)
        Dim botones = {rb1, rb2, rb3, rb4}

        Using conexion As New SqliteConnection($"Data Source={rutaBD};Mode=ReadOnly")
            conexion.Open()

            Using consulta = conexion.CreateCommand()
                consulta.CommandText =
                    "SELECT p.texto, o.texto, o.siguiente_id, o.id " &
                    "FROM Preguntas p " &
                    "JOIN Opciones o ON o.pregunta_id = p.id " &
                    "WHERE p.id = $id " &
                    "ORDER BY o.id"

                consulta.Parameters.AddWithValue("$id", idPregunta)

                Using filas = consulta.ExecuteReader()
                    For Each boton In botones
                        boton.Checked = False

                        If filas.Read() Then
                            lblPregunta.Text = filas.GetString(0)
                            boton.Text = filas.GetString(1)

                            ' El 0 indica que esta respuesta termina el cuestionario.
                            Dim siguiente As Integer = If(filas.IsDBNull(2), 0, filas.GetInt32(2))
                            Dim idRespuesta As Integer = filas.GetInt32(3)

                            boton.Tag = New Integer() {siguiente, idRespuesta}
                            boton.Visible = True
                        Else
                            boton.Tag = Nothing
                            boton.Visible = False
                        End If
                    Next
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnSiguiente_Click(sender As Object, e As EventArgs) Handles btnSiguiente.Click
        For Each boton In {rb1, rb2, rb3, rb4}
            If boton.Checked Then
                Dim datos = DirectCast(boton.Tag, Integer())
                Dim siguiente = datos(0)
                Dim idRespuesta = datos(1)

                respuestasElegidas.Add(idRespuesta)

                If siguiente = 0 Then
                    MostrarResultado()
                    Me.Close()
                Else
                    MostrarPregunta(siguiente)
                End If

                Return
            End If
        Next

        MessageBox.Show("Elige una respuesta para continuar.")
    End Sub

    Private Sub MostrarResultado()
        Dim resultado As New StringBuilder()
        Dim ids As String = "[" & String.Join(",", respuestasElegidas) & "]"

        Using conexion As New SqliteConnection($"Data Source={rutaBD};Mode=ReadOnly")
            conexion.Open()

            Using consulta = conexion.CreateCommand()
                consulta.CommandText =
                    "WITH elegidas AS (" &
                    "  SELECT genero_principal, genero_secundario FROM Opciones " &
                    "  WHERE id IN (SELECT value FROM json_each($ids))" &
                    "), coincidencias AS (" &
                    "  SELECT genero_principal AS genero, 2 AS puntos FROM elegidas " &
                    "  UNION ALL " &
                    "  SELECT genero_secundario, 1 FROM elegidas" &
                    "), totales AS (" &
                    "  SELECT genero, SUM(puntos) AS total FROM coincidencias " &
                    "  GROUP BY genero" &
                    ") " &
                    "SELECT l.genero, l.titulo, l.autor FROM Libros l " &
                    "JOIN totales t ON t.genero = l.genero " &
                    "WHERE t.total = (SELECT MAX(total) FROM totales) " &
                    "ORDER BY l.genero, l.titulo"

                consulta.Parameters.AddWithValue("$ids", ids)

                Using filas = consulta.ExecuteReader()
                    Dim generoAnterior As String = ""

                    While filas.Read()
                        Dim genero = filas.GetString(0)
                        Dim titulo = filas.GetString(1)
                        Dim autor = filas.GetString(2)

                        ' Escribe el género una sola vez, encima de sus libros.
                        If genero <> generoAnterior Then
                            If resultado.Length > 0 Then resultado.AppendLine()
                            resultado.AppendLine(genero)
                            generoAnterior = genero
                        End If

                        resultado.AppendLine(titulo & " — " & autor)
                    End While
                End Using
            End Using
        End Using

        Using pantalla As New Form3()
            pantalla.lblResultado.Text = resultado.ToString().TrimEnd()
            pantalla.ShowDialog(Me)
        End Using
    End Sub

    Private Sub lblPregunta_Click(sender As Object, e As EventArgs) Handles lblPregunta.Click

    End Sub
End Class