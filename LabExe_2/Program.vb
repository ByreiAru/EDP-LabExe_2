Public Class Program
    Private Sub opnSimpleCalculator_Click(sender As Object, e As EventArgs) Handles opnSimpleCalculator.Click
        Dim calc As New SimpleCalculator()
        calc.ShowDialog()
    End Sub

    Private Sub opnTempConverter_Click(sender As Object, e As EventArgs) Handles opnTempConverter.Click
        Dim TempConv As New TemperatureConverter()
        TempConv.ShowDialog()
    End Sub

    Private Sub opnCountdown_Click(sender As Object, e As EventArgs) Handles opnCountdown.Click
        Dim Countdown As New SimpleCountdown()
        Countdown.ShowDialog()
    End Sub

    Private Sub button2_Click(sender As Object, e As EventArgs) Handles SimpleToDoList.Click
        Dim ToDoList As New SimpleToDoList()
        ToDoList.ShowDialog()
    End Sub

End Class
