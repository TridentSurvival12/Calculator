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
        btnAdd = New Button()
        btnSubtract = New Button()
        txtNumber1 = New TextBox()
        txtNumber2 = New TextBox()
        txtResult = New TextBox()
        btnMultiply = New Button()
        btnDivide = New Button()
        SuspendLayout()
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(229, 278)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 23)
        btnAdd.TabIndex = 0
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnSubtract
        ' 
        btnSubtract.Location = New Point(310, 278)
        btnSubtract.Name = "btnSubtract"
        btnSubtract.Size = New Size(75, 23)
        btnSubtract.TabIndex = 1
        btnSubtract.Text = "Subtract"
        btnSubtract.UseVisualStyleBackColor = True
        ' 
        ' txtNumber1
        ' 
        txtNumber1.Location = New Point(341, 111)
        txtNumber1.Name = "txtNumber1"
        txtNumber1.Size = New Size(97, 23)
        txtNumber1.TabIndex = 2
        ' 
        ' txtNumber2
        ' 
        txtNumber2.Location = New Point(341, 191)
        txtNumber2.Name = "txtNumber2"
        txtNumber2.Size = New Size(97, 23)
        txtNumber2.TabIndex = 3
        ' 
        ' txtResult
        ' 
        txtResult.Location = New Point(341, 347)
        txtResult.Name = "txtResult"
        txtResult.Size = New Size(97, 23)
        txtResult.TabIndex = 4
        ' 
        ' btnMultiply
        ' 
        btnMultiply.Location = New Point(391, 278)
        btnMultiply.Name = "btnMultiply"
        btnMultiply.Size = New Size(75, 23)
        btnMultiply.TabIndex = 5
        btnMultiply.Text = "Multiply"
        btnMultiply.UseVisualStyleBackColor = True
        ' 
        ' btnDivide
        ' 
        btnDivide.Location = New Point(472, 278)
        btnDivide.Name = "btnDivide"
        btnDivide.Size = New Size(75, 23)
        btnDivide.TabIndex = 6
        btnDivide.Text = "Divide"
        btnDivide.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnDivide)
        Controls.Add(btnMultiply)
        Controls.Add(txtResult)
        Controls.Add(txtNumber2)
        Controls.Add(txtNumber1)
        Controls.Add(btnSubtract)
        Controls.Add(btnAdd)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAdd As Button
    Friend WithEvents btnSubtract As Button
    Friend WithEvents txtNumber1 As TextBox
    Friend WithEvents txtNumber2 As TextBox
    Friend WithEvents txtResult As TextBox
    Friend WithEvents btnMultiply As Button
    Friend WithEvents btnDivide As Button

End Class
