Public Class mainForm
    Private Sub mainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim jeuVideos = DataAccess.GetListeJeuxVideo()
        Dim prixTotal As Double = 0.00

        For Each jeuVideo In jeuVideos
            dgvListeJeu.Rows.Add(jeuVideo("nom"), jeuVideo("possesseur"), jeuVideo("console"), jeuVideo("prix"), jeuVideo("nbre_joueurs_max"), jeuVideo("commentaires"))
            prixTotal += CDbl(jeuVideo("prix"))
        Next

        lblPrixTotal.Text = "Prix total : " + CStr(prixTotal) + " CHF"
    End Sub

    Private Sub dgvListeJeu_Cell_click(sender As Object, e As DataGridViewCellEventArgs) Handles dgvListeJeu.CellClick
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim cellValue = dgvListeJeu.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
            Console.WriteLine(cellValue)
            dgvJeuAQui.Rows.Add(cellValue)

        End If
    End Sub

    Private Sub btnQuit_Click(sender As Object, e As EventArgs) Handles btnQuit.Click
        Application.Exit()
    End Sub
End Class
