Public Class mainForm
    Private Sub mainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnCalculer.Enabled = False
        btnEffacer.Enabled = False
        modificateurEtatLbl(False)
    End Sub

    Private Sub txtSalaireInput_TextChanged(sender As Object, e As EventArgs) Handles txtSalaireInput.TextChanged
        activerLesboutons()
    End Sub

    Private Sub btnCalculer_Click(sender As Object, e As EventArgs) Handles btnCalculer.Click
        Dim valeur As Integer = CInt(txtSalaireInput.Text)

        Dim valeurAVS As Double = Math.Round((valeur / 100) * 5.3, 2)
        Dim valeurRetraite As Double = Math.Round((valeur / 100) * 6.5, 2)
        Dim valeurChomage As Double = Math.Round((valeur / 100) * 1.1, 2)
        Dim valeurCNA As Double = Math.Round((valeur / 100) * 0.4, 2)

        lblCotisationAVSResult.Text = valeurAVS.ToString("####0.00") + " CHF"
        lblCaisseRetraiteResult.Text = valeurRetraite.ToString("####0.00") + " CHF"
        lblCotisationChomageResult.Text = valeurChomage.ToString("####0.00") + " CHF"
        lblCNAResult.Text = valeurCNA.ToString("####0.00") + " CHF"

        lblSalaireNetResult.Text = (valeur - (valeurAVS + valeurRetraite + valeurChomage + valeurCNA)).ToString("####0.00") + " CHF"

        modificateurEtatLbl(True)
        txtSalaireInput.Enabled = False
        btnCalculer.Enabled = False
    End Sub

    Private Sub btnEffacer_Click(sender As Object, e As EventArgs) Handles btnEffacer.Click
        modificateurEtatLbl(False)
        txtSalaireInput.Text = ""
        txtSalaireInput.Enabled = True
    End Sub

    Private Sub btnQuitter_Click(sender As Object, e As EventArgs) Handles btnQuitter.Click
        Application.Exit()
    End Sub

    Private Sub activerLesboutons()
        btnCalculer.Enabled = VerificationTexteValide()
        btnEffacer.Enabled = VerificationTexteValide()
    End Sub

    Private Function VerificationTexteValide() As Boolean
        If txtSalaireInput.Text <> "" AndAlso Integer.TryParse(txtSalaireInput.Text, New Integer()) Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub modificateurEtatLbl(toSet As Boolean)
        lblCaisseRetraiteResult.Visible = toSet
        lblCNAResult.Visible = toSet
        lblCotisationAVSResult.Visible = toSet
        lblCotisationChomageResult.Visible = toSet
        lblSalaireNetResult.Visible = toSet
    End Sub
End Class
