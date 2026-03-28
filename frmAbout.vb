Public Class frmAbout
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents txtAboutFrm As System.Windows.Forms.TextBox
    Friend WithEvents btnCloseAbout As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmAbout))
        Me.txtAboutFrm = New System.Windows.Forms.TextBox
        Me.btnCloseAbout = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'txtAboutFrm
        '
        Me.txtAboutFrm.Location = New System.Drawing.Point(8, 8)
        Me.txtAboutFrm.Multiline = True
        Me.txtAboutFrm.Name = "txtAboutFrm"
        Me.txtAboutFrm.ReadOnly = True
        Me.txtAboutFrm.Size = New System.Drawing.Size(248, 80)
        Me.txtAboutFrm.TabIndex = 0
        Me.txtAboutFrm.Text = "ImgDat v1.0a"
        '
        'btnCloseAbout
        '
        Me.btnCloseAbout.Location = New System.Drawing.Point(96, 96)
        Me.btnCloseAbout.Name = "btnCloseAbout"
        Me.btnCloseAbout.TabIndex = 1
        Me.btnCloseAbout.Text = "Close"
        '
        'frmAbout
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(264, 125)
        Me.Controls.Add(Me.btnCloseAbout)
        Me.Controls.Add(Me.txtAboutFrm)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmAbout"
        Me.Text = "About ImgDat"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frmAbout_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        txtAboutFrm.Text = "ImgDat v1.0b" & vbNewLine & "© 2008-2009 Mike Glenn" & vbNewLine _
        & "Website: http://imgdat.com" & vbNewLine & "Email: mike@imgdat.com"
        'txtAboutFrm.
        btnCloseAbout.Select()
    End Sub

    Private Sub btnCloseAbout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseAbout.Click
        Me.Close()
    End Sub
End Class
