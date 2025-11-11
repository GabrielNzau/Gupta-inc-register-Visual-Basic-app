Public Class frmRegister

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()

    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        lblContactWarning.Visible = False
        lblLocationWarning.Visible = False
        lblNameWarning.Visible = False
        lblPropertyWarning.Visible = False
        lblRoomsWarning.Visible = False
        lblSurnameWarning.Visible = False

        Dim name As String
        Dim surname As String
        Dim contact As String
        Dim propertyType As Double
        Dim bedrooms As Double
        Dim flats As Double
        Dim townhouses As Double
        Dim houses As Double
        Dim roomPrices As Double
        Dim TotalPrice As Double
        Const water As Double = 1.01
        Dim totalRent As Double
       


        If Not CheckedInput() Then

            Dim msg As String = "One or more piece of information entered is missing or was entered improperly "
            MessageBox.Show(msg)
        Else
            If rbtHigh.Checked Then
                flats = 2500
                townhouses = 2000
                houses = 2000
                roomPrices = 1000
            End If
            If rbtLow.Checked Then
                flats = 5000
                townhouses = 5000
                houses = 10000
                roomPrices = 2000
            End If

            type_Property(propertyType, flats, townhouses, houses)
            bedrooms = CDbl(txtRooms.Text)
            name = txtName.Text
            surname = txtSurname.Text
            contact = txtContact.Text

            TotalPrice = (propertyType + (bedrooms * roomPrices))
            totalRent = (TotalPrice * water)

            lstDetails.Items.Add("Customer Name: " & "" & name & " " & surname)
            lstDetails.Items.Add("Contact number: " & "" & contact)
            lstDetails.Items.Add("Total monthly  rent: " & totalRent)
        End If


    End Sub

    Function type_Property(propertyType As Double, flats As Double, townhouses As Double, houses As Double) As Double
        If cmbProperty.SelectedIndex = 0 Then
            propertyType = flats
        ElseIf cmbProperty.SelectedIndex = 1 Then
            propertyType = townhouses
        ElseIf cmbProperty.SelectedIndex = 2 Then
            propertyType = houses
        End If
        Return propertyType
    End Function


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lblContactWarning.Visible = False 'error message deleted
        lblLocationWarning.Visible = False
        lblNameWarning.Visible = False
        lblPropertyWarning.Visible = False
        lblRoomsWarning.Visible = False
        lblSurnameWarning.Visible = False

        txtContact.Clear()
        txtName.Clear()
        txtSurname.Clear()
        txtRooms.Clear()
        lstDetails.Items.Clear()


    End Sub
    Function CheckedInput() As Boolean
        If (txtName.Text = "") Then
            lblNameWarning.Visible = True
            Return False
        ElseIf (txtSurname.Text = "") Then
            lblSurnameWarning.Visible = True
            Return False
        ElseIf (Not IsNumeric(txtContact.Text)) Then
            lblContactWarning.Visible = True
            Return False
        ElseIf ((Not rbtHigh.Checked) And (Not rbtLow.Checked)) Then
            lblLocationWarning.Visible = True
            Return False
        ElseIf (Not IsNumeric(txtRooms.Text)) Then
            lblRoomsWarning.Visible = True
            Return False
        Else
            Return True
        End If
    End Function

End Class
