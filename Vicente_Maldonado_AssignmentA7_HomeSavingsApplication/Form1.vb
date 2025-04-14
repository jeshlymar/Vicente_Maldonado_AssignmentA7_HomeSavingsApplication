Public Class Form1
    Dim Month() As String
    Dim Savings() As Double


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim lines() As String = IO.File.ReadAllLines("C:\Users\vjesh\source\repos\Vicente_Maldonado_AssignmentA7_HomeSavingsApplication\Vicente_Maldonado_AssignmentA7_HomeSavingsApplication\savings.txt")
        Dim numEntries As Integer = lines.Length \ 2
        ReDim Month(numEntries - 1)
        ReDim Savings(numEntries - 1)

        Dim idx As Integer = 0
        For m As Integer = 0 To lines.Length - 1 Step 2
            Month(idx) = lines(m).Trim()
            Savings(idx) = Double.Parse(lines(m + 1).Trim())
            idx += 1
        Next
        cboMonth.Items.AddRange(Month)

    End Sub
    Private Sub cboMonths_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMonth.SelectedIndexChanged
        Dim index As Integer = cboMonth.SelectedIndex
        If index >= 0 Then
            lblMonthSavings.Text = $"The electric savings for {Month(index)} is ${Savings(index):0.00}"
            btnStatistics.Visible = True
        End If
    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        Dim maxValue As Double = Savings(0)
        Dim maxIndex As Integer = 0
        Dim total As Double = 0

        For m As Integer = 0 To Savings.Length - 1
            total += Savings(m)
            If Savings(m) > maxValue Then
                maxValue = Savings(m)
                maxIndex = m
            End If
        Next

        Dim average As Double = total / Savings.Length

        lblAverage.Text = $"The Average Monthly Savings: ${average:0.00}"
        lblMaxMonth.Text = $"{Month(maxIndex)} Had The Most Significant Monthly Savings"
    End Sub
End Class
