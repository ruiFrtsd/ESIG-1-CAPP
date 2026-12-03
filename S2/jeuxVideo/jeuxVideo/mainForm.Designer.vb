<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class mainForm
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvListeJeu = New System.Windows.Forms.DataGridView()
        Me.mnsPrincipal = New System.Windows.Forms.MenuStrip()
        Me.tmiFichier = New System.Windows.Forms.ToolStripMenuItem()
        Me.tmiQuitter = New System.Windows.Forms.ToolStripMenuItem()
        Me.tmiAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.dgvColNom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColAppartientA = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColConsole = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColPrix = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColMaxJoueur = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColCommentaire = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvListeJeu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.mnsPrincipal.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvListeJeu
        '
        Me.dgvListeJeu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvListeJeu.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvColNom, Me.dgvColAppartientA, Me.dgvColConsole, Me.dgvColPrix, Me.dgvColMaxJoueur, Me.dgvColCommentaire})
        Me.dgvListeJeu.Location = New System.Drawing.Point(13, 27)
        Me.dgvListeJeu.Name = "dgvListeJeu"
        Me.dgvListeJeu.Size = New System.Drawing.Size(775, 189)
        Me.dgvListeJeu.TabIndex = 0
        '
        'mnsPrincipal
        '
        Me.mnsPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tmiFichier, Me.tmiAbout})
        Me.mnsPrincipal.Location = New System.Drawing.Point(0, 0)
        Me.mnsPrincipal.Name = "mnsPrincipal"
        Me.mnsPrincipal.Size = New System.Drawing.Size(800, 24)
        Me.mnsPrincipal.TabIndex = 1
        Me.mnsPrincipal.Text = "MenuStrip1"
        '
        'tmiFichier
        '
        Me.tmiFichier.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tmiQuitter})
        Me.tmiFichier.Name = "tmiFichier"
        Me.tmiFichier.Size = New System.Drawing.Size(54, 20)
        Me.tmiFichier.Text = "Fichier"
        '
        'tmiQuitter
        '
        Me.tmiQuitter.Name = "tmiQuitter"
        Me.tmiQuitter.Size = New System.Drawing.Size(180, 22)
        Me.tmiQuitter.Text = "Quitter"
        '
        'tmiAbout
        '
        Me.tmiAbout.Name = "tmiAbout"
        Me.tmiAbout.Size = New System.Drawing.Size(67, 20)
        Me.tmiAbout.Text = "À propos"
        '
        'dgvColNom
        '
        Me.dgvColNom.HeaderText = "Nom"
        Me.dgvColNom.Name = "dgvColNom"
        '
        'dgvColAppartientA
        '
        Me.dgvColAppartientA.HeaderText = "Appartient A"
        Me.dgvColAppartientA.Name = "dgvColAppartientA"
        '
        'dgvColConsole
        '
        Me.dgvColConsole.HeaderText = "Console"
        Me.dgvColConsole.Name = "dgvColConsole"
        '
        'dgvColPrix
        '
        Me.dgvColPrix.HeaderText = "Prix (En CHF)"
        Me.dgvColPrix.Name = "dgvColPrix"
        '
        'dgvColMaxJoueur
        '
        Me.dgvColMaxJoueur.HeaderText = "Maximum de joueurs"
        Me.dgvColMaxJoueur.Name = "dgvColMaxJoueur"
        '
        'dgvColCommentaire
        '
        Me.dgvColCommentaire.HeaderText = "Commentaires"
        Me.dgvColCommentaire.Name = "dgvColCommentaire"
        '
        'mainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.dgvListeJeu)
        Me.Controls.Add(Me.mnsPrincipal)
        Me.MainMenuStrip = Me.mnsPrincipal
        Me.Name = "mainForm"
        Me.Text = "Form1"
        CType(Me.dgvListeJeu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.mnsPrincipal.ResumeLayout(False)
        Me.mnsPrincipal.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvListeJeu As DataGridView
    Friend WithEvents mnsPrincipal As MenuStrip
    Friend WithEvents tmiFichier As ToolStripMenuItem
    Friend WithEvents tmiQuitter As ToolStripMenuItem
    Friend WithEvents tmiAbout As ToolStripMenuItem
    Friend WithEvents dgvColNom As DataGridViewTextBoxColumn
    Friend WithEvents dgvColAppartientA As DataGridViewTextBoxColumn
    Friend WithEvents dgvColConsole As DataGridViewTextBoxColumn
    Friend WithEvents dgvColPrix As DataGridViewTextBoxColumn
    Friend WithEvents dgvColMaxJoueur As DataGridViewTextBoxColumn
    Friend WithEvents dgvColCommentaire As DataGridViewTextBoxColumn
End Class
