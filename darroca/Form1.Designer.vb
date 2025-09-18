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
        btn1 = New Button()
        ComboBox1 = New ComboBox()
        CheckBox1 = New CheckBox()
        RadioButton1 = New RadioButton()
        Label1 = New Label()
        CheckBox2 = New CheckBox()
        RadioButton2 = New RadioButton()
        CheckBox3 = New CheckBox()
        lbl2 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        GroupBox2 = New GroupBox()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' btn1
        ' 
        btn1.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btn1.Location = New Point(231, 245)
        btn1.Name = "btn1"
        btn1.Size = New Size(122, 23)
        btn1.TabIndex = 0
        btn1.Text = "SHOW RESULTS"
        btn1.UseVisualStyleBackColor = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"BSIT", "BSHRM", "BSA", "BEED", "BSED", "BSBA", "BSMT", "BSCE"})
        ComboBox1.Location = New Point(232, 31)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 23)
        ComboBox1.TabIndex = 1
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        CheckBox1.Location = New Point(178, 204)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(69, 19)
        CheckBox1.TabIndex = 2
        CheckBox1.Text = "Reading"
        CheckBox1.UseVisualStyleBackColor = False
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(4, 32)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(56, 19)
        RadioButton1.TabIndex = 3
        RadioButton1.TabStop = True
        RadioButton1.Text = "MALE"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        Label1.Location = New Point(178, 299)
        Label1.Name = "Label1"
        Label1.Size = New Size(38, 15)
        Label1.TabIndex = 4
        Label1.Text = "label1"
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        CheckBox2.Location = New Point(271, 204)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(59, 19)
        CheckBox2.TabIndex = 5
        CheckBox2.Text = "Sports"
        CheckBox2.UseVisualStyleBackColor = False
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(3, 58)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(68, 19)
        RadioButton2.TabIndex = 6
        RadioButton2.TabStop = True
        RadioButton2.Text = "FEMALE"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        CheckBox3.Location = New Point(349, 204)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(58, 19)
        CheckBox3.TabIndex = 7
        CheckBox3.Text = "Music"
        CheckBox3.UseVisualStyleBackColor = False
        ' 
        ' lbl2
        ' 
        lbl2.AutoSize = True
        lbl2.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        lbl2.Location = New Point(247, 168)
        lbl2.Name = "lbl2"
        lbl2.Size = New Size(95, 15)
        lbl2.TabIndex = 9
        lbl2.Text = "SELECT HOBBIES"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        Label2.Location = New Point(271, 299)
        Label2.Name = "Label2"
        Label2.Size = New Size(41, 15)
        Label2.TabIndex = 11
        Label2.Text = "Label2"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        Label3.Location = New Point(366, 299)
        Label3.Name = "Label3"
        Label3.Size = New Size(41, 15)
        Label3.TabIndex = 12
        Label3.Text = "Label3"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        GroupBox2.Controls.Add(RadioButton2)
        GroupBox2.Controls.Add(RadioButton1)
        GroupBox2.Location = New Point(253, 71)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(77, 83)
        GroupBox2.TabIndex = 13
        GroupBox2.TabStop = False
        GroupBox2.Text = "GENDER"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(615, 510)
        Controls.Add(GroupBox2)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(lbl2)
        Controls.Add(CheckBox3)
        Controls.Add(CheckBox2)
        Controls.Add(Label1)
        Controls.Add(CheckBox1)
        Controls.Add(ComboBox1)
        Controls.Add(btn1)
        Name = "Form1"
        Text = "Form1"
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btn1 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents lbl2 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox2 As GroupBox

End Class
