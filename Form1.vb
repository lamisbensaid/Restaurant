Public Class Form1
    Dim prix As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'pour remplir la liste avec des cases en utilisant la programmation
        lstBoisson.Items.Add("Café")
        lstBoisson.Items.Add("Jus d'orange")
        lstBoisson.Items.Add("Eau minérale")
        lstBoisson.Items.Add("Citronnade")
    End Sub

    Private Sub btnCommander_Click(sender As Object, e As EventArgs) Handles btnCommander.Click
        Dim commande As String
        If rdPizza.Checked Then
            commande = "Pizza"
            prix = 10
        ElseIf rdBurger.Checked Then
            commande = "burger"
            prix = 8
        Else
            commande = "pate"
            prix = 15
        End If
        ' ctrl comme un compteur
        For Each ctrl In grSupplement.Controls
            If ctrl.Checked Then
                commande = commande + "  " + ctrl.text
                If ctrl.text = "fromage" Then
                    prix = prix + 2
                ElseIf ctrl.text = "frites" Then
                    prix = prix + 3
                ElseIf ctrl.text = "dessert" Then
                    prix = prix + 4
                End If
            End If
        Next
        commande = commande & " " & lstBoisson.SelectedItem
        prix = prix + 10
        lblAfficher.Text = commande & "total:" & prix
    End Sub
End Class
