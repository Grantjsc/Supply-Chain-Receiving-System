Public Class LogIn_Form
    Private Sub LogIn_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panel1.BackColor = Color.FromArgb(238, 255, 255, 255)
        txtUser.Text = Environment.UserName
    End Sub

    Private Sub txtUser_KeyUp(sender As Object, e As KeyEventArgs) Handles txtUser.KeyUp
        If e.KeyCode = Keys.Enter Then
            txtPass.Focus()
        End If
    End Sub

    Private Sub txtPass_KeyUp(sender As Object, e As KeyEventArgs) Handles txtPass.KeyUp
        If e.KeyCode = Keys.Enter Then
            If String.IsNullOrEmpty(txtUser.Text) Or String.IsNullOrEmpty(txtPass.Text) Then
                MsgBox("Enter username or password!", MsgBoxStyle.Critical)
            Else
                Check_Account()
            End If
        End If
    End Sub

    Private Sub chkShow_CheckedChanged(sender As Object, e As EventArgs) Handles chkShow.CheckedChanged
        If chkShow.Checked = True Then
            txtPass.PasswordChar = ""
        Else
            txtPass.PasswordChar = "●"
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrEmpty(txtUser.Text) Or String.IsNullOrEmpty(txtPass.Text) Then
            MsgBox("Enter username or password!", MsgBoxStyle.Critical)
        Else
            Check_Account()
        End If
    End Sub

    Private Sub LinklblSignUp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinklblSignUp.LinkClicked

    End Sub
End Class