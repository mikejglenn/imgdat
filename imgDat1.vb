Imports System
Imports System.IO
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Drawing.Imaging
Imports System.Drawing

Public Class imgDat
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnEncOpen As System.Windows.Forms.Button
    Friend WithEvents btnEncSave As System.Windows.Forms.Button
    Friend WithEvents btnEncode As System.Windows.Forms.Button
    Friend WithEvents btnDecOpen As System.Windows.Forms.Button
    Friend WithEvents btnDecFolder As System.Windows.Forms.Button
    Friend WithEvents btnDecode As System.Windows.Forms.Button
    Friend WithEvents OFDlgEnc As System.Windows.Forms.OpenFileDialog
    Friend WithEvents txtEncOF As System.Windows.Forms.TextBox
    Friend WithEvents txtEncSA As System.Windows.Forms.TextBox
    Friend WithEvents txtDecOI As System.Windows.Forms.TextBox
    Friend WithEvents txtDecSF As System.Windows.Forms.TextBox
    Friend WithEvents ProgressBarEnc As System.Windows.Forms.ProgressBar
    Friend WithEvents ProgressBarDec As System.Windows.Forms.ProgressBar
    Friend WithEvents SFDlgEnc As System.Windows.Forms.SaveFileDialog
    Friend WithEvents OFDlgDec As System.Windows.Forms.OpenFileDialog
    Friend WithEvents FBDlgDec As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem3 As System.Windows.Forms.MenuItem
    Friend WithEvents menExit As System.Windows.Forms.MenuItem
    Friend WithEvents menAbout As System.Windows.Forms.MenuItem
    Friend WithEvents Label3 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(imgDat))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnEncOpen = New System.Windows.Forms.Button
        Me.btnEncSave = New System.Windows.Forms.Button
        Me.btnEncode = New System.Windows.Forms.Button
        Me.btnDecOpen = New System.Windows.Forms.Button
        Me.btnDecFolder = New System.Windows.Forms.Button
        Me.btnDecode = New System.Windows.Forms.Button
        Me.txtEncOF = New System.Windows.Forms.TextBox
        Me.txtEncSA = New System.Windows.Forms.TextBox
        Me.txtDecOI = New System.Windows.Forms.TextBox
        Me.txtDecSF = New System.Windows.Forms.TextBox
        Me.ProgressBarEnc = New System.Windows.Forms.ProgressBar
        Me.ProgressBarDec = New System.Windows.Forms.ProgressBar
        Me.OFDlgEnc = New System.Windows.Forms.OpenFileDialog
        Me.SFDlgEnc = New System.Windows.Forms.SaveFileDialog
        Me.OFDlgDec = New System.Windows.Forms.OpenFileDialog
        Me.FBDlgDec = New System.Windows.Forms.FolderBrowserDialog
        Me.MainMenu1 = New System.Windows.Forms.MainMenu
        Me.MenuItem1 = New System.Windows.Forms.MenuItem
        Me.menExit = New System.Windows.Forms.MenuItem
        Me.MenuItem3 = New System.Windows.Forms.MenuItem
        Me.menAbout = New System.Windows.Forms.MenuItem
        Me.Label3 = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "File->Image"
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 192)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 32)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Image->File"
        '
        'btnEncOpen
        '
        Me.btnEncOpen.Location = New System.Drawing.Point(16, 64)
        Me.btnEncOpen.Name = "btnEncOpen"
        Me.btnEncOpen.TabIndex = 1
        Me.btnEncOpen.Text = "Open File"
        '
        'btnEncSave
        '
        Me.btnEncSave.Location = New System.Drawing.Point(16, 104)
        Me.btnEncSave.Name = "btnEncSave"
        Me.btnEncSave.TabIndex = 2
        Me.btnEncSave.Text = "Save As"
        '
        'btnEncode
        '
        Me.btnEncode.Location = New System.Drawing.Point(16, 144)
        Me.btnEncode.Name = "btnEncode"
        Me.btnEncode.TabIndex = 3
        Me.btnEncode.Text = "Encode"
        '
        'btnDecOpen
        '
        Me.btnDecOpen.Location = New System.Drawing.Point(16, 232)
        Me.btnDecOpen.Name = "btnDecOpen"
        Me.btnDecOpen.TabIndex = 4
        Me.btnDecOpen.Text = "Open Image"
        '
        'btnDecFolder
        '
        Me.btnDecFolder.Location = New System.Drawing.Point(16, 272)
        Me.btnDecFolder.Name = "btnDecFolder"
        Me.btnDecFolder.TabIndex = 5
        Me.btnDecFolder.Text = "Save Folder"
        '
        'btnDecode
        '
        Me.btnDecode.Location = New System.Drawing.Point(16, 312)
        Me.btnDecode.Name = "btnDecode"
        Me.btnDecode.TabIndex = 6
        Me.btnDecode.Text = "Decode"
        '
        'txtEncOF
        '
        Me.txtEncOF.Location = New System.Drawing.Point(104, 64)
        Me.txtEncOF.Name = "txtEncOF"
        Me.txtEncOF.Size = New System.Drawing.Size(376, 20)
        Me.txtEncOF.TabIndex = 7
        Me.txtEncOF.Text = ""
        '
        'txtEncSA
        '
        Me.txtEncSA.Location = New System.Drawing.Point(104, 104)
        Me.txtEncSA.Name = "txtEncSA"
        Me.txtEncSA.Size = New System.Drawing.Size(376, 20)
        Me.txtEncSA.TabIndex = 7
        Me.txtEncSA.Text = ""
        '
        'txtDecOI
        '
        Me.txtDecOI.Location = New System.Drawing.Point(104, 232)
        Me.txtDecOI.Name = "txtDecOI"
        Me.txtDecOI.Size = New System.Drawing.Size(376, 20)
        Me.txtDecOI.TabIndex = 7
        Me.txtDecOI.Text = ""
        '
        'txtDecSF
        '
        Me.txtDecSF.Location = New System.Drawing.Point(104, 272)
        Me.txtDecSF.Name = "txtDecSF"
        Me.txtDecSF.Size = New System.Drawing.Size(376, 20)
        Me.txtDecSF.TabIndex = 7
        Me.txtDecSF.Text = ""
        '
        'ProgressBarEnc
        '
        Me.ProgressBarEnc.Location = New System.Drawing.Point(104, 144)
        Me.ProgressBarEnc.Name = "ProgressBarEnc"
        Me.ProgressBarEnc.Size = New System.Drawing.Size(376, 23)
        Me.ProgressBarEnc.TabIndex = 8
        '
        'ProgressBarDec
        '
        Me.ProgressBarDec.Location = New System.Drawing.Point(104, 312)
        Me.ProgressBarDec.Name = "ProgressBarDec"
        Me.ProgressBarDec.Size = New System.Drawing.Size(376, 23)
        Me.ProgressBarDec.TabIndex = 8
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1, Me.MenuItem3})
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 0
        Me.MenuItem1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.menExit})
        Me.MenuItem1.Text = "File"
        '
        'menExit
        '
        Me.menExit.Index = 0
        Me.menExit.Text = "Exit"
        '
        'MenuItem3
        '
        Me.MenuItem3.Index = 1
        Me.MenuItem3.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.menAbout})
        Me.MenuItem3.Text = "Help"
        '
        'menAbout
        '
        Me.menAbout.Index = 0
        Me.menAbout.Text = "About..."
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(392, 8)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 32)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "imgdat.com"
        '
        'imgDat
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(504, 349)
        Me.Controls.Add(Me.ProgressBarEnc)
        Me.Controls.Add(Me.txtEncOF)
        Me.Controls.Add(Me.btnDecode)
        Me.Controls.Add(Me.btnDecFolder)
        Me.Controls.Add(Me.btnDecOpen)
        Me.Controls.Add(Me.btnEncode)
        Me.Controls.Add(Me.btnEncSave)
        Me.Controls.Add(Me.btnEncOpen)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtEncSA)
        Me.Controls.Add(Me.txtDecOI)
        Me.Controls.Add(Me.txtDecSF)
        Me.Controls.Add(Me.ProgressBarDec)
        Me.Controls.Add(Me.Label3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Menu = Me.MainMenu1
        Me.Name = "imgDat"
        Me.Text = "ImgDat"
        Me.ResumeLayout(False)

    End Sub

#End Region

    'global variables
    '---------------------------------------------------------
    'global variables for encode
    Dim strFileNameEnc As String 'file to encode
    Dim strImgNameEnc As String 'name of img that will be encoded

    Dim SGFileStreamEnc As FileStream 'filestream for file to be encoded
    Dim byteArrayEnc(1) As Byte 'array of bytes of file

    Dim fileNameEnc As String 'file name enc no path
    Dim fileNameLenEnc As Integer 'length of file name enc
    Dim fileSizeEnc As Integer 'size of file to be encoded
    Dim arraySizeEnc As Integer 'size of array to be encoded

    Dim bmpDimenEnc As Integer 'dimension of bitmap - same for height and width

    Dim bitmapEnc As Bitmap 'bitmap for encoding
    '----------------------------------------------------------

    'global variables for decode
    Dim strImgNameDec As String 'image to decode
    Dim strFolderName As String 'output folder for decoded file

    Dim bitmapDec As Bitmap 'bitmap from png to be decoded
    Dim pngVerified As Boolean = False

    Dim byteArrayDec(1) As Byte 'array of bytes of file
    Dim arraySizeDec As Integer 'size of array to be encoded

    Dim fileNameDec As String 'file name decoded no path
    Dim fileNameLenDec As Integer 'length of file name decoded
    Dim fileSizeDec As Integer 'size of file to be decoded

    Dim decSuccess As Boolean = False

    '----------------------------------------------------------

    Private Sub btnEncOpen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEncOpen.Click
        'Dim strFileName As String
        'now global

        OFDlgEnc.Filter = "All files |*.*"
        OFDlgEnc.ShowDialog()
        strFileNameEnc = OFDlgEnc.FileName
        txtEncOF.Text = strFileNameEnc
        OFDlgEnc.Reset()
        'PictureBox1.Image = ImageIn
    End Sub

    Private Sub btnEncSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEncSave.Click
        'SFDlgEnc.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp| All files |*.*" 'png/bmp filter
        SFDlgEnc.Filter = "PNG (*.png)|*.png|All files |*.*" 'png filter
        SFDlgEnc.ShowDialog()
        strImgNameEnc = SFDlgEnc.FileName
        txtEncSA.Text = strImgNameEnc
        SFDlgEnc.Reset()

    End Sub

    Private Sub btnEncode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEncode.Click

        'get basic parameters
        'getDimen()
        getFileImgNames() 'gets file/img names
        createFileStream()

        'fill array
        sizebyteArrayEnc()
        fillbyteArrayEnc()

        'calculate dimens
        calcDimens()

        'fill bitmap
        fillBitmapEnc()

        'save png
        savePng()

        'clear and reset
        clearAndReset()

        MessageBox.Show("Encoding complete.")
        ProgressBarEnc.Value = 0

    End Sub

    Sub getFileImgNames()
        strFileNameEnc = txtEncOF.Text 'get filename in txtbox
        strImgNameEnc = txtEncSA.Text  'get imgname in txtbox
    End Sub

    Sub createFileStream()

        'Dim SGFileStream As FileStream
        'now global
        Try
            SGFileStreamEnc = New FileStream(strFileNameEnc, FileMode.Open, FileAccess.Read)
            'Dim testByte As Byte
            'testByte = SGFileStream.ReadByte
        Catch ex As ArgumentException
        End Try

    End Sub

    Sub sizebyteArrayEnc()

        Array.Clear(byteArrayEnc, 0, byteArrayEnc.Length) 'clear array

        fileNameEnc = System.IO.Path.GetFileName(strFileNameEnc) 'just get file name no path
        'MessageBox.Show(fileNameEnc)
        fileNameLenEnc = fileNameEnc.Length 'length of file name
        'MessageBox.Show(fileNameLenEnc)

        Try
            fileSizeEnc = SGFileStreamEnc.Length 'size of file
            'MessageBox.Show(fileSizeEnc)
        Catch ex As ArgumentException
        End Try

        arraySizeEnc = 4 + 1 + fileNameLenEnc + 4 + fileSizeEnc
        'ID1a (4) + file name length (1) + file name + file size (4) + file data 

        'MessageBox.Show(arraySize)
        ReDim byteArrayEnc(arraySizeEnc)

    End Sub

    Sub fillbyteArrayEnc()

        Dim i As Integer
        Dim intByteArray(4) As Byte
        'Dim tempInt As Integer
        Dim tempByte As Byte

        'fill ID1a
        byteArrayEnc(0) = Asc("I")
        byteArrayEnc(1) = Asc("D")
        byteArrayEnc(2) = Asc("1")
        byteArrayEnc(3) = Asc("a")

        'fill file name length
        byteArrayEnc(4) = fileNameLenEnc

        'fill file name chars
        For i = 5 To fileNameLenEnc + 4 'adjusted to add 4 to the index - from previous filled elements
            byteArrayEnc(i) = Asc(fileNameEnc.Chars(i - 5))
        Next

        'convert int32 fileSizeEnc to array of 4 bytes
        intByteArray = BitConverter.GetBytes(fileSizeEnc)

        'fill 4 bytes of int32 array
        For j As Integer = 0 To 3
            byteArrayEnc(i) = intByteArray(j)
            i += 1
        Next

        'fill file data from stream
        For i = i To arraySizeEnc - 1
            tempByte = SGFileStreamEnc.ReadByte 'tempbyte necessary?
            byteArrayEnc(i) = tempByte
        Next

        SGFileStreamEnc.Close()

        'fill file data from stream using filestream.read into byteArrayEnc - dont work - fix?
        'SGFileStreamEnc.Read(byteArrayEnc, i, arraySizeEnc)

        'MessageBox.Show(arraySizeEnc)

    End Sub

    Sub calcDimens()
        'global vars
        'Dim bmpDimenEnc As Integer
        'Dim arraySizeEnc As Integer

        bmpDimenEnc = arraySizeEnc / 3 'divide by 3 because 3 components per pixel (24bppRgb)
        bmpDimenEnc = Math.Sqrt(bmpDimenEnc) 'sqrt to find length and width
        'MessageBox.Show(bmpDimenEnc)
        bmpDimenEnc = bmpDimenEnc + 1 'add 1 to round up and include enough space - change?
        'MessageBox.Show(bmpDimenEnc)

    End Sub

    Sub fillBitmapEnc()

        ProgressBarEnc.Maximum = bmpDimenEnc

        'globes
        'Dim arraySizeEnc As Integer
        'Dim bitmapEnc As Bitmap 'bitmap for encoding
        'square bitmap, 3 component RGB
        bitmapEnc = New Bitmap(bmpDimenEnc, bmpDimenEnc, PixelFormat.Format24bppRgb)

        'index for byte array
        Dim i As Integer = 0

        For y As Integer = 0 To bmpDimenEnc - 1
            For x As Integer = 0 To bmpDimenEnc - 1
                Select Case i
                    Case Is >= arraySizeEnc 'index out of array
                        bitmapEnc.SetPixel(x, y, Color.FromArgb(0, 0, 0))
                    Case Is = arraySizeEnc - 1 'last index in array
                        bitmapEnc.SetPixel(x, y, Color.FromArgb(byteArrayEnc(i), 0, 0))
                        i += 3
                    Case Is = arraySizeEnc - 2 '2nd last index in array
                        bitmapEnc.SetPixel(x, y, Color.FromArgb(byteArrayEnc(i), byteArrayEnc(i + 1), 0))
                        i += 3
                        'case not needed     'Case Is = arraySizeEnc - 3 '3rd last index in array
                        '    bitmapEnc.SetPixel(x, y, Color.FromArgb(byteArrayEnc(i), byteArrayEnc(i + 1), byteArrayEnc(i + 2)))
                        '    i += 3
                        'FIXED bug - was doing subtracting - needed to add
                    Case Else 'any other index
                        bitmapEnc.SetPixel(x, y, Color.FromArgb(byteArrayEnc(i), byteArrayEnc(i + 1), byteArrayEnc(i + 2)))
                        i += 3
                End Select
            Next
            ProgressBarEnc.Value = y
        Next

    End Sub

    Sub savePng()
        'http://www.java2s.com/Code/VB/2D/SaveanImagetoPNGFile.htm

        'Dim bmpSaveName As String = "1.png"
        Dim savePlace As String
        savePlace = strImgNameEnc
        bitmapEnc.Save(savePlace, ImageFormat.Png)

    End Sub

    Sub clearAndReset()
        'Dim SGFileStreamEnc As FileStream 'filestream for file to be encoded
        'Dim byteArrayEnc(1) As Byte 'array of bytes of file
        'Dim bitmapEnc As Bitmap

        ReDim byteArrayEnc(1)
        bitmapEnc.Dispose()

    End Sub

    Private Sub btnDecOpen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDecOpen.Click
        'select image to decode

        'Dim strFileName As String
        'now global

        OFDlgDec.Filter = "PNG (*.png)|*.png|All files |*.*" 'png filter
        OFDlgDec.ShowDialog()
        strImgNameDec = OFDlgDec.FileName
        txtDecOI.Text = strImgNameDec
        OFDlgDec.Reset()
        'PictureBox1.Image = ImageIn
    End Sub

    Private Sub btnDecFolder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDecFolder.Click
        'select destination folder for decoded file

        FBDlgDec.ShowDialog()
        strFolderName = FBDlgDec.SelectedPath
        txtDecSF.Text = strFolderName
        FBDlgDec.Reset()
    End Sub

    Private Sub btnDecode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDecode.Click
        'get basic parameters
        'getDimen()
        getFileFolderNames() 'gets file/img names
        createBitmapDec()

        'verify png by checking 1st pixel
        verifyPng()

        If pngVerified Then
            'fill array and set variables
            fillArrayDec()

            'write file
            writeFileDec()

            'clear and reset
            clearAndResetDec()
            If decSuccess Then
                MessageBox.Show("Decoding complete.")
                decSuccess = False
            End If
            ProgressBarDec.Value = 0
        Else
            MessageBox.Show("Not an ImgDat image")
        End If



    End Sub

    Sub getFileFolderNames()
        strImgNameDec = txtDecOI.Text 'get filename in txtbox
        strFolderName = txtDecSF.Text  'get imgname in txtbox
    End Sub

    Sub createBitmapDec()
        'Dim bitmapDec As Bitmap 'bitmap from png to be decoded
        Try
            bitmapDec = New Bitmap(strImgNameDec)
        Catch ex As ArgumentException
        End Try

    End Sub

    Sub verifyPng()
        'check ID1

        'byteArrayEnc(0) = Asc("I")
        'byteArrayEnc(1) = Asc("D")
        'byteArrayEnc(2) = Asc("1")

        Dim tempVerifyColor As Color
        Dim tempByteI As Byte
        Dim tempByteD As Byte
        Dim tempByte1 As Byte

        tempVerifyColor = bitmapDec.GetPixel(0, 0) '1st pixel

        tempByteI = tempVerifyColor.R '1st pixel red comp
        tempByteD = tempVerifyColor.G '1st pixel green comp
        tempByte1 = tempVerifyColor.B '1st pixel blue comp

        If tempByteI = Asc("I") And tempByteD = Asc("D") And tempByte1 = Asc("1") Then
            pngVerified = True
        End If

        'MessageBox.Show("Verified = " & pngVerified)

    End Sub

    Sub fillArrayDec()
        Dim i As Integer = 0 'array index
        Dim tempColor As Color

        Dim yMax As Integer 'bitmap max height
        Dim xMax As Integer 'bitmap max width

        yMax = bitmapDec.Height 'get height
        xMax = bitmapDec.Width  'get width

        arraySizeDec = yMax * xMax * 3 'total array size is pixels * 3

        ReDim byteArrayDec(arraySizeDec)

        ProgressBarDec.Maximum = yMax

        'fill array with RGB components of pixels
        For y As Integer = 0 To yMax - 1
            For x As Integer = 0 To xMax - 1
                byteArrayDec(i) = bitmapDec.GetPixel(x, y).R
                byteArrayDec(i + 1) = bitmapDec.GetPixel(x, y).G
                byteArrayDec(i + 2) = bitmapDec.GetPixel(x, y).B
                i += 3
            Next
            ProgressBarDec.Value = y
        Next

    End Sub

    Sub writeFileDec()
        Dim i As Integer = 0 'array index
        Dim intByteArray(4) As Byte

        Dim SGFileStreamDec As FileStream 'output stream
        Dim outputName As String 'will be path plus file name

        fileNameLenDec = byteArrayDec(4)
        fileNameDec = "" 'initialize fileNameDec necessary?

        For i = 5 To fileNameLenDec + 4 'adjusted to add 4 to the index - from previous filled elements
            fileNameDec = fileNameDec & Chr(byteArrayDec(i))
        Next
        'MessageBox.Show(fileNameDec)
        outputName = strFolderName & "\" & fileNameDec 'full path file name
        'MessageBox.Show(outputName)

        If File.Exists(outputName) Then

            ' Initializes variables to pass to the MessageBox.Show method.
            Dim mbMessage As String = outputName & " already exists." & ControlChars.CrLf & "Do you want to replace it?"
            Dim mbCaption As String = "Save As"
            Dim mbButtons As MessageBoxButtons = MessageBoxButtons.YesNo
            Dim mbIcon As MessageBoxIcon = MessageBoxIcon.Exclamation

            Dim mbResult As DialogResult
            'Displays the MessageBox
            mbResult = MessageBox.Show(mbMessage, mbCaption, mbButtons, mbIcon)

            ' Gets the result of the MessageBox display.
            If mbResult = System.Windows.Forms.DialogResult.Yes Then
                writeFileDec2(i, intByteArray, SGFileStreamDec, outputName)
            End If

        Else
            writeFileDec2(i, intByteArray, SGFileStreamDec, outputName)
        End If

    End Sub

    Sub writeFileDec2(ByRef i As Integer, ByRef intByteArray() As Byte, ByRef SGFileStreamDec As FileStream, ByRef outputName As String)
        'fill 4 bytes of int32 array
        For j As Integer = 0 To 3
            intByteArray(j) = byteArrayDec(i)
            i += 1
        Next

        'convert 4 byte array to int32
        fileSizeDec = BitConverter.ToInt32(intByteArray, 0)

        'MessageBox.Show("fileSizeDec = " & fileSizeDec)

        Try
            SGFileStreamDec = New FileStream(outputName, FileMode.Create, FileAccess.Write)
            '    'Dim SGStreamWriter As New StreamWriter(SGFileStreamDec)
            '    'SGStreamWriter.WriteLine()
            '    'SGStreamWriter.Close()

            'For i = i To fileSizeDec 'not minus 1?
            '     SGFileStreamDec.WriteByte(byteArrayDec(i))
            'Next

            SGFileStreamDec.Write(byteArrayDec, i, fileSizeDec)

            SGFileStreamDec.Close()

            decSuccess = True
        Catch ex As ArgumentException
        End Try
    End Sub

    Sub clearAndResetDec()

        pngVerified = False
        ReDim byteArrayDec(1)
        bitmapDec.Dispose()

    End Sub

    Private Sub menExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles menExit.Click
        Me.Close()
    End Sub

    Private Sub menAbout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles menAbout.Click
        Dim oForm As frmAbout
        oForm = New frmAbout
        oForm.Show()
        oForm = Nothing
    End Sub

End Class