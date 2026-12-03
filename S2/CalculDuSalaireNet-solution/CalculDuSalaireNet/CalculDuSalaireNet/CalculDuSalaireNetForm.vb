' -----------------------------------------
' @author Clément Vogt
' @version 1.1
' -----------------------------------------
Public Class CalculDuSalaireNetForm
    Const PCT_AVS = 5.3
    Const PCT_RETRAITE = 6.5
    Const PCT_CHOMAGE = 1.1
    Const PCT_CNA = 0.4
    Const MONNAIE = "CHF"

    Private Function SalaireBrutValide() As Boolean
        Return EstDouble(txtSalaireBrut.Text) AndAlso CDbl(txtSalaireBrut.Text) > 0
    End Function

    Private Sub GererActivationControles(Optional calculTermine As Boolean = False)
        If calculTermine = True Then
            txtSalaireBrut.Enabled = False
            btnCalculer.Enabled = False
            btnEffacer.Enabled = True
        Else
            txtSalaireBrut.Enabled = True
            If txtSalaireBrut.Text = "" Then
                btnCalculer.Enabled = False
                btnEffacer.Enabled = False
                txtSalaireBrut.BackColor = Color.White
            Else
                btnEffacer.Enabled = True
                If SalaireBrutValide() Then
                    btnCalculer.Enabled = True
                    txtSalaireBrut.BackColor = Color.White
                Else
                    btnCalculer.Enabled = False
                    txtSalaireBrut.BackColor = Color.Red
                End If
            End If
        End If
    End Sub

    Private Function FormatEtArrondiAu5Centimes(nombre As Double) As String
        Dim arrondi = (Math.Round(100 * nombre / 5) * 5) / 100
        Return $"{arrondi:0.00}"
    End Function
    Private Function EstDouble(valeur As String) As Boolean
        Return Double.TryParse(valeur, New Double())
    End Function

    Private Function CalculerCotisation(taux As Double, salaire As Double) As Double
        Return (taux / 100) * salaire
    End Function

    Private Sub InitialiserLibelles()
        txtSalaireBrut.Clear()
        lblCotisationAVS.Text = $"Cotisation AVS ({PCT_AVS}% du salaire brut) :"
        lblCaisseDeRetraite.Text = $"Caisse de retraite ({PCT_RETRAITE}% du salaire brut) :"
        lblCotisationChomage.Text = $"Cotisation chômage ({PCT_CHOMAGE}% du salaire brut) :"
        lblCna.Text = $"CNA ({PCT_CNA}% du salaire brut) :"
        lblSalaireNet.Text = $"Salaire net :"
    End Sub

    Private Sub btnEffacer_Click(sender As Object, e As EventArgs) Handles btnEffacer.Click
        InitialiserLibelles()
        GererActivationControles()
    End Sub

    Private Sub btnCalculer_Click(sender As Object, e As EventArgs) Handles btnCalculer.Click
        Dim salaireBrut = CDbl(txtSalaireBrut.Text)

        Dim cotisationAVS = CalculerCotisation(PCT_AVS, salaireBrut)
        Dim caisseDeRetraite = CalculerCotisation(PCT_RETRAITE, salaireBrut)
        Dim cotisationChomage = CalculerCotisation(PCT_CHOMAGE, salaireBrut)
        Dim cna = CalculerCotisation(PCT_CNA, salaireBrut)

        Dim salaireNet = salaireBrut - cotisationAVS - caisseDeRetraite - cotisationChomage - cna

        lblCotisationAVS.Text += $" {FormatEtArrondiAu5Centimes(cotisationAVS)} {MONNAIE}"
        lblCaisseDeRetraite.Text += $" {FormatEtArrondiAu5Centimes(caisseDeRetraite)} {MONNAIE}"
        lblCotisationChomage.Text += $" {FormatEtArrondiAu5Centimes(cotisationChomage)} {MONNAIE}"
        lblCna.Text += $" {FormatEtArrondiAu5Centimes(cna)} {MONNAIE}"
        lblSalaireNet.Text += $" {FormatEtArrondiAu5Centimes(salaireNet)} {MONNAIE}"

        GererActivationControles(calculTermine:=True)
    End Sub

    Private Sub btnQuitter_Click(sender As Object, e As EventArgs) Handles btnQuitter.Click
        Application.Exit()
    End Sub

    Private Sub txtSalaireBrut_TextChanged(sender As Object, e As EventArgs) Handles txtSalaireBrut.TextChanged
        GererActivationControles()
    End Sub

    Private Sub CalculDuSalaireNetForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GererActivationControles()
    End Sub
End Class
