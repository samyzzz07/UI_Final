using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CarRental;

public static class LogoutButtonHelper
{
    public static Button AddLogoutButton(Form form)
    {
        var button = new Button
        {
            Text = "Logout",
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Size = new Size(96, 34),
            BackColor = AppTheme.Accent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            TabStop = false,
            Location = new Point(form.ClientSize.Width - 112, form.ClientSize.Height - 50)
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => Logout(form);

        form.Controls.Add(button);
        button.BringToFront();
        return button;
    }

    private static void Logout(Form currentForm)
    {
        // Close all open forms first, but preserve the root form
        var openForms = Application.OpenForms.Cast<Form>().ToList();
        var rootForm = openForms.FirstOrDefault();
        
        foreach (var form in openForms)
        {
            // Keep the root form alive to avoid terminating the message loop
            if (!ReferenceEquals(form, rootForm))
            {
                form.Close();
            }
        }

        // Reset the root form to show the login screen
        if (rootForm is LoginForm loginForm)
        {
            loginForm.ResetForm();
            loginForm.Show();
            loginForm.BringToFront();
            loginForm.Focus();
        }
    }
}