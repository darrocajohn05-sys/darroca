Imports Microsoft.VisualBasic.Devices

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        Dim radio As String
        Dim combo As String
        Dim hobbies As String
        If RadioButton1.Checked = True Then
            radio = RadioButton1.Text
        ElseIf RadioButton2.Checked = True Then
            radio = RadioButton2.Text
        Else
            MsgBox("Plss select one button")

        End If
        If ComboBox1.SelectedIndex <> -1 Then
            combo = ComboBox1.SelectedItem.ToString()

        Else
            MsgBox("Plss select one option")
        End If

        Dim selectedHobbies As New List(Of String)
        If CheckBox1.Checked Then
            selectedHobbies.Add(CheckBox1.Text)
        End If
        If CheckBox2.Checked Then
            selectedHobbies.Add(CheckBox2.Text)
        End If
        If CheckBox3.Checked Then
            selectedHobbies.Add(CheckBox3.Text)
        End If

        If selectedHobbies.Count > 0 Then
            hobbies = String.Join(", ", selectedHobbies)



        End If

        Label1.Text = hobbies
        Label2.Text = combo
        Label3.Text = radio
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        ComboBox1.Text = ""
        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        Label1.Text = ""
        Label2.Text = ""
        Label3.Text = ""


    End Sub


End Class
