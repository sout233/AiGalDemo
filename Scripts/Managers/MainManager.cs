using Godot;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using AiGalDemo.Services;

public partial class MainManager : Node2D
{
    public static LineEdit LineEdit;
    public static DialogPanel DialogPanel;
    public static LlmService.SiliconFlowClient Client;
    public static Label TitleLabel;
    public static Label ContentLabel;
    public static Sprite2D White毛;
    public static Button OptButton;
    public static OptPanel OptPanel;

    public override void _Ready()
    {
        LineEdit = GetNode<LineEdit>("CanvasLayer/Control/LineEdit");
        DialogPanel = GetNode<DialogPanel>("CanvasLayer/Panel");
        TitleLabel = GetNode<Label>("CanvasLayer/Title");
        ContentLabel = GetNode<Label>("CanvasLayer/Content");
        White毛 = GetNode<Sprite2D>("CanvasLayer/White毛");
        OptButton = GetNode<Button>("CanvasLayer/OptButton");
        OptPanel = GetNode<OptPanel>("CanvasLayer/OptPanel");

        DialogPanel.Smaller();
        OptPanel.Hide();
        LineEdit.TextSubmitted += Submit;
        OptButton.Pressed += OptButtonOnPressed;

        Client = new LlmService.SiliconFlowClient();
        Client.ClearMessages();
        // Client.AddUserMessage(LlmService.LlmPrompt.InitPrompt);
        
        OptPanel.Init();

        TweenHide(TitleLabel);
        TweenHide(ContentLabel);

        ContentLabel.Text = "...";
    }

    private void OptButtonOnPressed()
    {
        OptPanel.Visible = !OptPanel.Visible;
    }

    private async void Submit(string newText)
    {
        try
        {
            LineEdit.Text = string.Empty;
            ContentLabel.Text = "...";
            LineEdit.Hide();
            DialogPanel.Reset();
            TweenShow(TitleLabel);
            TweenShow(ContentLabel);

            Client.AddUserMessage(newText);

            var response = await Client.CreateChatCompletionAsync(
                "Qwen/Qwen3-8B"
            );


            using var doc = JsonDocument.Parse(response);
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            DialogService.FromRaw(content);
            GD.Print(content);

            var entry = DialogService.Next();
            ContentLabel.Text = entry.Msg;
            White毛.Texture = GD.Load<Texture2D>($"res://Assets/{MatchSpriteTexture(entry.Exp)}.png");
        }
        catch (Exception e)
        {
            GD.Print(e);
            ShowShowInput();
        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    private void TweenHide(CanvasItem item)
    {
        var tween = GetTree().CreateTween();
        tween.TweenProperty(item, "modulate", Colors.Transparent, 1.0f);
    }

    private void TweenShow(CanvasItem item)
    {
        var tween = GetTree().CreateTween();
        tween.TweenProperty(item, "modulate", Colors.White, 1.0f);
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent && DialogService.IsPlaying)
        {
            if (keyEvent.Pressed && !keyEvent.Echo && keyEvent.Keycode == Key.Space)
            {
                var entry = DialogService.Next();
                if (entry != null)
                {
                    ContentLabel.Text = entry.Msg;
                    White毛.Texture = GD.Load<Texture2D>($"res://Assets/{MatchSpriteTexture(entry.Exp)}.png");

                    var random = new Random();
                    if (random.NextDouble() > 0.5)
                    {
                        var tween = GetTree().CreateTween();
                        tween.TweenProperty(White毛, "position", White毛.Position - new Vector2(0, 10), 0.2f);
                        tween.TweenProperty(White毛, "position", White毛.Position + new Vector2(0, 10), 0.2f);
                    }
                }
                else
                {
                    ShowShowInput();
                }
            }
        }
    }

    private string MatchSpriteTexture(string name)
    {
        return name switch
        {
            "happy" => "happy2",
            "surprise" => "happy1",
            "normal" => "normal1",
            "angry" => "happy3",
            _ => name,
        };
    }

    public void ShowShowInput()
    {
        DialogService.Clear();
        TweenHide(ContentLabel);
        TweenHide(TitleLabel);
        DialogPanel.Smaller();
        LineEdit.Show();
    }
}