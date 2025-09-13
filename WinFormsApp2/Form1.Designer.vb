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
        ComboBox1 = New ComboBox()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox3 = New CheckBox()
        Label1 = New Label()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        Button1 = New Button()
        GroupBox1 = New GroupBox()
        lblCourseResult = New Label()
        lblHobbiesResult = New Label()
        lblGenderResult = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"BSIT", "BSHRM", "BSA", "BEED", "BSED", "BSBA", "BSMT", "BSCE"})
        ComboBox1.Location = New Point(276, 71)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 23)
        ComboBox1.TabIndex = 0
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(276, 115)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(69, 19)
        CheckBox1.TabIndex = 1
        CheckBox1.Text = "Reading"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(276, 140)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(118, 19)
        CheckBox2.TabIndex = 2
        CheckBox2.Text = "Watching Movies"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(276, 165)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(81, 19)
        CheckBox3.TabIndex = 3
        CheckBox3.Text = "Sky Diving"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(276, 97)
        Label1.Name = "Label1"
        Label1.Size = New Size(54, 15)
        Label1.TabIndex = 4
        Label1.Text = "HOBBIES"
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(24, 22)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(63, 19)
        RadioButton1.TabIndex = 5
        RadioButton1.TabStop = True
        RadioButton1.Text = "Female"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(24, 41)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(51, 19)
        RadioButton2.TabIndex = 6
        RadioButton2.TabStop = True
        RadioButton2.Text = "Male"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(327, 305)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 8
        Button1.Text = "SUBMIT"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(RadioButton1)
        GroupBox1.Controls.Add(RadioButton2)
        GroupBox1.Location = New Point(276, 203)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(177, 84)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        GroupBox1.Text = "GENDER"
        ' 
        ' lblCourseResult
        ' 
        lblCourseResult.AutoSize = True
        lblCourseResult.Location = New Point(251, 346)
        lblCourseResult.Name = "lblCourseResult"
        lblCourseResult.Size = New Size(0, 15)
        lblCourseResult.TabIndex = 13
        ' 
        ' lblHobbiesResult
        ' 
        lblHobbiesResult.AutoSize = True
        lblHobbiesResult.Location = New Point(251, 372)
        lblHobbiesResult.Name = "lblHobbiesResult"
        lblHobbiesResult.Size = New Size(0, 15)
        lblHobbiesResult.TabIndex = 14
        ' 
        ' lblGenderResult
        ' 
        lblGenderResult.AutoSize = True
        lblGenderResult.Location = New Point(251, 387)
        lblGenderResult.Name = "lblGenderResult"
        lblGenderResult.Size = New Size(0, 15)
        lblGenderResult.TabIndex = 15
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(709, 450)
        Controls.Add(lblGenderResult)
        Controls.Add(lblHobbiesResult)
        Controls.Add(lblCourseResult)
        Controls.Add(GroupBox1)
        Controls.Add(Button1)
        Controls.Add(Label1)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(ComboBox1)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents Button1 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblCourseResult As Label
    Friend WithEvents lblHobbiesResult As Label
    Friend WithEvents lblGenderResult As Label

End Class
