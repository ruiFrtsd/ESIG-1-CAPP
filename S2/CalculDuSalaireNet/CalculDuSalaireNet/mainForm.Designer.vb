<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mainForm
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
        Me.btnCalculer = New System.Windows.Forms.Button()
        Me.btnEffacer = New System.Windows.Forms.Button()
        Me.btnQuitter = New System.Windows.Forms.Button()
        Me.txtSalaireInput = New System.Windows.Forms.TextBox()
        Me.lblSalaireNetResult = New System.Windows.Forms.Label()
        Me.lblCNAResult = New System.Windows.Forms.Label()
        Me.lblCotisationChomageResult = New System.Windows.Forms.Label()
        Me.lblCaisseRetraiteResult = New System.Windows.Forms.Label()
        Me.lblCotisationAVSResult = New System.Windows.Forms.Label()
        Me.lblSalaireNet = New System.Windows.Forms.Label()
        Me.lblCNA = New System.Windows.Forms.Label()
        Me.lblCotisationChomage = New System.Windows.Forms.Label()
        Me.lblCaisseRetraite = New System.Windows.Forms.Label()
        Me.lblCotisationAVS = New System.Windows.Forms.Label()
        Me.lblEntrezSalaire = New System.Windows.Forms.Label()
        Me.lblTitre = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnCalculer
        '
        Me.btnCalculer.Location = New System.Drawing.Point(700, 103)
        Me.btnCalculer.Name = "btnCalculer"
        Me.btnCalculer.Size = New System.Drawing.Size(75, 23)
        Me.btnCalculer.TabIndex = 31
        Me.btnCalculer.Text = "Calculer"
        Me.btnCalculer.UseVisualStyleBackColor = True
        '
        'btnEffacer
        '
        Me.btnEffacer.Location = New System.Drawing.Point(616, 103)
        Me.btnEffacer.Name = "btnEffacer"
        Me.btnEffacer.Size = New System.Drawing.Size(75, 23)
        Me.btnEffacer.TabIndex = 30
        Me.btnEffacer.Text = "Effacer"
        Me.btnEffacer.UseVisualStyleBackColor = True
        '
        'btnQuitter
        '
        Me.btnQuitter.Location = New System.Drawing.Point(700, 25)
        Me.btnQuitter.Name = "btnQuitter"
        Me.btnQuitter.Size = New System.Drawing.Size(75, 23)
        Me.btnQuitter.TabIndex = 29
        Me.btnQuitter.Text = "Quitter"
        Me.btnQuitter.UseVisualStyleBackColor = True
        '
        'txtSalaireInput
        '
        Me.txtSalaireInput.Location = New System.Drawing.Point(358, 105)
        Me.txtSalaireInput.Name = "txtSalaireInput"
        Me.txtSalaireInput.Size = New System.Drawing.Size(100, 20)
        Me.txtSalaireInput.TabIndex = 28
        '
        'lblSalaireNetResult
        '
        Me.lblSalaireNetResult.AutoSize = True
        Me.lblSalaireNetResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalaireNetResult.Location = New System.Drawing.Point(355, 384)
        Me.lblSalaireNetResult.Name = "lblSalaireNetResult"
        Me.lblSalaireNetResult.Size = New System.Drawing.Size(170, 17)
        Me.lblSalaireNetResult.TabIndex = 27
        Me.lblSalaireNetResult.Text = "YouShouldNotSeeThis"
        '
        'lblCNAResult
        '
        Me.lblCNAResult.AutoSize = True
        Me.lblCNAResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCNAResult.Location = New System.Drawing.Point(355, 308)
        Me.lblCNAResult.Name = "lblCNAResult"
        Me.lblCNAResult.Size = New System.Drawing.Size(151, 17)
        Me.lblCNAResult.TabIndex = 26
        Me.lblCNAResult.Text = "YouShouldNotSeeThis"
        '
        'lblCotisationChomageResult
        '
        Me.lblCotisationChomageResult.AutoSize = True
        Me.lblCotisationChomageResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCotisationChomageResult.Location = New System.Drawing.Point(355, 274)
        Me.lblCotisationChomageResult.Name = "lblCotisationChomageResult"
        Me.lblCotisationChomageResult.Size = New System.Drawing.Size(151, 17)
        Me.lblCotisationChomageResult.TabIndex = 25
        Me.lblCotisationChomageResult.Text = "YouShouldNotSeeThis"
        '
        'lblCaisseRetraiteResult
        '
        Me.lblCaisseRetraiteResult.AutoSize = True
        Me.lblCaisseRetraiteResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCaisseRetraiteResult.Location = New System.Drawing.Point(355, 236)
        Me.lblCaisseRetraiteResult.Name = "lblCaisseRetraiteResult"
        Me.lblCaisseRetraiteResult.Size = New System.Drawing.Size(151, 17)
        Me.lblCaisseRetraiteResult.TabIndex = 24
        Me.lblCaisseRetraiteResult.Text = "YouShouldNotSeeThis"
        '
        'lblCotisationAVSResult
        '
        Me.lblCotisationAVSResult.AutoSize = True
        Me.lblCotisationAVSResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCotisationAVSResult.Location = New System.Drawing.Point(355, 193)
        Me.lblCotisationAVSResult.Name = "lblCotisationAVSResult"
        Me.lblCotisationAVSResult.Size = New System.Drawing.Size(151, 17)
        Me.lblCotisationAVSResult.TabIndex = 23
        Me.lblCotisationAVSResult.Text = "YouShouldNotSeeThis"
        '
        'lblSalaireNet
        '
        Me.lblSalaireNet.AutoSize = True
        Me.lblSalaireNet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalaireNet.Location = New System.Drawing.Point(25, 383)
        Me.lblSalaireNet.Name = "lblSalaireNet"
        Me.lblSalaireNet.Size = New System.Drawing.Size(104, 17)
        Me.lblSalaireNet.TabIndex = 22
        Me.lblSalaireNet.Text = "Salaire Net : "
        '
        'lblCNA
        '
        Me.lblCNA.AutoSize = True
        Me.lblCNA.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCNA.Location = New System.Drawing.Point(25, 307)
        Me.lblCNA.Name = "lblCNA"
        Me.lblCNA.Size = New System.Drawing.Size(177, 17)
        Me.lblCNA.TabIndex = 21
        Me.lblCNA.Text = "CNA (0.4% du salaire brut)"
        '
        'lblCotisationChomage
        '
        Me.lblCotisationChomage.AutoSize = True
        Me.lblCotisationChomage.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCotisationChomage.Location = New System.Drawing.Point(25, 273)
        Me.lblCotisationChomage.Name = "lblCotisationChomage"
        Me.lblCotisationChomage.Size = New System.Drawing.Size(273, 17)
        Me.lblCotisationChomage.TabIndex = 20
        Me.lblCotisationChomage.Text = "Cotisation chomage (1.1% du salaire brut)"
        '
        'lblCaisseRetraite
        '
        Me.lblCaisseRetraite.AutoSize = True
        Me.lblCaisseRetraite.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCaisseRetraite.Location = New System.Drawing.Point(25, 235)
        Me.lblCaisseRetraite.Name = "lblCaisseRetraite"
        Me.lblCaisseRetraite.Size = New System.Drawing.Size(255, 17)
        Me.lblCaisseRetraite.TabIndex = 19
        Me.lblCaisseRetraite.Text = "Caisse de retaite (6.5% du salaire brut)"
        '
        'lblCotisationAVS
        '
        Me.lblCotisationAVS.AutoSize = True
        Me.lblCotisationAVS.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCotisationAVS.Location = New System.Drawing.Point(25, 192)
        Me.lblCotisationAVS.Name = "lblCotisationAVS"
        Me.lblCotisationAVS.Size = New System.Drawing.Size(254, 17)
        Me.lblCotisationAVS.TabIndex = 18
        Me.lblCotisationAVS.Text = "Cotisation AVS (5.3% du salaire brut) : "
        '
        'lblEntrezSalaire
        '
        Me.lblEntrezSalaire.AutoSize = True
        Me.lblEntrezSalaire.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEntrezSalaire.Location = New System.Drawing.Point(25, 105)
        Me.lblEntrezSalaire.Name = "lblEntrezSalaire"
        Me.lblEntrezSalaire.Size = New System.Drawing.Size(185, 20)
        Me.lblEntrezSalaire.TabIndex = 17
        Me.lblEntrezSalaire.Text = "Entrez votre salaire brut :"
        '
        'lblTitre
        '
        Me.lblTitre.AutoSize = True
        Me.lblTitre.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitre.Location = New System.Drawing.Point(25, 25)
        Me.lblTitre.Name = "lblTitre"
        Me.lblTitre.Size = New System.Drawing.Size(280, 31)
        Me.lblTitre.TabIndex = 16
        Me.lblTitre.Text = "Calcul du salaire net"
        '
        'mainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnCalculer)
        Me.Controls.Add(Me.btnEffacer)
        Me.Controls.Add(Me.btnQuitter)
        Me.Controls.Add(Me.txtSalaireInput)
        Me.Controls.Add(Me.lblSalaireNetResult)
        Me.Controls.Add(Me.lblCNAResult)
        Me.Controls.Add(Me.lblCotisationChomageResult)
        Me.Controls.Add(Me.lblCaisseRetraiteResult)
        Me.Controls.Add(Me.lblCotisationAVSResult)
        Me.Controls.Add(Me.lblSalaireNet)
        Me.Controls.Add(Me.lblCNA)
        Me.Controls.Add(Me.lblCotisationChomage)
        Me.Controls.Add(Me.lblCaisseRetraite)
        Me.Controls.Add(Me.lblCotisationAVS)
        Me.Controls.Add(Me.lblEntrezSalaire)
        Me.Controls.Add(Me.lblTitre)
        Me.Name = "mainForm"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Text = "Calcul du salaire net"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnCalculer As Button
    Friend WithEvents btnEffacer As Button
    Friend WithEvents btnQuitter As Button
    Friend WithEvents txtSalaireInput As TextBox
    Friend WithEvents lblSalaireNetResult As Label
    Friend WithEvents lblCNAResult As Label
    Friend WithEvents lblCotisationChomageResult As Label
    Friend WithEvents lblCaisseRetraiteResult As Label
    Friend WithEvents lblCotisationAVSResult As Label
    Friend WithEvents lblSalaireNet As Label
    Friend WithEvents lblCNA As Label
    Friend WithEvents lblCotisationChomage As Label
    Friend WithEvents lblCaisseRetraite As Label
    Friend WithEvents lblCotisationAVS As Label
    Friend WithEvents lblEntrezSalaire As Label
    Friend WithEvents lblTitre As Label
End Class
