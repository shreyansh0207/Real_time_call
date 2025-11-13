using Microsoft.Win32;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using NAudio.Wave;

namespace AccentConverterGUI
{
    public partial class MainWindow : Window
    {
        private string selectedFilePath = "";

        // ✅ API keys for Deepgram and ElevenLabs
        private readonly string deepgramApiKey = "758a59d0488622594f6060cf39a4406da13f8187";
        private readonly string elevenLabsApiKey = "sk_41999e8c61db3999691c2cb7dd0f737b3b9f328cab595b82";
        private readonly string voiceId = "EXAVITQu4vr4xnSDxMaL"; // Rachel voice (American Accent)

        private WaveOutEvent waveOut;
        private Mp3FileReader reader;

        public MainWindow()
        {
            InitializeComponent();
        }

        // 📤 File upload button
        private void UploadFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Audio Files (*.mp3;*.wav)|*.mp3;*.wav"
            };
            if (dialog.ShowDialog() == true)
            {
                selectedFilePath = dialog.FileName;
                statusText.Text = $"Selected: {Path.GetFileName(selectedFilePath)}";
            }
        }

        // 🔁 Convert button
        private async void Convert_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Please select a voice file first.");
                return;
            }

            statusText.Text = "🎧 Transcribing using Deepgram...";
            string text = await TranscribeWithDeepgram(selectedFilePath);
            if (text == null)
            {
                statusText.Text = "❌ Transcription failed.";
                return;
            }

            statusText.Text = "🗣 Converting to American accent...";
            bool success = await ConvertTextToSpeech(text);
            statusText.Text = success ? "✅ Done! Audio saved." : "❌ Conversion failed.";
        }

        // 🎤 Deepgram transcription
        private async Task<string> TranscribeWithDeepgram(string filePath)
        {
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", deepgramApiKey);

            using var fileStream = File.OpenRead(filePath);
            using var content = new StreamContent(fileStream);
            content.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");

            var response = await client.PostAsync("https://api.deepgram.com/v1/listen", content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Deepgram Error: " + result);
                return null;
            }

            var json = JsonDocument.Parse(result);
            return json.RootElement
                        .GetProperty("results")
                        .GetProperty("channels")[0]
                        .GetProperty("alternatives")[0]
                        .GetProperty("transcript")
                        .GetString();
        }

        // 🔊 ElevenLabs TTS
        private async Task<bool> ConvertTextToSpeech(string text)
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("xi-api-key", elevenLabsApiKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("audio/mpeg"));

                var payload = new
                {
                    text = text,
                    model_id = "eleven_monolingual_v1",
                    voice_settings = new
                    {
                        stability = 0.5,
                        similarity_boost = 0.75
                    }
                };

                string json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"https://api.elevenlabs.io/v1/text-to-speech/{voiceId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("ElevenLabs Error: " + error);
                    return false;
                }

                if (File.Exists("converted_output.mp3"))
                {
                    try { File.Delete("converted_output.mp3"); }
                    catch (IOException)
                    {
                        MessageBox.Show("Please stop the current audio before converting again.");
                        return false;
                    }
                }

                byte[] audioData = await response.Content.ReadAsByteArrayAsync();
                File.WriteAllBytes("converted_output.mp3", audioData);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Text-to-Speech Error: " + ex.Message);
                return false;
            }
        }

        // ▶️ Play button
        private void Play_Click(object sender, RoutedEventArgs e)
        {
            PlayAudio("converted_output.mp3");
        }

        // 🛑 Stop button
        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            waveOut?.Stop();
            waveOut?.Dispose();
            reader?.Dispose();
            waveOut = null;
            reader = null;

            statusText.Text = "⏹️ Audio stopped.";
        }

        private void PlayAudio(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("Converted audio not found.");
                    return;
                }

                waveOut?.Stop();
                waveOut?.Dispose();
                reader?.Dispose();

                reader = new Mp3FileReader(path);
                waveOut = new WaveOutEvent();
                waveOut.Init(reader);
                waveOut.Play();

                statusText.Text = "🎶 Playing audio...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Playback Error: " + ex.Message);
            }
        }

        // 🎙 Mic recording
        private async void RecordAndConvert_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                statusText.Text = "🎙 Recording from mic...";

                string micInput = "mic_input.wav";
                int recordSeconds = 5;

                using var waveIn = new WaveInEvent();
                using var writer = new WaveFileWriter(micInput, waveIn.WaveFormat);

                waveIn.DataAvailable += (s, a) => writer.Write(a.Buffer, 0, a.BytesRecorded);
                waveIn.StartRecording();

                await Task.Delay(recordSeconds * 1000);

                waveIn.StopRecording();
                writer.Dispose();

                statusText.Text = "📝 Transcribing...";
                string text = await TranscribeWithDeepgram(micInput);

                if (text == null)
                {
                    statusText.Text = "❌ Transcription failed.";
                    return;
                }

                statusText.Text = "🔊 Converting...";
                bool success = await ConvertTextToSpeech(text);

                statusText.Text = success ? "✅ Playing output..." : "❌ Conversion failed.";
                if (success)
                {
                    PlayAudio("converted_output.mp3");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mic Error: " + ex.Message);
                statusText.Text = "❌ Something went wrong.";
            }
        }
    }
}
