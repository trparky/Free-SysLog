Public NotInheritable Class ManagedMessageBox
    Inherits Form

    Private ReadOnly MessageText As String
    Private ReadOnly ResultButtons As New List(Of Button)
    Private ReadOnly MessageIcon As Bitmap

    Private Sub New(message As String,
                    style As MsgBoxStyle,
                    title As String)

        MessageText = If(message, String.Empty)

        Text = title
        Font = SystemFonts.MessageBoxFont
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        MinimizeBox = False
        MaximizeBox = False
        ShowInTaskbar = False
        ShowIcon = False
        AutoScaleMode = AutoScaleMode.Dpi

        BackColor = SystemColors.Window
        ForeColor = SystemColors.WindowText

        ' Determine which icon to display.
        Dim selectedIcon As Icon = Nothing

        Select Case CInt(style) And &HF0
            Case CInt(MsgBoxStyle.Critical)
                selectedIcon = SystemIcons.Error

            Case CInt(MsgBoxStyle.Exclamation)
                selectedIcon = SystemIcons.Warning

            Case CInt(MsgBoxStyle.Information)
                selectedIcon = SystemIcons.Information

            Case CInt(MsgBoxStyle.Question)
                selectedIcon = SystemIcons.Question
        End Select

        ' Create the appropriate buttons.
        Select Case CInt(style) And &HF
            Case CInt(MsgBoxStyle.OkCancel)
                AddButton("OK", DialogResult.OK)
                AddButton("Cancel", DialogResult.Cancel)

            Case CInt(MsgBoxStyle.AbortRetryIgnore)
                AddButton("&Abort", DialogResult.Abort)
                AddButton("&Retry", DialogResult.Retry)
                AddButton("&Ignore", DialogResult.Ignore)

            Case CInt(MsgBoxStyle.YesNoCancel)
                AddButton("&Yes", DialogResult.Yes)
                AddButton("&No", DialogResult.No)
                AddButton("Cancel", DialogResult.Cancel)

            Case CInt(MsgBoxStyle.YesNo)
                AddButton("&Yes", DialogResult.Yes)
                AddButton("&No", DialogResult.No)

            Case CInt(MsgBoxStyle.RetryCancel)
                AddButton("&Retry", DialogResult.Retry)
                AddButton("Cancel", DialogResult.Cancel)

            Case Else
                AddButton("OK", DialogResult.OK)
        End Select

        ' Determine the default button.
        Dim defaultIndex As Integer =
            (CInt(style) And &HF00) >> 8

        If defaultIndex >= ResultButtons.Count Then
            defaultIndex = 0
        End If

        AcceptButton = ResultButtons(defaultIndex)

        ' Determine whether cancellation is permitted.
        For Each btn As Button In ResultButtons
            If btn.DialogResult = DialogResult.Cancel Then
                CancelButton = btn
                Exit For
            End If
        Next

        If ResultButtons.Count = 1 Then
            CancelButton = ResultButtons(0)
        End If

        ControlBox = CancelButton IsNot Nothing

        ' Calculate the required message dimensions.
        Dim iconSpace As Integer =
            If(selectedIcon Is Nothing, 0, 48)

        Dim maxTextWidth As Integer = 500

        Dim measureFlags As TextFormatFlags =
            TextFormatFlags.WordBreak Or
            TextFormatFlags.NoPrefix Or
            TextFormatFlags.TextBoxControl

        Dim textSize As Size =
            TextRenderer.MeasureText(
                MessageText,
                Font,
                New Size(maxTextWidth, Integer.MaxValue),
                measureFlags)

        Dim buttonAreaWidth As Integer =
            (ResultButtons.Count * 92) +
            ((ResultButtons.Count - 1) * 8) + 40

        Dim dialogWidth As Integer =
            Math.Max(
                320,
                Math.Max(
                    buttonAreaWidth,
                    textSize.Width + iconSpace + 40))

        Dim messageHeight As Integer =
            Math.Max(32, textSize.Height)

        Dim visibleHeight As Integer =
            Math.Min(messageHeight + 40, 400)

        ClientSize = New Size(dialogWidth, visibleHeight + 58)

        ' Create the message area.
        Dim contentPanel As New Panel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = SystemColors.Window
        }

        ' Add the message text.
        Dim messageLabel As New Label With {
            .Text = MessageText,
            .Location = New Point(20 + iconSpace, 20),
            .AutoSize = True,
            .MaximumSize = New Size(
                dialogWidth - iconSpace - 40, 0),
            .UseMnemonic = False,
            .BackColor = SystemColors.Window,
            .ForeColor = SystemColors.WindowText
        }

        contentPanel.Controls.Add(messageLabel)

        ' Add the system icon, if requested.
        If selectedIcon IsNot Nothing Then
            MessageIcon = selectedIcon.ToBitmap()

            Dim iconBox As New PictureBox With {
                .Image = MessageIcon,
                .Location = New Point(20, 20),
                .Size = New Size(32, 32),
                .SizeMode = PictureBoxSizeMode.StretchImage
            }

            contentPanel.Controls.Add(iconBox)
        End If

        ' Create the bottom button area.
        Dim buttonPanel As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 58,
            .BackColor = SystemColors.Control
        }

        Dim buttonLayout As New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.RightToLeft,
            .WrapContents = False,
            .Padding = New Padding(16, 12, 16, 12),
            .BackColor = SystemColors.Control
        }

        ' Add buttons in reverse order because the
        ' FlowLayoutPanel is arranged right-to-left.
        For i As Integer = ResultButtons.Count - 1 To 0 Step -1
            buttonLayout.Controls.Add(ResultButtons(i))
        Next

        buttonPanel.Controls.Add(buttonLayout)

        Controls.Add(contentPanel)
        Controls.Add(buttonPanel)

        ActiveControl = ResultButtons(defaultIndex)
    End Sub

    Private Sub AddButton(caption As String,
                          result As DialogResult)

        Dim btn As New Button With {
            .Text = caption,
            .DialogResult = result,
            .Size = New Size(92, 28),
            .Margin = New Padding(4, 0, 4, 0),
            .UseVisualStyleBackColor = True,
            .TabIndex = ResultButtons.Count
        }

        ResultButtons.Add(btn)
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)

        ' Prevent Alt+F4 and other close requests when
        ' the dialog does not offer a cancellation option.
        If e.CloseReason = CloseReason.UserClosing AndAlso
           DialogResult = DialogResult.None Then

            If CancelButton Is Nothing Then
                e.Cancel = True
            Else
                DialogResult =
                    DirectCast(CancelButton, Button).DialogResult
            End If
        End If

        MyBase.OnFormClosing(e)
    End Sub

    Protected Overrides Function ProcessCmdKey(
        ByRef msg As Message,
        keyData As Keys
    ) As Boolean

        ' Allow the message box contents to be copied.
        If keyData = (Keys.Control Or Keys.C) Then

            Dim separator As String =
                New String("-"c, 40)

            Dim buttonText As String =
                String.Join(
                    "    ",
                    ResultButtons.Select(
                        Function(btn) btn.Text.Replace("&", "")))

            Dim clipboardText As String =
                String.Join(
                    Environment.NewLine,
                    separator,
                    Text,
                    separator,
                    MessageText,
                    separator,
                    buttonText,
                    separator)

            Try
                Clipboard.SetText(clipboardText)
            Catch ex As Runtime.InteropServices.ExternalException
                ' The clipboard may temporarily be unavailable.
            End Try

            Return True
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)

        If disposing Then
            MessageIcon?.Dispose()
        End If

        MyBase.Dispose(disposing)
    End Sub

    Public Shared Shadows Function Show(
        message As String,
        Optional style As MsgBoxStyle = MsgBoxStyle.OkOnly,
        Optional title As String = "",
        Optional owner As IWin32Window = Nothing
    ) As MsgBoxResult

        Using dialog As New ManagedMessageBox(message, style, title)

            Dim result As DialogResult

            If owner Is Nothing Then
                dialog.StartPosition = FormStartPosition.CenterScreen
                result = dialog.ShowDialog()
            Else
                result = dialog.ShowDialog(owner)
            End If

            Return CType(result, MsgBoxResult)
        End Using
    End Function

End Class