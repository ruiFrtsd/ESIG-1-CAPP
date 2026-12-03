<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CalculDuSalaireNetForm
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.lblSalaireBrut = New System.Windows.Forms.Label()
        Me.lblCotisationAVS = New System.Windows.Forms.Label()
        Me.lblCaisseDeRetraite = New System.Windows.Forms.Label()
        Me.lblCotisationChomage = New System.Windows.Forms.Label()
        Me.lblCna = New System.Windows.Forms.Label()
        Me.lblSalaireNet = New System.Windows.Forms.Label()
        Me.btnQuitter = New System.Windows.Forms.Button()
        Me.btnCalculer = New System.Windows.Forms.Button()
        Me.btnEffacer = New System.Windows.Forms.Button()
        Me.txtSalaireBrut = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'lblTitre
        '
        Me.lblTitre.AutoSize = True
        Me.lblTitre.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitre.Location = New System.Drawing.Point(12, 9)
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Size = New System.Drawing.Size(328, 37)
        Me.lblTitre.TabIndex = 0
        Me.lblTitre.Text = "Calcul du salaire net"
        '
        'lblSalaireBrut
        '
        Me.lblSalaireBrut.AutoSize = True
        Me.lblSalaireBrut.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalaireBrut.Location = New System.Drawing.Point(16, 93)
        Me.lblSalaireBrut.Name = "lblSalaireBrut"
        Me.lblSalaireBrut.Size = New System.Drawing.Size(185, 20)
        Me.lblSalaireBrut.TabIndex = 1
        Me.lblSalaireBrut.Text = "Entrez votre salaire brut :"
        '
        'lblCotisationAVS
        '
        Me.lblCotisationAVS.AutoSize = True
        Me.lblCotisationAVS.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCotisationAVS.Location = New System.Drawing.Point(16, 170)
        Me.lblCotisationAVS.Name = "lblCotisationAVS"
        Me.lblCotisationAVS.Size = New System.Drawing.Size(279, 20)
        Me.lblCotisationAVS.TabIndex = 3
        Me.lblCotisationAVS.Text = "Cotisation AVS (5,3% du salaire brut) :"
        '
        'lblCaisseDeRetraite
        '
        Me.lblCaisseDeRetraite.AutoSize = True
        Me.lblCaisseDeRetraite.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCaisseDeRetraite.Location = New System.Drawing.Point(16, 215)
        Me.lblCaisseDeRetraite.Name = "lblCaisseDeRetraite"
        Me.lblCaisseDeRetraite.Size = New System.Drawing.Size(295, 20)
        Me.lblCaisseDeRetraite.TabIndex = 4
        Me.lblCaisseDeRetraite.Text = "Caisse de retraite (6,5% du salaire brut) :"
        '
        'lblCotisationChomage
        '
        Me.lblCotisationChomage.AutoSize = True
        Me.lblCotisationChomage.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCotisationChomage.Location = New System.Drawing.Point(16, 265)
        Me.lblCotisationChomage.Name = "lblCotisationChomage"
        Me.lblCotisationChomage.Size = New System.Drawing.Size(312, 20)
        Me.lblCotisationChomage.TabIndex = 5
        Me.lblCotisationChomage.Text = "Cotisation chômage (1,1% du salaire brut) :"
        '
        'lblCna
        '
        Me.lblCna.AutoSize = True
        Me.lblCna.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCna.Location = New System.Drawing.Point(16, 315)
        Me.lblCna.Name = "lblCna"
        Me.lblCna.Size = New System.Drawing.Size(204, 20)
        Me.lblCna.TabIndex = 6
        Me.lblCna.Text = "CNA (0,4% du salaire brut) :"
        '
        'lblSalaireNet
        '
        Me.lblSalaireNet.AutoSize = True
        Me.lblSalaireNet.CausesValidation = False
        Me.lblSalaireNet.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalaireNet.Location = New System.Drawing.Point(16, 378)
        Me.lblSalaireNet.Name = "lblSalaireNet"
        Me.lblSalaireNet.Size = New System.Drawing.Size(111, 20)
        Me.lblSalaireNet.TabIndex = 7
        Me.lblSalaireNet.Text = "Salaire net : "
        '
        'btnQuitter
        '
        Me.btnQuitter.Location = New System.Drawing.Point(713, 12)
        Me.btnQuitter.Name = "btnQuitter"
        Me.btnQuitter.Size = New System.Drawing.Size(75, 23)
        Me.btnQuitter.TabIndex = 10
        Me.btnQuitter.Text = "Quitter"
        Me.btnQuitter.UseVisualStyleBackColor = True
        '
        'btnCalculer
        '
        Me.btnCalculer.Location = New System.Drawing.Point(713, 90)
        Me.btnCalculer.Name = "btnCalculer"
        Me.btnCalculer.Size = New System.Drawing.Size(75, 23)
        Me.btnCalculer.TabIndex = 8
        Me.btnCalculer.Text = "Calculer"
        Me.btnCalculer.UseVisualStyleBackColor = True
        '
        'btnEffacer
        '
        Me.btnEffacer.Location = New System.Drawing.Point(632, 90)
        Me.btnEffacer.Name = "btnEffacer"
        Me.btnEffacer.Size = New System.Drawing.Size(75, 23)
        Me.btnEffacer.TabIndex = 9
        Me.btnEffacer.Text = "Effacer"
        Me.btnEffacer.UseVisualStyleBackColor = True
        '
        'txtSalaireBrut
        '
        Me.txtSalaireBrut.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalaireBrut.Location = New System.Drawing.Point(276, 90)
        Me.txtSalaireBrut.Name = "txtSalaireBrut"
        Me.txtSalaireBrut.Size = New System.Drawing.Size(120, 26)
        Me.txtSalaireBrut.TabIndex = 2
        '
        'CalculDuSalaireNetForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnEffacer)
        Me.Controls.Add(Me.btnCalculer)
        Me.Controls.Add(Me.btnQuitter)
        Me.Controls.Add(Me.lblSalaireNet)
        Me.Controls.Add(Me.lblCna)
        Me.Controls.Add(Me.lblCotisationChomage)
        Me.Controls.Add(Me.lblCaisseDeRetraite)
        Me.Controls.Add(Me.lblCotisationAVS)
        Me.Controls.Add(Me.txtSalaireBrut)
        Me.Controls.Add(Me.lblSalaireBrut)
        Me.Controls.Add(Me.lblTitre)
        Me.Name = "CalculDuSalaireNetForm"
        Me.Text = "Calcul du salaire net"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitre As Label
    Friend WithEvents lblSalaireBrut As Label
    Friend WithEvents lblCotisationAVS As Label
    Friend WithEvents lblCaisseDeRetraite As Label
    Friend WithEvents lblCotisationChomage As Label
    Friend WithEvents lblCna As Label
    Friend WithEvents lblSalaireNet As Label
    Friend WithEvents btnQuitter As Button
    Friend WithEvents btnCalculer As Button
    Friend WithEvents btnEffacer As Button
    Friend WithEvents txtSalaireBrut As TextBox
End Class
