using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public class TtsService : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private bool _disposed;

        public event Action<string> StatusChanged;
        public event Action<string> ErrorOccurred;

        public TtsService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SpeakCompleted += OnSpeakCompleted;
        }

        public SynthesizerState State => _synthesizer.State;

        public IReadOnlyList<string> GetInstalledVoices()
        {
            try
            {
                return _synthesizer.GetInstalledVoices()
                    .Where(v => v.Enabled)
                    .Select(v => v.VoiceInfo.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Ses listesi alınamadı: {ex.Message}");
                return Array.Empty<string>();
            }
        }

        public void Speak(string text, int rate = 0, string voiceName = null)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                ErrorOccurred?.Invoke("Lütfen seslendirilecek bir metin girin.");
                return;
            }

            try
            {
                Stop();

                if (!string.IsNullOrWhiteSpace(voiceName))
                {
                    _synthesizer.SelectVoice(voiceName);
                }

                _synthesizer.Rate = Math.Max(-10, Math.Min(10, rate));

                if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                }

                _synthesizer.SpeakAsync(text);
                StatusChanged?.Invoke("Metin okunuyor...");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Seslendirme başlatılamadı: {ex.Message}");
            }
        }

        public void PauseOrResume()
        {
            try
            {
                if (_synthesizer.State == SynthesizerState.Speaking)
                {
                    _synthesizer.Pause();
                    StatusChanged?.Invoke("Seslendirme duraklatıldı.");
                }
                else if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                    StatusChanged?.Invoke("Metin okunuyor...");
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Duraklatma/devam işlemi başarısız: {ex.Message}");
            }
        }

        public void Stop()
        {
            try
            {
                if (_synthesizer.State == SynthesizerState.Paused)
                {
                    _synthesizer.Resume();
                }

                _synthesizer.SpeakAsyncCancelAll();
                StatusChanged?.Invoke("Hazır");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Seslendirme durdurulamadı: {ex.Message}");
            }
        }

        private void OnSpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                StatusChanged?.Invoke("Seslendirme durduruldu.");
            }
            else if (e.Error != null)
            {
                ErrorOccurred?.Invoke($"Seslendirme sırasında hata oluştu: {e.Error.Message}");
            }
            else
            {
                StatusChanged?.Invoke("Hazır");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _synthesizer.SpeakCompleted -= OnSpeakCompleted;
            _synthesizer.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}