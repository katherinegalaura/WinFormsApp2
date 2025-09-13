Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Add courses to ComboBox
        ComboBox1.Items.AddRange(New String() {
            "BSIT", "BSHRM", "BSA", "BEED", "BSED", "BSBA", "BSMT", "BSCE"
        })
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Get course
        Dim course As String = If(ComboBox1.SelectedItem IsNot Nothing, ComboBox1.SelectedItem.ToString(), "None")

        ' Get hobbies
        Dim hobbies As String = ""
        If CheckBox1.Checked Then hobbies &= "Reading, "
        If CheckBox2.Checked Then hobbies &= "Watching Movies, "
        If CheckBox3.Checked Then hobbies &= "Sky Diving, "
        If hobbies.EndsWith(", ") Then hobbies = hobbies.Substring(0, hobbies.Length - 2)

        ' Get gender
        Dim gender As String = ""
        If RadioButton1.Checked Then
            gender = "Female"
        ElseIf RadioButton2.Checked Then
            gender = "Male"
        Else
            gender = "Unspecified"
        End If

        ' Display results in individual labels
        lblCourseResult.Text = course
        lblHobbiesResult.Text = hobbies
        lblGenderResult.Text = gender
    End Sub
End Class
