Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            SerialPort1.PortName = TextBox1.Text ' Ejemplo: COM3
            SerialPort1.BaudRate = 9600
            SerialPort1.Open()
            MsgBox("Conexión establecida en " & SerialPort1.PortName)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB1_ON")
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB1_OFF")
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB2_ON")
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB2_OFF")
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB3_ON")
    End Sub
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB3_OFF")
    End Sub
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB4_ON")
    End Sub
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB4_OFF")
    End Sub
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB5_ON")
    End Sub
    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB5_OFF")
    End Sub
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB6_ON")
    End Sub
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("HAB6_OFF")
    End Sub
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("GARAGE_ABRIR")
    End Sub
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If SerialPort1.IsOpen Then SerialPort1.WriteLine("GARAGE_CERRAR")
    End Sub
End Class
