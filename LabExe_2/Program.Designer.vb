<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Program
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.opnCountdown = New System.Windows.Forms.Button()
        Me.SimpleToDoList = New System.Windows.Forms.Button()
        Me.opnTempConverter = New System.Windows.Forms.Button()
        Me.opnSimpleCalculator = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'opnCountdown
        '
        Me.opnCountdown.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.opnCountdown.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.opnCountdown.Location = New System.Drawing.Point(0, 358)
        Me.opnCountdown.Name = "opnCountdown"
        Me.opnCountdown.Size = New System.Drawing.Size(800, 23)
        Me.opnCountdown.TabIndex = 12
        Me.opnCountdown.Text = "Coundown"
        Me.opnCountdown.UseVisualStyleBackColor = True
        '
        'SimpleToDoList
        '
        Me.SimpleToDoList.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.SimpleToDoList.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.SimpleToDoList.Location = New System.Drawing.Point(0, 381)
        Me.SimpleToDoList.Name = "SimpleToDoList"
        Me.SimpleToDoList.Size = New System.Drawing.Size(800, 23)
        Me.SimpleToDoList.TabIndex = 11
        Me.SimpleToDoList.Text = "To-do-List"
        Me.SimpleToDoList.UseVisualStyleBackColor = True
        '
        'opnTempConverter
        '
        Me.opnTempConverter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.opnTempConverter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.opnTempConverter.Location = New System.Drawing.Point(0, 404)
        Me.opnTempConverter.Name = "opnTempConverter"
        Me.opnTempConverter.Size = New System.Drawing.Size(800, 23)
        Me.opnTempConverter.TabIndex = 10
        Me.opnTempConverter.Text = "Temp Converter"
        Me.opnTempConverter.UseVisualStyleBackColor = True
        '
        'opnSimpleCalculator
        '
        Me.opnSimpleCalculator.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.opnSimpleCalculator.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.opnSimpleCalculator.Location = New System.Drawing.Point(0, 427)
        Me.opnSimpleCalculator.Name = "opnSimpleCalculator"
        Me.opnSimpleCalculator.Size = New System.Drawing.Size(800, 23)
        Me.opnSimpleCalculator.TabIndex = 9
        Me.opnSimpleCalculator.Text = "Calculator"
        Me.opnSimpleCalculator.UseVisualStyleBackColor = True
        '
        'Program
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.opnCountdown)
        Me.Controls.Add(Me.SimpleToDoList)
        Me.Controls.Add(Me.opnTempConverter)
        Me.Controls.Add(Me.opnSimpleCalculator)
        Me.Name = "Program"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents opnCountdown As Button
    Private WithEvents SimpleToDoList As Button
    Private WithEvents opnTempConverter As Button
    Private WithEvents opnSimpleCalculator As Button
End Class
