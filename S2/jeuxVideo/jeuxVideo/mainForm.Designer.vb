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
        Me.dgvColNom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColAppartientA = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColConsole = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColPrix = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColMaxJoueur = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvColCommentaire = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.mnsPrincipal = New System.Windows.Forms.MenuStrip()
        Me.tmiFichier = New System.Windows.Forms.ToolStripMenuItem()
        Me.tmiQuitter = New System.Windows.Forms.ToolStripMenuItem()
        Me.tmiAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblPrixTotal = New System.Windows.Forms.Label()
        Me.dgvJeuAQui = New System.Windows.Forms.DataGridView()
        Me.dgvColJeuAQui = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnQuit = New System.Windows.Forms.Button()
        Me.lblJeuAQui = New System.Windows.Forms.Label()
        CType(Me.dgvListeJeu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.mnsPrincipal.SuspendLayout()
        CType(Me.dgvJeuAQui, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvListeJeu
        '
        Me.dgvListeJeu.AllowUserToAddRows = False
        Me.dgvListeJeu.AllowUserToDeleteRows = False
        Me.dgvListeJeu.AllowUserToOrderColumns = True
        Me.dgvListeJeu.AllowUserToResizeColumns = False
        Me.dgvListeJeu.AllowUserToResizeRows = False
        Me.dgvListeJeu.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvListeJeu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvListeJeu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvListeJeu.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvColNom, Me.dgvColAppartientA, Me.dgvColConsole, Me.dgvColPrix, Me.dgvColMaxJoueur, Me.dgvColCommentaire})
        Me.dgvListeJeu.Location = New System.Drawing.Point(13, 27)
        Me.dgvListeJeu.MultiSelect = False
        Me.dgvListeJeu.Name = "dgvListeJeu"
        Me.dgvListeJeu.RowHeadersVisible = False
        Me.dgvListeJeu.Size = New System.Drawing.Size(775, 189)
        Me.dgvListeJeu.TabIndex = 0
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
        Me.tmiQuitter.Size = New System.Drawing.Size(111, 22)
        Me.tmiQuitter.Text = "Quitter"
        '
        'tmiAbout
        '
        Me.tmiAbout.Name = "tmiAbout"
        Me.tmiAbout.Size = New System.Drawing.Size(67, 20)
        Me.tmiAbout.Text = "À propos"
        '
        'lblPrixTotal
        '
        Me.lblPrixTotal.AutoSize = True
        Me.lblPrixTotal.Location = New System.Drawing.Point(13, 233)
        Me.lblPrixTotal.Name = "lblPrixTotal"
        Me.lblPrixTotal.Size = New System.Drawing.Size(118, 13)
        Me.lblPrixTotal.TabIndex = 2
        Me.lblPrixTotal.Text = "Prix total : XXX.XX CHF"
        '
        'dgvJeuAQui
        '
        Me.dgvJeuAQui.AllowUserToAddRows = False
        Me.dgvJeuAQui.AllowUserToDeleteRows = False
        Me.dgvJeuAQui.AllowUserToOrderColumns = True
        Me.dgvJeuAQui.AllowUserToResizeColumns = False
        Me.dgvJeuAQui.AllowUserToResizeRows = False
        Me.dgvJeuAQui.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvJeuAQui.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvJeuAQui.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvJeuAQui.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvColJeuAQui})
        Me.dgvJeuAQui.Location = New System.Drawing.Point(246, 282)
        Me.dgvJeuAQui.MultiSelect = False
        Me.dgvJeuAQui.Name = "dgvJeuAQui"
        Me.dgvJeuAQui.RowHeadersVisible = False
        Me.dgvJeuAQui.Size = New System.Drawing.Size(324, 156)
        Me.dgvJeuAQui.TabIndex = 3
        '
        'dgvColJeuAQui
        '
        Me.dgvColJeuAQui.HeaderText = "Nom"
        Me.dgvColJeuAQui.Name = "dgvColJeuAQui"
        '
        'btnReset
        '
        Me.btnReset.Location = New System.Drawing.Point(576, 415)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(95, 23)
        Me.btnReset.TabIndex = 4
        Me.btnReset.Text = "Remettre à Zero"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'btnQuit
        '
        Me.btnQuit.Location = New System.Drawing.Point(713, 415)
        Me.btnQuit.Name = "btnQuit"
        Me.btnQuit.Size = New System.Drawing.Size(75, 23)
        Me.btnQuit.TabIndex = 5
        Me.btnQuit.Text = "Quitter"
        Me.btnQuit.UseVisualStyleBackColor = True
        '
        'lblJeuAQui
        '
        Me.lblJeuAQui.AutoSize = True
        Me.lblJeuAQui.Location = New System.Drawing.Point(246, 263)
        Me.lblJeuAQui.Name = "lblJeuAQui"
        Me.lblJeuAQui.Size = New System.Drawing.Size(86, 13)
        Me.lblJeuAQui.TabIndex = 6
        Me.lblJeuAQui.Text = "Liste des jeux de"
        '
        'mainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblJeuAQui)
        Me.Controls.Add(Me.btnQuit)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.dgvJeuAQui)
        Me.Controls.Add(Me.lblPrixTotal)
        Me.Controls.Add(Me.dgvListeJeu)
        Me.Controls.Add(Me.mnsPrincipal)
        Me.MainMenuStrip = Me.mnsPrincipal
        Me.Name = "mainForm"
        Me.Text = "Form1"
        CType(Me.dgvListeJeu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.mnsPrincipal.ResumeLayout(False)
        Me.mnsPrincipal.PerformLayout()
        CType(Me.dgvJeuAQui, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents lblPrixTotal As Label
    Friend WithEvents dgvJeuAQui As DataGridView
    Friend WithEvents dgvColJeuAQui As DataGridViewTextBoxColumn
    Friend WithEvents btnReset As Button
    Friend WithEvents btnQuit As Button
    Friend WithEvents lblJeuAQui As Label
End Class
