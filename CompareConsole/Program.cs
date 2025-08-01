
public class MyForm : Form
{
    private TextBox inputBox;
    private Button submitButton;

    public MyForm()
    {
        inputBox = new TextBox { Left = 10, Top = 10, Width = 200 };
        submitButton = new Button { Text = "OK", Left = 220, Top = 8 };
        submitButton.Click += (sender, e) => MessageBox.Show("Du hast eingegeben: " + inputBox.Text);

        Controls.Add(inputBox);
        Controls.Add(submitButton);
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new MyForm());
    }
}