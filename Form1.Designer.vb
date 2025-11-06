<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        grPlat = New GroupBox()
        rdPates = New RadioButton()
        rdBurger = New RadioButton()
        rdPizza = New RadioButton()
        grSupplement = New GroupBox()
        chkDessert = New CheckBox()
        chkFrites = New CheckBox()
        chkFromage = New CheckBox()
        lblBoisson = New Label()
        lstBoisson = New ListBox()
        lblAfficher = New Label()
        btnCommander = New Button()
        btnAnnuler = New Button()
        grPlat.SuspendLayout()
        grSupplement.SuspendLayout()
        SuspendLayout()
        ' 
        ' grPlat
        ' 
        grPlat.BackColor = Color.NavajoWhite
        grPlat.Controls.Add(rdPates)
        grPlat.Controls.Add(rdBurger)
        grPlat.Controls.Add(rdPizza)
        grPlat.Location = New Point(12, 12)
        grPlat.Name = "grPlat"
        grPlat.Size = New Size(162, 150)
        grPlat.TabIndex = 0
        grPlat.TabStop = False
        grPlat.Text = "choix du plat"
        ' 
        ' rdPates
        ' 
        rdPates.AutoSize = True
        rdPates.Location = New Point(6, 75)
        rdPates.Name = "rdPates"
        rdPates.Size = New Size(53, 19)
        rdPates.TabIndex = 3
        rdPates.TabStop = True
        rdPates.Text = "Pates"
        rdPates.UseVisualStyleBackColor = True
        ' 
        ' rdBurger
        ' 
        rdBurger.AutoSize = True
        rdBurger.Location = New Point(6, 47)
        rdBurger.Name = "rdBurger"
        rdBurger.Size = New Size(60, 19)
        rdBurger.TabIndex = 2
        rdBurger.TabStop = True
        rdBurger.Text = "Burger"
        rdBurger.UseVisualStyleBackColor = True
        ' 
        ' rdPizza
        ' 
        rdPizza.AutoSize = True
        rdPizza.Location = New Point(6, 22)
        rdPizza.Name = "rdPizza"
        rdPizza.Size = New Size(51, 19)
        rdPizza.TabIndex = 1
        rdPizza.TabStop = True
        rdPizza.Text = "Pizza"
        rdPizza.UseVisualStyleBackColor = True
        ' 
        ' grSupplement
        ' 
        grSupplement.BackColor = Color.NavajoWhite
        grSupplement.Controls.Add(chkDessert)
        grSupplement.Controls.Add(chkFrites)
        grSupplement.Controls.Add(chkFromage)
        grSupplement.Location = New Point(18, 193)
        grSupplement.Name = "grSupplement"
        grSupplement.Size = New Size(200, 100)
        grSupplement.TabIndex = 1
        grSupplement.TabStop = False
        grSupplement.Text = "Supplement"
        ' 
        ' chkDessert
        ' 
        chkDessert.AutoSize = True
        chkDessert.Location = New Point(6, 69)
        chkDessert.Name = "chkDessert"
        chkDessert.Size = New Size(63, 19)
        chkDessert.TabIndex = 2
        chkDessert.Text = "dessert"
        chkDessert.UseVisualStyleBackColor = True
        ' 
        ' chkFrites
        ' 
        chkFrites.AutoSize = True
        chkFrites.Location = New Point(6, 44)
        chkFrites.Name = "chkFrites"
        chkFrites.Size = New Size(52, 19)
        chkFrites.TabIndex = 1
        chkFrites.Text = "frites"
        chkFrites.UseVisualStyleBackColor = True
        ' 
        ' chkFromage
        ' 
        chkFromage.AutoSize = True
        chkFromage.Location = New Point(3, 19)
        chkFromage.Name = "chkFromage"
        chkFromage.Size = New Size(71, 19)
        chkFromage.TabIndex = 0
        chkFromage.Text = "fromage"
        chkFromage.UseVisualStyleBackColor = True
        ' 
        ' lblBoisson
        ' 
        lblBoisson.AutoSize = True
        lblBoisson.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        lblBoisson.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblBoisson.ForeColor = SystemColors.ActiveCaptionText
        lblBoisson.Location = New Point(346, 34)
        lblBoisson.Name = "lblBoisson"
        lblBoisson.Size = New Size(65, 20)
        lblBoisson.TabIndex = 2
        lblBoisson.Text = "Boisson"
        ' 
        ' lstBoisson
        ' 
        lstBoisson.ForeColor = Color.RosyBrown
        lstBoisson.FormattingEnabled = True
        lstBoisson.ItemHeight = 15
        lstBoisson.Location = New Point(429, 34)
        lstBoisson.Name = "lstBoisson"
        lstBoisson.Size = New Size(223, 34)
        lstBoisson.TabIndex = 3
        ' 
        ' lblAfficher
        ' 
        lblAfficher.AutoSize = True
        lblAfficher.BackColor = Color.FromArgb(CByte(255), CByte(224), CByte(192))
        lblAfficher.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblAfficher.Location = New Point(349, 99)
        lblAfficher.Name = "lblAfficher"
        lblAfficher.Size = New Size(62, 20)
        lblAfficher.TabIndex = 4
        lblAfficher.Text = "Facture"
        ' 
        ' btnCommander
        ' 
        btnCommander.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCommander.ForeColor = SystemColors.AppWorkspace
        btnCommander.Location = New Point(408, 195)
        btnCommander.Name = "btnCommander"
        btnCommander.Size = New Size(124, 61)
        btnCommander.TabIndex = 5
        btnCommander.Text = "Commander"
        btnCommander.UseVisualStyleBackColor = True
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAnnuler.ForeColor = SystemColors.AppWorkspace
        btnAnnuler.Location = New Point(566, 195)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(102, 36)
        btnAnnuler.TabIndex = 6
        btnAnnuler.Text = "Annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnAnnuler)
        Controls.Add(btnCommander)
        Controls.Add(lblAfficher)
        Controls.Add(lstBoisson)
        Controls.Add(lblBoisson)
        Controls.Add(grSupplement)
        Controls.Add(grPlat)
        Name = "Form1"
        Text = "Pizza"
        grPlat.ResumeLayout(False)
        grPlat.PerformLayout()
        grSupplement.ResumeLayout(False)
        grSupplement.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grPlat As GroupBox
    Friend WithEvents rdPizza As RadioButton
    Friend WithEvents rdPates As RadioButton
    Friend WithEvents rdBurger As RadioButton
    Friend WithEvents grSupplement As GroupBox
    Friend WithEvents chkDessert As CheckBox
    Friend WithEvents chkFrites As CheckBox
    Friend WithEvents chkFromage As CheckBox
    Friend WithEvents lblBoisson As Label
    Friend WithEvents lstBoisson As ListBox
    Friend WithEvents lblAfficher As Label
    Friend WithEvents btnCommander As Button
    Friend WithEvents btnAnnuler As Button

End Class
