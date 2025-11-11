<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRegister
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblSurname = New System.Windows.Forms.Label()
        Me.txtSurname = New System.Windows.Forms.TextBox()
        Me.lblNum = New System.Windows.Forms.Label()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.pnlPropertyDetails = New System.Windows.Forms.Panel()
        Me.grbLocation = New System.Windows.Forms.GroupBox()
        Me.rbtHigh = New System.Windows.Forms.RadioButton()
        Me.rbtLow = New System.Windows.Forms.RadioButton()
        Me.txtRooms = New System.Windows.Forms.TextBox()
        Me.lblRooms = New System.Windows.Forms.Label()
        Me.cmbProperty = New System.Windows.Forms.ComboBox()
        Me.lblProperty = New System.Windows.Forms.Label()
        Me.lblPropertyDetails = New System.Windows.Forms.Label()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnConfirm = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblRoomsWarning = New System.Windows.Forms.Label()
        Me.lblPropertyWarning = New System.Windows.Forms.Label()
        Me.lblLocationWarning = New System.Windows.Forms.Label()
        Me.lblContactWarning = New System.Windows.Forms.Label()
        Me.lblSurnameWarning = New System.Windows.Forms.Label()
        Me.lblNameWarning = New System.Windows.Forms.Label()
        Me.lstDetails = New System.Windows.Forms.ListBox()
        Me.pnlPropertyDetails.SuspendLayout()
        Me.grbLocation.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Monotype Corsiva", 24.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.LightGreen
        Me.lblTitle.Location = New System.Drawing.Point(13, 13)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(112, 39)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Sign up:"
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblFirstName.Location = New System.Drawing.Point(17, 64)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(60, 13)
        Me.lblFirstName.TabIndex = 1
        Me.lblFirstName.Text = "First Name:"
        '
        'txtName
        '
        Me.txtName.ForeColor = System.Drawing.Color.Black
        Me.txtName.Location = New System.Drawing.Point(122, 63)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(115, 20)
        Me.txtName.TabIndex = 2
        '
        'lblSurname
        '
        Me.lblSurname.AutoSize = True
        Me.lblSurname.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblSurname.Location = New System.Drawing.Point(17, 92)
        Me.lblSurname.Name = "lblSurname"
        Me.lblSurname.Size = New System.Drawing.Size(61, 13)
        Me.lblSurname.TabIndex = 3
        Me.lblSurname.Text = "Last Name:"
        '
        'txtSurname
        '
        Me.txtSurname.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtSurname.Location = New System.Drawing.Point(122, 89)
        Me.txtSurname.Name = "txtSurname"
        Me.txtSurname.Size = New System.Drawing.Size(115, 20)
        Me.txtSurname.TabIndex = 4
        '
        'lblNum
        '
        Me.lblNum.AutoSize = True
        Me.lblNum.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblNum.Location = New System.Drawing.Point(17, 122)
        Me.lblNum.Name = "lblNum"
        Me.lblNum.Size = New System.Drawing.Size(85, 13)
        Me.lblNum.TabIndex = 5
        Me.lblNum.Text = "Contact number:"
        '
        'txtContact
        '
        Me.txtContact.ForeColor = System.Drawing.SystemColors.Desktop
        Me.txtContact.Location = New System.Drawing.Point(122, 119)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(115, 20)
        Me.txtContact.TabIndex = 6
        '
        'pnlPropertyDetails
        '
        Me.pnlPropertyDetails.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.pnlPropertyDetails.Controls.Add(Me.grbLocation)
        Me.pnlPropertyDetails.Controls.Add(Me.txtRooms)
        Me.pnlPropertyDetails.Controls.Add(Me.lblRooms)
        Me.pnlPropertyDetails.Controls.Add(Me.cmbProperty)
        Me.pnlPropertyDetails.Controls.Add(Me.lblProperty)
        Me.pnlPropertyDetails.Controls.Add(Me.lblPropertyDetails)
        Me.pnlPropertyDetails.Location = New System.Drawing.Point(22, 161)
        Me.pnlPropertyDetails.Name = "pnlPropertyDetails"
        Me.pnlPropertyDetails.Size = New System.Drawing.Size(281, 185)
        Me.pnlPropertyDetails.TabIndex = 7
        '
        'grbLocation
        '
        Me.grbLocation.Controls.Add(Me.rbtHigh)
        Me.grbLocation.Controls.Add(Me.rbtLow)
        Me.grbLocation.Location = New System.Drawing.Point(74, 60)
        Me.grbLocation.Name = "grbLocation"
        Me.grbLocation.Size = New System.Drawing.Size(191, 46)
        Me.grbLocation.TabIndex = 18
        Me.grbLocation.TabStop = False
        Me.grbLocation.Text = "Location"
        '
        'rbtHigh
        '
        Me.rbtHigh.AutoSize = True
        Me.rbtHigh.Location = New System.Drawing.Point(100, 23)
        Me.rbtHigh.Name = "rbtHigh"
        Me.rbtHigh.Size = New System.Drawing.Size(85, 17)
        Me.rbtHigh.TabIndex = 3
        Me.rbtHigh.TabStop = True
        Me.rbtHigh.Text = "High Density"
        Me.rbtHigh.UseVisualStyleBackColor = True
        '
        'rbtLow
        '
        Me.rbtLow.AutoSize = True
        Me.rbtLow.Location = New System.Drawing.Point(6, 23)
        Me.rbtLow.Name = "rbtLow"
        Me.rbtLow.Size = New System.Drawing.Size(83, 17)
        Me.rbtLow.TabIndex = 2
        Me.rbtLow.TabStop = True
        Me.rbtLow.Text = "Low Density"
        Me.rbtLow.UseVisualStyleBackColor = True
        '
        'txtRooms
        '
        Me.txtRooms.Location = New System.Drawing.Point(187, 154)
        Me.txtRooms.Name = "txtRooms"
        Me.txtRooms.Size = New System.Drawing.Size(73, 20)
        Me.txtRooms.TabIndex = 7
        '
        'lblRooms
        '
        Me.lblRooms.AutoSize = True
        Me.lblRooms.Location = New System.Drawing.Point(17, 157)
        Me.lblRooms.Name = "lblRooms"
        Me.lblRooms.Size = New System.Drawing.Size(153, 13)
        Me.lblRooms.TabIndex = 6
        Me.lblRooms.Text = "Preferred number of Bedrooms:"
        '
        'cmbProperty
        '
        Me.cmbProperty.FormattingEnabled = True
        Me.cmbProperty.Items.AddRange(New Object() {"Flats & Apartments", "Townhouses", "Houses"})
        Me.cmbProperty.Location = New System.Drawing.Point(139, 112)
        Me.cmbProperty.Name = "cmbProperty"
        Me.cmbProperty.Size = New System.Drawing.Size(121, 21)
        Me.cmbProperty.TabIndex = 5
        '
        'lblProperty
        '
        Me.lblProperty.AutoSize = True
        Me.lblProperty.Location = New System.Drawing.Point(17, 120)
        Me.lblProperty.Name = "lblProperty"
        Me.lblProperty.Size = New System.Drawing.Size(88, 13)
        Me.lblProperty.TabIndex = 4
        Me.lblProperty.Text = "Type of Property:"
        '
        'lblPropertyDetails
        '
        Me.lblPropertyDetails.AutoSize = True
        Me.lblPropertyDetails.Font = New System.Drawing.Font("Monotype Corsiva", 14.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPropertyDetails.ForeColor = System.Drawing.Color.White
        Me.lblPropertyDetails.Location = New System.Drawing.Point(16, 14)
        Me.lblPropertyDetails.Name = "lblPropertyDetails"
        Me.lblPropertyDetails.Size = New System.Drawing.Size(123, 22)
        Me.lblPropertyDetails.TabIndex = 0
        Me.lblPropertyDetails.Text = "Property Details"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(212, 457)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 25)
        Me.btnCancel.TabIndex = 8
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnConfirm
        '
        Me.btnConfirm.Location = New System.Drawing.Point(390, 457)
        Me.btnConfirm.Name = "btnConfirm"
        Me.btnConfirm.Size = New System.Drawing.Size(78, 25)
        Me.btnConfirm.TabIndex = 9
        Me.btnConfirm.Text = "Confirm"
        Me.btnConfirm.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(299, 457)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(80, 25)
        Me.btnClear.TabIndex = 10
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'lblRoomsWarning
        '
        Me.lblRoomsWarning.ForeColor = System.Drawing.Color.Red
        Me.lblRoomsWarning.Location = New System.Drawing.Point(309, 304)
        Me.lblRoomsWarning.Name = "lblRoomsWarning"
        Me.lblRoomsWarning.Size = New System.Drawing.Size(181, 42)
        Me.lblRoomsWarning.TabIndex = 11
        Me.lblRoomsWarning.Text = "a valid number of bedrooms must be entered... please enter Number value and not l" & _
    "etters !!!"
        Me.lblRoomsWarning.Visible = False
        '
        'lblPropertyWarning
        '
        Me.lblPropertyWarning.AutoSize = True
        Me.lblPropertyWarning.ForeColor = System.Drawing.Color.Red
        Me.lblPropertyWarning.Location = New System.Drawing.Point(309, 276)
        Me.lblPropertyWarning.Name = "lblPropertyWarning"
        Me.lblPropertyWarning.Size = New System.Drawing.Size(174, 13)
        Me.lblPropertyWarning.TabIndex = 12
        Me.lblPropertyWarning.Text = "one Property type must be chosen!!"
        Me.lblPropertyWarning.Visible = False
        '
        'lblLocationWarning
        '
        Me.lblLocationWarning.AutoSize = True
        Me.lblLocationWarning.ForeColor = System.Drawing.Color.Red
        Me.lblLocationWarning.Location = New System.Drawing.Point(309, 248)
        Me.lblLocationWarning.Name = "lblLocationWarning"
        Me.lblLocationWarning.Size = New System.Drawing.Size(178, 13)
        Me.lblLocationWarning.TabIndex = 13
        Me.lblLocationWarning.Text = "One location area must be chosen !!"
        Me.lblLocationWarning.Visible = False
        '
        'lblContactWarning
        '
        Me.lblContactWarning.AutoSize = True
        Me.lblContactWarning.ForeColor = System.Drawing.Color.Red
        Me.lblContactWarning.Location = New System.Drawing.Point(309, 122)
        Me.lblContactWarning.Name = "lblContactWarning"
        Me.lblContactWarning.Size = New System.Drawing.Size(158, 13)
        Me.lblContactWarning.TabIndex = 14
        Me.lblContactWarning.Text = "Please enter a contact number!!"
        Me.lblContactWarning.Visible = False
        '
        'lblSurnameWarning
        '
        Me.lblSurnameWarning.AutoSize = True
        Me.lblSurnameWarning.ForeColor = System.Drawing.Color.Red
        Me.lblSurnameWarning.Location = New System.Drawing.Point(309, 92)
        Me.lblSurnameWarning.Name = "lblSurnameWarning"
        Me.lblSurnameWarning.Size = New System.Drawing.Size(144, 13)
        Me.lblSurnameWarning.TabIndex = 15
        Me.lblSurnameWarning.Text = "Last Name cannot be blank!!"
        Me.lblSurnameWarning.Visible = False
        '
        'lblNameWarning
        '
        Me.lblNameWarning.AutoSize = True
        Me.lblNameWarning.ForeColor = System.Drawing.Color.Red
        Me.lblNameWarning.Location = New System.Drawing.Point(309, 64)
        Me.lblNameWarning.Name = "lblNameWarning"
        Me.lblNameWarning.Size = New System.Drawing.Size(140, 13)
        Me.lblNameWarning.TabIndex = 16
        Me.lblNameWarning.Text = "First Name cannot be blank!"
        Me.lblNameWarning.Visible = False
        '
        'lstDetails
        '
        Me.lstDetails.FormattingEnabled = True
        Me.lstDetails.Location = New System.Drawing.Point(22, 352)
        Me.lstDetails.Name = "lstDetails"
        Me.lstDetails.Size = New System.Drawing.Size(372, 95)
        Me.lstDetails.TabIndex = 17
        '
        'frmRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(502, 494)
        Me.Controls.Add(Me.lstDetails)
        Me.Controls.Add(Me.lblNameWarning)
        Me.Controls.Add(Me.lblSurnameWarning)
        Me.Controls.Add(Me.lblContactWarning)
        Me.Controls.Add(Me.lblLocationWarning)
        Me.Controls.Add(Me.lblPropertyWarning)
        Me.Controls.Add(Me.lblRoomsWarning)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnConfirm)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.pnlPropertyDetails)
        Me.Controls.Add(Me.txtContact)
        Me.Controls.Add(Me.lblNum)
        Me.Controls.Add(Me.txtSurname)
        Me.Controls.Add(Me.lblSurname)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblFirstName)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "frmRegister"
        Me.Text = "Register Form"
        Me.pnlPropertyDetails.ResumeLayout(False)
        Me.pnlPropertyDetails.PerformLayout()
        Me.grbLocation.ResumeLayout(False)
        Me.grbLocation.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblFirstName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblSurname As System.Windows.Forms.Label
    Friend WithEvents txtSurname As System.Windows.Forms.TextBox
    Friend WithEvents lblNum As System.Windows.Forms.Label
    Friend WithEvents txtContact As System.Windows.Forms.TextBox
    Friend WithEvents pnlPropertyDetails As System.Windows.Forms.Panel
    Friend WithEvents lblRooms As System.Windows.Forms.Label
    Friend WithEvents cmbProperty As System.Windows.Forms.ComboBox
    Friend WithEvents lblProperty As System.Windows.Forms.Label
    Friend WithEvents rbtHigh As System.Windows.Forms.RadioButton
    Friend WithEvents rbtLow As System.Windows.Forms.RadioButton
    Friend WithEvents lblPropertyDetails As System.Windows.Forms.Label
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnConfirm As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents txtRooms As System.Windows.Forms.TextBox
    Friend WithEvents lblRoomsWarning As System.Windows.Forms.Label
    Friend WithEvents lblPropertyWarning As System.Windows.Forms.Label
    Friend WithEvents lblLocationWarning As System.Windows.Forms.Label
    Friend WithEvents lblContactWarning As System.Windows.Forms.Label
    Friend WithEvents lblSurnameWarning As System.Windows.Forms.Label
    Friend WithEvents lblNameWarning As System.Windows.Forms.Label
    Friend WithEvents grbLocation As System.Windows.Forms.GroupBox
    Friend WithEvents lstDetails As System.Windows.Forms.ListBox

End Class
