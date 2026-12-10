' -----------------------------------------
' @author Clément Vogt
' @version 1.1
' -----------------------------------------
Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Récupération de la liste des personnes à l'aide d'une fonction ObtenirPersonnes() se trouvant dans le module DataAccess
        Dim personnes = DataAccess.ObtenirPersonnes()

        ' Ajout des personnes à la DataGridView
        For Each personne In personnes
            dgvDemo.Rows.Add(personne("ID"), personne("Nom"))
        Next

        ' Configuration de ComboBox simple avec les noms
        For Each personne In personnes
            cmbSimple.Items.Add(personne("Nom"))
        Next

        ' Configuration de ComboBox avec KeyValuePair
        cmbKVP.DisplayMember = "Value"

        For Each personne In personnes
            Dim kvp = New KeyValuePair(Of Integer, String)(CInt(personne("ID")), CStr(personne("Nom")))
            cmbKVP.Items.Add(kvp)
        Next
    End Sub

    Private Sub btnAfficher_Click(sender As Object, e As EventArgs) Handles btnAfficher.Click
        ' Accéder aux valeurs de DataGridView
        If dgvDemo.Rows.Count > 0 Then
            Dim idPersonne = dgvDemo.SelectedRows(0).Cells(dgvColID.Index).Value
            Dim nomPersonne = dgvDemo.SelectedRows(0).Cells(dgvColNom.Index).Value
            MessageBox.Show($"Personne ID: {idPersonne}, Nom: {nomPersonne}")
        End If

        ' Accéder aux valeurs de ComboBox simple
        If cmbSimple.SelectedIndex >= 0 Then
            MessageBox.Show($"Nom: {cmbSimple.SelectedItem}")
        End If

        ' Accéder aux valeurs de ComboBox avec KeyValuePair
        If cmbKVP.SelectedIndex >= 0 Then
            Dim kvp = CType(cmbKVP.SelectedItem, KeyValuePair(Of Integer, String))
            MessageBox.Show($"Personne ID: {kvp.Key}, Nom: {kvp.Value}")
        End If

        ' Parcours de la DataGridView et affichage des noms dans la console
        Console.WriteLine("DataGridView - Noms des personnes:")
        For i = 0 To dgvDemo.Rows.Count - 1
            Console.WriteLine(dgvDemo.Rows(i).Cells(dgvColNom.Index).Value)
        Next

        ' Parcours de la ComboBox avec KeyValuePair et affichage des noms dans la console
        Console.WriteLine("\nComboBox avec KeyValuePair - Noms des personnes:")
        For i = 0 To cmbKVP.Items.Count - 1
            Dim kvp = CType(cmbKVP.Items(i), KeyValuePair(Of Integer, String))
            Console.WriteLine(kvp.Value)
        Next
    End Sub

    ' Gère l'événement de clic sur une cellule de la DataGridView
    Private Sub dgvDemo_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDemo.CellClick
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim cellValue = dgvDemo.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
            MessageBox.Show($"Valeur de la cellule cliquée: {cellValue}")
        End If
    End Sub
End Class
