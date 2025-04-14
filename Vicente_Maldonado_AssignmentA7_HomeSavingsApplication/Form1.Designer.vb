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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        picSmartphone = New PictureBox()
        cboMonth = New ComboBox()
        lblMonthSavings = New Label()
        lblElectricSavings = New Label()
        btnStatistics = New Button()
        lblAverage = New Label()
        lblMaxMonth = New Label()
        CType(picSmartphone, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' picSmartphone
        ' 
        picSmartphone.Image = CType(resources.GetObject("picSmartphone.Image"), Image)
        picSmartphone.Location = New Point(0, 4)
        picSmartphone.Name = "picSmartphone"
        picSmartphone.Size = New Size(364, 226)
        picSmartphone.SizeMode = PictureBoxSizeMode.StretchImage
        picSmartphone.TabIndex = 0
        picSmartphone.TabStop = False
        ' 
        ' cboMonth
        ' 
        cboMonth.FormattingEnabled = True
        cboMonth.Location = New Point(530, 175)
        cboMonth.Name = "cboMonth"
        cboMonth.Size = New Size(121, 27)
        cboMonth.TabIndex = 1
        ' 
        ' lblMonthSavings
        ' 
        lblMonthSavings.AutoSize = True
        lblMonthSavings.Font = New Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMonthSavings.Location = New Point(236, 261)
        lblMonthSavings.Name = "lblMonthSavings"
        lblMonthSavings.Size = New Size(0, 25)
        lblMonthSavings.TabIndex = 2
        ' 
        ' lblElectricSavings
        ' 
        lblElectricSavings.AutoSize = True
        lblElectricSavings.Font = New Font("Tahoma", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblElectricSavings.Location = New Point(457, 67)
        lblElectricSavings.Name = "lblElectricSavings"
        lblElectricSavings.Size = New Size(295, 42)
        lblElectricSavings.TabIndex = 3
        lblElectricSavings.Text = "Electric Savings"
        ' 
        ' btnStatistics
        ' 
        btnStatistics.BackColor = Color.SteelBlue
        btnStatistics.Font = New Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStatistics.ForeColor = SystemColors.ButtonHighlight
        btnStatistics.Location = New Point(301, 295)
        btnStatistics.Name = "btnStatistics"
        btnStatistics.Size = New Size(216, 47)
        btnStatistics.TabIndex = 4
        btnStatistics.Text = "Display Statistics"
        btnStatistics.UseVisualStyleBackColor = False
        btnStatistics.Visible = False
        ' 
        ' lblAverage
        ' 
        lblAverage.AutoSize = True
        lblAverage.Font = New Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAverage.Location = New Point(236, 369)
        lblAverage.Name = "lblAverage"
        lblAverage.Size = New Size(0, 25)
        lblAverage.TabIndex = 5
        lblAverage.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblMaxMonth
        ' 
        lblMaxMonth.AutoSize = True
        lblMaxMonth.Font = New Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMaxMonth.Location = New Point(181, 416)
        lblMaxMonth.Name = "lblMaxMonth"
        lblMaxMonth.Size = New Size(0, 25)
        lblMaxMonth.TabIndex = 6
        lblMaxMonth.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 19F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Bisque
        ClientSize = New Size(800, 450)
        Controls.Add(lblMaxMonth)
        Controls.Add(lblAverage)
        Controls.Add(btnStatistics)
        Controls.Add(lblElectricSavings)
        Controls.Add(lblMonthSavings)
        Controls.Add(cboMonth)
        Controls.Add(picSmartphone)
        Name = "Form1"
        Text = "Smart Home Application"
        CType(picSmartphone, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents picSmartphone As PictureBox
    Friend WithEvents cboMonth As ComboBox
    Friend WithEvents lblMonthSavings As Label
    Friend WithEvents lblElectricSavings As Label
    Friend WithEvents btnStatistics As Button
    Friend WithEvents lblAverage As Label
    Friend WithEvents lblMaxMonth As Label

End Class
