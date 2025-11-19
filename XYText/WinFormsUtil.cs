namespace XYText;

public static class WinFormsUtil
{
    // Message Displays
    public static DialogResult Error(params string[] lines)
    {
        System.Media.SystemSounds.Exclamation.Play();
        string msg = string.Join(Environment.NewLine + Environment.NewLine, lines);
        return MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static DialogResult Alert(params string[] lines)
    {
        System.Media.SystemSounds.Asterisk.Play();
        string msg = string.Join(Environment.NewLine + Environment.NewLine, lines);
        return MessageBox.Show(msg, "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static DialogResult Prompt(MessageBoxButtons btn, params string[] lines)
    {
        System.Media.SystemSounds.Question.Play();
        string msg = string.Join(Environment.NewLine + Environment.NewLine, lines);
        return MessageBox.Show(msg, "Prompt", btn, MessageBoxIcon.Asterisk);
    }

    public static int ToInt32(string value)
    {
        string? val = value?.Replace(" ", "").Replace("_", "").Trim();
        return string.IsNullOrWhiteSpace(val) ? 0 : int.Parse(val);
    }
}