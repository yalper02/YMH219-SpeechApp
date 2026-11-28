using System;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    public class SttService : IDisposable
    {
        private SpeechRecognitionEngine _recognizer;
        private bool _isListening;
        private bool _disposed;

        public event Action<string> TextRecognized;
        public event Action<string> StatusChanged;
        public event Action<string> ErrorOccurred;

        public bool IsListening => _isListening;

        public void StartListening(string preferredCulture = null)
        {
            if (_isListening) return;

            try
            {
                EnsureRecognizerInitialized(preferredCulture);
                _recognizer.SetInputToDefaultAudioDevice();
                _recognizer.RecognizeAsync(RecognizeMode.Multiple);
                _isListening = true;
                StatusChanged?.Invoke("Mikrofon dinleniyor...");
            }
            catch (InvalidOperationException)
            {
                CleanupRecognizer();
                ErrorOccurred?.Invoke("Mikrofon bulunamadı veya konuşma tanıma girişi başlatılamadı. Lütfen mikrofon bağlantınızı ve ses ayarlarınızı kontrol edin.");
            }
            catch (Exception ex)
            {
                CleanupRecognizer();
                ErrorOccurred?.Invoke($"Konuşma tanıma başlatılamadı: {ex.Message}");
            }
        }

        public void StopListening()
        {
            if (!_isListening || _recognizer == null) return;

            try
            {
                _recognizer.RecognizeAsyncStop();
                _isListening = false;
                StatusChanged?.Invoke("Hazır");
            }
            catch (Exception ex)
            {
                _isListening = false;
                ErrorOccurred?.Invoke($"Dinleme durdurulurken hata oluştu: {ex.Message}");
            }
        }

        private void EnsureRecognizerInitialized(string preferredCulture)
        {
            if (_recognizer != null) return;

            var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
            if (installedRecognizers == null || installedRecognizers.Count == 0)
            {
                throw new InvalidOperationException("Sistemde kurulu konuşma tanıma motoru bulunamadı.");
            }

            RecognizerInfo selectedInfo = null;
            if (!string.IsNullOrWhiteSpace(preferredCulture))
            {
                selectedInfo = installedRecognizers.FirstOrDefault(r =>
                    r.Culture.Name.Equals(preferredCulture, StringComparison.OrdinalIgnoreCase));
            }

            selectedInfo ??= installedRecognizers.FirstOrDefault(r =>
                                 r.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                             ?? installedRecognizers.First();

            _recognizer = new SpeechRecognitionEngine(selectedInfo);
            _recognizer.LoadGrammar(new DictationGrammar());
            _recognizer.SpeechRecognized += OnSpeechRecognized;
            _recognizer.RecognizeCompleted += OnRecognizeCompleted;
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
            {
                TextRecognized?.Invoke(e.Result.Text);
            }
        }

        private void OnRecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            _isListening = false;

            if (e.Error != null)
            {
                ErrorOccurred?.Invoke($"Konuşma tanıma hatası: {e.Error.Message}");
            }
            else if (!string.IsNullOrWhiteSpace(e.BabbleTimeout ? "" : null))
            {
                StatusChanged?.Invoke("Hazır");
            }
            else
            {
                StatusChanged?.Invoke("Hazır");
            }
        }

        private void CleanupRecognizer()
        {
            _isListening = false;
            if (_recognizer != null)
            {
                _recognizer.SpeechRecognized -= OnSpeechRecognized;
                _recognizer.RecognizeCompleted -= OnRecognizeCompleted;
                _recognizer.Dispose();
                _recognizer = null;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            StopListening();
            CleanupRecognizer();
            GC.SuppressFinalize(this);
        }
    }
}