using Godot;
using System;
using AiGalDemo.Services;
using GodotPlugins.Game;

public partial class OptPanel : Panel
{
    [Export] public LineEdit ApiPointInput;
    [Export] public LineEdit KeyInput;
    [Export] public TextEdit PromptInput;
    [Export] public Button ClearButton;
    [Export] public Button ResetPromptButton;

    private const string ConfigPath = "user://settings.cfg";
    private const string Section = "main";

    public void Init()
    {
        LoadConfig();

        ApiPointInput.TextChanged += ApiPointInputOnTextChanged;
        KeyInput.TextChanged += KeyInputOnTextChanged;
        PromptInput.TextChanged += PromptInputOnTextChanged;
        
        ClearButton.Pressed += ClearButtonOnPressed;
        ResetPromptButton.Pressed+= ResetPromptButtonOnPressed;
    }

    private void ResetPromptButtonOnPressed()
    {
        LlmService.LlmPrompt.InitPrompt = LlmService.LlmPrompt.ConstPrompt;
        PromptInput.Text = LlmService.LlmPrompt.InitPrompt;
    }

    private void ClearButtonOnPressed()
    {
        MainManager.Client.ClearMessages();
        if (GetTree().Root.GetNode("Main") is MainManager main)
        {
            main.ShowShowInput();
        }
    }

    private void PromptInputOnTextChanged()
    {
        LlmService.LlmPrompt.InitPrompt = PromptInput.Text;
        SaveConfig("prompt", PromptInput.Text);
    }

    private void KeyInputOnTextChanged(string newText)
    {
        MainManager.Client.SetToken(newText);
        SaveConfig("key", newText);
    }

    private void ApiPointInputOnTextChanged(string newText)
    {
        MainManager.Client.SetApiUrl(newText);
        SaveConfig("api", newText);
    }

    private void SaveConfig(string key, string value)
    {
        var config = new ConfigFile();
        var err = config.Load(ConfigPath);

        // 如果没有文件就新建
        if (err != Error.Ok)
        {
            config = new ConfigFile();
        }

        config.SetValue(Section, key, value);
        config.Save(ConfigPath);
    }

    private void LoadConfig()
    {
        var config = new ConfigFile();
        var err = config.Load(ConfigPath);

        if (err != Error.Ok)
            return;

        var api = (string)config.GetValue(Section, "api", "");
        var key = (string)config.GetValue(Section, "key", "");
        var prompt = (string)config.GetValue(Section, "prompt", LlmService.LlmPrompt.ConstPrompt);

        ApiPointInput.Text = api;
        KeyInput.Text = key;
        PromptInput.Text = prompt;

        // 初始化 MainManager
        if (!string.IsNullOrEmpty(api))
            MainManager.Client.SetApiUrl(api);
        if (!string.IsNullOrEmpty(key))
            MainManager.Client.SetToken(key);
        if (!string.IsNullOrEmpty(prompt))
            LlmService.LlmPrompt.InitPrompt = prompt;
        
        MainManager.Client.ClearMessages();
    }

    public override void _Process(double delta)
    {
    }
}