using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;

namespace AiGalDemo.Services
{
    public class DialogueEntry
    {
        public string Exp { get; set; } = "normal"; // 表情
        public string Msg { get; set; } = "";       // 台词
    }

    public class DialogueResponse
    {
        public List<DialogueEntry> Result { get; set; } = new();
    }

    public static class DialogService
    {
        public static List<DialogueEntry> CurrentDialogue { get; private set; } = new();
        public static bool IsPlaying { get; private set; }

        public static void Push(DialogueEntry dialogue)
        {
            CurrentDialogue.Add(dialogue);
        }

        public static void Clear()
        {
            CurrentDialogue.Clear();
        }

        /// <summary>
        /// 从 LLM 原始 JSON 解析对话队列
        /// </summary>
        public static void FromRaw(string raw)
        {
            Clear();

            if (string.IsNullOrWhiteSpace(raw))
                return;

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };
                var response = JsonSerializer.Deserialize<DialogueResponse>(raw, options);

                if (response?.Result != null && response.Result.Count > 0)
                {
                    CurrentDialogue.AddRange(response.Result);
                }
                else
                {
                    GD.PrintErr("dialog parse err: empty result");
                }
            }
            catch (Exception ex)
            {
                GD.PrintErr($"dialog parse err: {ex.Message}");
            }
        }

        /// <summary>
        /// 取出下一句对话
        /// </summary>
        public static DialogueEntry Next()
        {
            if (CurrentDialogue == null || CurrentDialogue.Count == 0)
            {
                IsPlaying = false;
                GD.PrintErr("dialog queue empty");
                return null;
            }

            var first = CurrentDialogue[0];
            if (first == null || string.IsNullOrEmpty(first.Msg))
            {
                IsPlaying = false;
                GD.PrintErr("dialog pop err: empty entry");
                CurrentDialogue.RemoveAt(0);
                return null;
            }

            CurrentDialogue.RemoveAt(0);
            IsPlaying = true;
            return first;
        }
    }
}
