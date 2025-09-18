using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace I18nTemplate
{
    /// <summary>
    /// Complete internationalization template manager for Unity projects.
    /// Supports 15 languages with built-in template translations and font switching.
    /// Zero external dependencies - uses only PlayerPrefs and TextMesh Pro.
    /// </summary>
    public class I18nTemplateManager : MonoBehaviour
    {
        #region Singleton
        public static I18nTemplateManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeTemplateTranslations();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        #endregion

        #region Events
        /// <summary>
        /// Event fired when language is changed. UI components can subscribe to this for real-time updates.
        /// </summary>
        public static event System.Action OnLanguageChanged;
        
        /// <summary>
        /// Event fired when font is changed. UI components can subscribe to update their fonts.
        /// </summary>
        public static event System.Action OnFontChanged;
        #endregion

        #region Language Properties
        [Header("Language Settings")]
        [SerializeField] private SystemLanguage currentLanguage = SystemLanguage.English;
        
        /// <summary>
        /// Get or set the current language. Setting this will trigger OnLanguageChanged event.
        /// </summary>
        public SystemLanguage CurrentLanguage
        {
            get => currentLanguage;
            set
            {
                if (currentLanguage != value)
                {
                    currentLanguage = value;
                    PlayerPrefs.SetString("I18n_Language", value.ToString());
                    OnLanguageChanged?.Invoke();
                }
            }
        }

        /// <summary>
        /// Get the current language as a string code (e.g., "EN", "ES", "FR")
        /// </summary>
        public string CurrentLanguageCode => GetLanguageCode(currentLanguage);
        #endregion

        #region Font Management
        [Header("Font Settings")]
        [SerializeField] private TMP_FontAsset defaultFont;
        [SerializeField] private TMP_FontAsset chineseFont;
        [SerializeField] private TMP_FontAsset koreanFont;
        [SerializeField] private TMP_FontAsset thaiFont;
        [SerializeField] private TMP_FontAsset japaneseFont;

        /// <summary>
        /// Get the appropriate font for the current language
        /// </summary>
        public TMP_FontAsset CurrentFont
        {
            get
            {
                switch (currentLanguage)
                {
                    case SystemLanguage.ChineseTraditional:
                        return chineseFont != null ? chineseFont : defaultFont;
                    case SystemLanguage.Korean:
                        return koreanFont != null ? koreanFont : defaultFont;
                    case SystemLanguage.Thai:
                        return thaiFont != null ? thaiFont : defaultFont;
                    case SystemLanguage.Japanese:
                        return japaneseFont != null ? japaneseFont : defaultFont;
                    default:
                        return defaultFont;
                }
            }
        }

        /// <summary>
        /// Set fonts for specific languages. Call this during initialization.
        /// </summary>
        public void SetFonts(TMP_FontAsset defaultFont, TMP_FontAsset chineseFont = null, 
                            TMP_FontAsset koreanFont = null, TMP_FontAsset thaiFont = null, 
                            TMP_FontAsset japaneseFont = null)
        {
            this.defaultFont = defaultFont;
            this.chineseFont = chineseFont;
            this.koreanFont = koreanFont;
            this.thaiFont = thaiFont;
            this.japaneseFont = japaneseFont;
            OnFontChanged?.Invoke();
        }
        #endregion

        #region Translation Storage
        /// <summary>
        /// Dictionary storing all translations. Key format: "TranslationKey_LanguageCode"
        /// </summary>
        private Dictionary<string, string> translations = new Dictionary<string, string>();

        /// <summary>
        /// Supported languages in the template system
        /// </summary>
        public static readonly SystemLanguage[] SupportedLanguages = {
            SystemLanguage.English,      // EN
            SystemLanguage.Spanish,      // ES  
            SystemLanguage.Portuguese,   // PT
            SystemLanguage.French,       // FR
            SystemLanguage.German,       // DE
            SystemLanguage.Italian,      // IT
            SystemLanguage.Polish,       // PL
            SystemLanguage.Turkish,      // TR
            SystemLanguage.Thai,         // TH
            SystemLanguage.Vietnamese,   // VI
            SystemLanguage.Indonesian,   // ID
            SystemLanguage.Unknown,      // TL (Filipino/Tagalog)
            SystemLanguage.Korean,       // KO
            SystemLanguage.ChineseTraditional, // ZH-TW
            SystemLanguage.Japanese      // JA
        };
        #endregion

        #region Initialization
        private void Start()
        {
            LoadSavedLanguage();
        }

        /// <summary>
        /// Load previously saved language from PlayerPrefs
        /// </summary>
        private void LoadSavedLanguage()
        {
            string savedLang = PlayerPrefs.GetString("I18n_Language", SystemLanguage.English.ToString());
            if (System.Enum.TryParse(savedLang, out SystemLanguage language))
            {
                currentLanguage = language;
            }
            else
            {
                // Fallback to system language if supported
                SystemLanguage systemLang = Application.systemLanguage;
                currentLanguage = IsLanguageSupported(systemLang) ? systemLang : SystemLanguage.English;
            }
        }

        /// <summary>
        /// Check if a language is supported by the template system
        /// </summary>
        public static bool IsLanguageSupported(SystemLanguage language)
        {
            return System.Array.IndexOf(SupportedLanguages, language) >= 0;
        }

        /// <summary>
        /// Get the two-letter language code for a SystemLanguage
        /// </summary>
        public static string GetLanguageCode(SystemLanguage language)
        {
            switch (language)
            {
                case SystemLanguage.English: return "EN";
                case SystemLanguage.Spanish: return "ES";
                case SystemLanguage.Portuguese: return "PT";
                case SystemLanguage.French: return "FR";
                case SystemLanguage.German: return "DE";
                case SystemLanguage.Italian: return "IT";
                case SystemLanguage.Polish: return "PL";
                case SystemLanguage.Turkish: return "TR";
                case SystemLanguage.Thai: return "TH";
                case SystemLanguage.Vietnamese: return "VI";
                case SystemLanguage.Indonesian: return "ID";
                case SystemLanguage.Unknown: return "TL"; // Filipino/Tagalog
                case SystemLanguage.Korean: return "KO";
                case SystemLanguage.ChineseTraditional: return "ZH-TW";
                case SystemLanguage.Japanese: return "JA";
                default: return "EN";
            }
        }

        /// <summary>
        /// Get SystemLanguage from language code
        /// </summary>
        public static SystemLanguage GetLanguageFromCode(string code)
        {
            switch (code?.ToUpper())
            {
                case "EN": return SystemLanguage.English;
                case "ES": return SystemLanguage.Spanish;
                case "PT": return SystemLanguage.Portuguese;
                case "FR": return SystemLanguage.French;
                case "DE": return SystemLanguage.German;
                case "IT": return SystemLanguage.Italian;
                case "PL": return SystemLanguage.Polish;
                case "TR": return SystemLanguage.Turkish;
                case "TH": return SystemLanguage.Thai;
                case "VI": return SystemLanguage.Vietnamese;
                case "ID": return SystemLanguage.Indonesian;
                case "TL": return SystemLanguage.Unknown; // Filipino/Tagalog
                case "KO": return SystemLanguage.Korean;
                case "ZH-TW": return SystemLanguage.ChineseTraditional;
                case "JA": return SystemLanguage.Japanese;
                default: return SystemLanguage.English;
            }
        }
        #endregion

        #region Translation API
        /// <summary>
        /// Get a translated string for the current language
        /// </summary>
        /// <param name="key">Translation key</param>
        /// <param name="fallback">Fallback text if translation not found</param>
        /// <returns>Translated string or fallback</returns>
        public string GetText(string key, string fallback = null)
        {
            return GetText(key, currentLanguage, fallback);
        }

        /// <summary>
        /// Get a translated string for a specific language
        /// </summary>
        /// <param name="key">Translation key</param>
        /// <param name="language">Target language</param>
        /// <param name="fallback">Fallback text if translation not found</param>
        /// <returns>Translated string or fallback</returns>
        public string GetText(string key, SystemLanguage language, string fallback = null)
        {
            if (string.IsNullOrEmpty(key))
                return fallback ?? key ?? "";

            string fullKey = $"{key}_{GetLanguageCode(language)}";
            
            if (translations.TryGetValue(fullKey, out string translation) && !string.IsNullOrEmpty(translation))
            {
                return translation;
            }

            // Try English as fallback
            if (language != SystemLanguage.English)
            {
                string englishKey = $"{key}_EN";
                if (translations.TryGetValue(englishKey, out string englishTranslation) && !string.IsNullOrEmpty(englishTranslation))
                {
                    return englishTranslation;
                }
            }

            return fallback ?? $"[{key}]";
        }

        /// <summary>
        /// Add a new translation to the system
        /// </summary>
        /// <param name="key">Translation key</param>
        /// <param name="language">Language for this translation</param>
        /// <param name="translation">The translated text</param>
        public void AddTranslation(string key, SystemLanguage language, string translation)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(translation))
                return;

            string fullKey = $"{key}_{GetLanguageCode(language)}";
            translations[fullKey] = translation;
        }

        /// <summary>
        /// Add translations for multiple languages at once
        /// </summary>
        /// <param name="key">Translation key</param>
        /// <param name="translationsByLanguage">Dictionary of language code to translation</param>
        public void AddTranslations(string key, Dictionary<string, string> translationsByLanguage)
        {
            if (string.IsNullOrEmpty(key) || translationsByLanguage == null)
                return;

            foreach (var kvp in translationsByLanguage)
            {
                SystemLanguage language = GetLanguageFromCode(kvp.Key);
                AddTranslation(key, language, kvp.Value);
            }
        }

        /// <summary>
        /// Check if a translation exists for the given key and language
        /// </summary>
        public bool HasTranslation(string key, SystemLanguage language)
        {
            string fullKey = $"{key}_{GetLanguageCode(language)}";
            return translations.ContainsKey(fullKey) && !string.IsNullOrEmpty(translations[fullKey]);
        }

        /// <summary>
        /// Get all available translation keys
        /// </summary>
        public string[] GetAllTranslationKeys()
        {
            HashSet<string> keys = new HashSet<string>();
            foreach (string fullKey in translations.Keys)
            {
                int lastUnderscore = fullKey.LastIndexOf('_');
                if (lastUnderscore > 0)
                {
                    string key = fullKey.Substring(0, lastUnderscore);
                    keys.Add(key);
                }
            }
            string[] keyArray = new string[keys.Count];
            keys.CopyTo(keyArray);
            return keyArray;
        }
        #endregion

        #region Template Translations
        /// <summary>
        /// Initialize all built-in template translations.
        /// This provides a complete set of common UI translations for 15 languages.
        /// </summary>
        private void InitializeTemplateTranslations()
        {
            // Common UI Elements
            AddTranslations("ui_play", new Dictionary<string, string>
            {
                { "EN", "Play" }, { "ES", "Jugar" }, { "PT", "Jogar" }, { "FR", "Jouer" },
                { "DE", "Spielen" }, { "IT", "Gioca" }, { "PL", "Graj" }, { "TR", "Oyna" },
                { "TH", "เล่น" }, { "VI", "Chơi" }, { "ID", "Main" }, { "TL", "Laro" },
                { "KO", "게임" }, { "ZH-TW", "開始" }, { "JA", "プレイ" }
            });

            AddTranslations("ui_settings", new Dictionary<string, string>
            {
                { "EN", "Settings" }, { "ES", "Configuración" }, { "PT", "Configurações" }, { "FR", "Paramètres" },
                { "DE", "Einstellungen" }, { "IT", "Impostazioni" }, { "PL", "Ustawienia" }, { "TR", "Ayarlar" },
                { "TH", "การตั้งค่า" }, { "VI", "Cài đặt" }, { "ID", "Pengaturan" }, { "TL", "Mga Setting" },
                { "KO", "설정" }, { "ZH-TW", "設定" }, { "JA", "設定" }
            });

            AddTranslations("ui_quit", new Dictionary<string, string>
            {
                { "EN", "Quit" }, { "ES", "Salir" }, { "PT", "Sair" }, { "FR", "Quitter" },
                { "DE", "Beenden" }, { "IT", "Esci" }, { "PL", "Wyjdź" }, { "TR", "Çıkış" },
                { "TH", "ออก" }, { "VI", "Thoát" }, { "ID", "Keluar" }, { "TL", "Lumabas" },
                { "KO", "종료" }, { "ZH-TW", "退出" }, { "JA", "終了" }
            });

            AddTranslations("ui_back", new Dictionary<string, string>
            {
                { "EN", "Back" }, { "ES", "Atrás" }, { "PT", "Voltar" }, { "FR", "Retour" },
                { "DE", "Zurück" }, { "IT", "Indietro" }, { "PL", "Wstecz" }, { "TR", "Geri" },
                { "TH", "กลับ" }, { "VI", "Quay lại" }, { "ID", "Kembali" }, { "TL", "Bumalik" },
                { "KO", "뒤로" }, { "ZH-TW", "返回" }, { "JA", "戻る" }
            });

            AddTranslations("ui_continue", new Dictionary<string, string>
            {
                { "EN", "Continue" }, { "ES", "Continuar" }, { "PT", "Continuar" }, { "FR", "Continuer" },
                { "DE", "Weiter" }, { "IT", "Continua" }, { "PL", "Kontynuuj" }, { "TR", "Devam" },
                { "TH", "ดำเนินการต่อ" }, { "VI", "Tiếp tục" }, { "ID", "Lanjutkan" }, { "TL", "Magpatuloy" },
                { "KO", "계속" }, { "ZH-TW", "繼續" }, { "JA", "続行" }
            });

            AddTranslations("ui_pause", new Dictionary<string, string>
            {
                { "EN", "Pause" }, { "ES", "Pausar" }, { "PT", "Pausar" }, { "FR", "Pause" },
                { "DE", "Pausieren" }, { "IT", "Pausa" }, { "PL", "Pauza" }, { "TR", "Duraklat" },
                { "TH", "หยุดชั่วคราว" }, { "VI", "Tạm dừng" }, { "ID", "Jeda" }, { "TL", "Tigil" },
                { "KO", "일시정지" }, { "ZH-TW", "暫停" }, { "JA", "一時停止" }
            });

            AddTranslations("ui_resume", new Dictionary<string, string>
            {
                { "EN", "Resume" }, { "ES", "Reanudar" }, { "PT", "Retomar" }, { "FR", "Reprendre" },
                { "DE", "Fortsetzen" }, { "IT", "Riprendi" }, { "PL", "Wznów" }, { "TR", "Devam Et" },
                { "TH", "เล่นต่อ" }, { "VI", "Tiếp tục" }, { "ID", "Lanjutkan" }, { "TL", "Ipagpatuloy" },
                { "KO", "계속하기" }, { "ZH-TW", "繼續" }, { "JA", "再開" }
            });

            AddTranslations("ui_restart", new Dictionary<string, string>
            {
                { "EN", "Restart" }, { "ES", "Reiniciar" }, { "PT", "Reiniciar" }, { "FR", "Redémarrer" },
                { "DE", "Neustart" }, { "IT", "Ricomincia" }, { "PL", "Restart" }, { "TR", "Yeniden Başlat" },
                { "TH", "เริ่มใหม่" }, { "VI", "Khởi động lại" }, { "ID", "Mulai Ulang" }, { "TL", "Simulan Muli" },
                { "KO", "다시시작" }, { "ZH-TW", "重新開始" }, { "JA", "リスタート" }
            });

            AddTranslations("ui_menu", new Dictionary<string, string>
            {
                { "EN", "Menu" }, { "ES", "Menú" }, { "PT", "Menu" }, { "FR", "Menu" },
                { "DE", "Menü" }, { "IT", "Menu" }, { "PL", "Menu" }, { "TR", "Menü" },
                { "TH", "เมนู" }, { "VI", "Menu" }, { "ID", "Menu" }, { "TL", "Menu" },
                { "KO", "메뉴" }, { "ZH-TW", "選單" }, { "JA", "メニュー" }
            });

            // Game States
            AddTranslations("game_over", new Dictionary<string, string>
            {
                { "EN", "Game Over" }, { "ES", "Fin del Juego" }, { "PT", "Fim de Jogo" }, { "FR", "Jeu Terminé" },
                { "DE", "Spiel Vorbei" }, { "IT", "Game Over" }, { "PL", "Koniec Gry" }, { "TR", "Oyun Bitti" },
                { "TH", "จบเกม" }, { "VI", "Trò chơi kết thúc" }, { "ID", "Permainan Berakhir" }, { "TL", "Tapos na ang Laro" },
                { "KO", "게임 오버" }, { "ZH-TW", "遊戲結束" }, { "JA", "ゲームオーバー" }
            });

            AddTranslations("victory", new Dictionary<string, string>
            {
                { "EN", "Victory!" }, { "ES", "¡Victoria!" }, { "PT", "Vitória!" }, { "FR", "Victoire!" },
                { "DE", "Sieg!" }, { "IT", "Vittoria!" }, { "PL", "Zwycięstwo!" }, { "TR", "Zafer!" },
                { "TH", "ชัยชนะ!" }, { "VI", "Chiến thắng!" }, { "ID", "Kemenangan!" }, { "TL", "Tagumpay!" },
                { "KO", "승리!" }, { "ZH-TW", "勝利!" }, { "JA", "勝利!" }
            });

            AddTranslations("level_complete", new Dictionary<string, string>
            {
                { "EN", "Level Complete!" }, { "ES", "¡Nivel Completado!" }, { "PT", "Nível Concluído!" }, { "FR", "Niveau Terminé!" },
                { "DE", "Level Abgeschlossen!" }, { "IT", "Livello Completato!" }, { "PL", "Poziom Ukończony!" }, { "TR", "Seviye Tamamlandı!" },
                { "TH", "ผ่านด่านแล้ว!" }, { "VI", "Hoàn thành cấp độ!" }, { "ID", "Level Selesai!" }, { "TL", "Natapos ang Level!" },
                { "KO", "레벨 완료!" }, { "ZH-TW", "關卡完成!" }, { "JA", "レベルクリア!" }
            });

            // Score & Progress
            AddTranslations("score", new Dictionary<string, string>
            {
                { "EN", "Score" }, { "ES", "Puntuación" }, { "PT", "Pontuação" }, { "FR", "Score" },
                { "DE", "Punktzahl" }, { "IT", "Punteggio" }, { "PL", "Wynik" }, { "TR", "Skor" },
                { "TH", "คะแนน" }, { "VI", "Điểm số" }, { "ID", "Skor" }, { "TL", "Puntos" },
                { "KO", "점수" }, { "ZH-TW", "分數" }, { "JA", "スコア" }
            });

            AddTranslations("high_score", new Dictionary<string, string>
            {
                { "EN", "High Score" }, { "ES", "Mejor Puntuación" }, { "PT", "Melhor Pontuação" }, { "FR", "Meilleur Score" },
                { "DE", "Höchstpunktzahl" }, { "IT", "Punteggio Massimo" }, { "PL", "Najlepszy Wynik" }, { "TR", "En Yüksek Skor" },
                { "TH", "คะแนนสูงสุด" }, { "VI", "Điểm cao nhất" }, { "ID", "Skor Tertinggi" }, { "TL", "Pinakamataas na Puntos" },
                { "KO", "최고 점수" }, { "ZH-TW", "最高分" }, { "JA", "ハイスコア" }
            });

            AddTranslations("level", new Dictionary<string, string>
            {
                { "EN", "Level" }, { "ES", "Nivel" }, { "PT", "Nível" }, { "FR", "Niveau" },
                { "DE", "Level" }, { "IT", "Livello" }, { "PL", "Poziom" }, { "TR", "Seviye" },
                { "TH", "ด่าน" }, { "VI", "Cấp độ" }, { "ID", "Level" }, { "TL", "Antas" },
                { "KO", "레벨" }, { "ZH-TW", "等級" }, { "JA", "レベル" }
            });

            AddTranslations("progress", new Dictionary<string, string>
            {
                { "EN", "Progress" }, { "ES", "Progreso" }, { "PT", "Progresso" }, { "FR", "Progrès" },
                { "DE", "Fortschritt" }, { "IT", "Progresso" }, { "PL", "Postęp" }, { "TR", "İlerleme" },
                { "TH", "ความคืบหน้า" }, { "VI", "Tiến độ" }, { "ID", "Kemajuan" }, { "TL", "Pag-unlad" },
                { "KO", "진행률" }, { "ZH-TW", "進度" }, { "JA", "進行状況" }
            });

            // Settings Categories
            AddTranslations("audio", new Dictionary<string, string>
            {
                { "EN", "Audio" }, { "ES", "Audio" }, { "PT", "Áudio" }, { "FR", "Audio" },
                { "DE", "Audio" }, { "IT", "Audio" }, { "PL", "Dźwięk" }, { "TR", "Ses" },
                { "TH", "เสียง" }, { "VI", "Âm thanh" }, { "ID", "Audio" }, { "TL", "Tunog" },
                { "KO", "오디오" }, { "ZH-TW", "音效" }, { "JA", "オーディオ" }
            });

            AddTranslations("graphics", new Dictionary<string, string>
            {
                { "EN", "Graphics" }, { "ES", "Gráficos" }, { "PT", "Gráficos" }, { "FR", "Graphiques" },
                { "DE", "Grafik" }, { "IT", "Grafica" }, { "PL", "Grafika" }, { "TR", "Grafik" },
                { "TH", "กราฟิก" }, { "VI", "Đồ họa" }, { "ID", "Grafis" }, { "TL", "Graphics" },
                { "KO", "그래픽" }, { "ZH-TW", "圖像" }, { "JA", "グラフィック" }
            });

            AddTranslations("controls", new Dictionary<string, string>
            {
                { "EN", "Controls" }, { "ES", "Controles" }, { "PT", "Controles" }, { "FR", "Contrôles" },
                { "DE", "Steuerung" }, { "IT", "Controlli" }, { "PL", "Sterowanie" }, { "TR", "Kontroller" },
                { "TH", "การควบคุม" }, { "VI", "Điều khiển" }, { "ID", "Kontrol" }, { "TL", "Mga Control" },
                { "KO", "조작법" }, { "ZH-TW", "控制" }, { "JA", "操作" }
            });

            AddTranslations("language", new Dictionary<string, string>
            {
                { "EN", "Language" }, { "ES", "Idioma" }, { "PT", "Idioma" }, { "FR", "Langue" },
                { "DE", "Sprache" }, { "IT", "Lingua" }, { "PL", "Język" }, { "TR", "Dil" },
                { "TH", "ภาษา" }, { "VI", "Ngôn ngữ" }, { "ID", "Bahasa" }, { "TL", "Wika" },
                { "KO", "언어" }, { "ZH-TW", "語言" }, { "JA", "言語" }
            });

            // Common Actions
            AddTranslations("save", new Dictionary<string, string>
            {
                { "EN", "Save" }, { "ES", "Guardar" }, { "PT", "Salvar" }, { "FR", "Sauvegarder" },
                { "DE", "Speichern" }, { "IT", "Salva" }, { "PL", "Zapisz" }, { "TR", "Kaydet" },
                { "TH", "บันทึก" }, { "VI", "Lưu" }, { "ID", "Simpan" }, { "TL", "I-save" },
                { "KO", "저장" }, { "ZH-TW", "儲存" }, { "JA", "保存" }
            });

            AddTranslations("load", new Dictionary<string, string>
            {
                { "EN", "Load" }, { "ES", "Cargar" }, { "PT", "Carregar" }, { "FR", "Charger" },
                { "DE", "Laden" }, { "IT", "Carica" }, { "PL", "Wczytaj" }, { "TR", "Yükle" },
                { "TH", "โหลด" }, { "VI", "Tải" }, { "ID", "Muat" }, { "TL", "I-load" },
                { "KO", "불러오기" }, { "ZH-TW", "載入" }, { "JA", "読み込み" }
            });

            AddTranslations("delete", new Dictionary<string, string>
            {
                { "EN", "Delete" }, { "ES", "Eliminar" }, { "PT", "Excluir" }, { "FR", "Supprimer" },
                { "DE", "Löschen" }, { "IT", "Elimina" }, { "PL", "Usuń" }, { "TR", "Sil" },
                { "TH", "ลบ" }, { "VI", "Xóa" }, { "ID", "Hapus" }, { "TL", "Burahin" },
                { "KO", "삭제" }, { "ZH-TW", "刪除" }, { "JA", "削除" }
            });

            AddTranslations("confirm", new Dictionary<string, string>
            {
                { "EN", "Confirm" }, { "ES", "Confirmar" }, { "PT", "Confirmar" }, { "FR", "Confirmer" },
                { "DE", "Bestätigen" }, { "IT", "Conferma" }, { "PL", "Potwierdź" }, { "TR", "Onayla" },
                { "TH", "ยืนยัน" }, { "VI", "Xác nhận" }, { "ID", "Konfirmasi" }, { "TL", "Kumpirmahin" },
                { "KO", "확인" }, { "ZH-TW", "確認" }, { "JA", "確認" }
            });

            AddTranslations("cancel", new Dictionary<string, string>
            {
                { "EN", "Cancel" }, { "ES", "Cancelar" }, { "PT", "Cancelar" }, { "FR", "Annuler" },
                { "DE", "Abbrechen" }, { "IT", "Annulla" }, { "PL", "Anuluj" }, { "TR", "İptal" },
                { "TH", "ยกเลิก" }, { "VI", "Hủy bỏ" }, { "ID", "Batal" }, { "TL", "Kanselahin" },
                { "KO", "취소" }, { "ZH-TW", "取消" }, { "JA", "キャンセル" }
            });

            // Volume Settings
            AddTranslations("master_volume", new Dictionary<string, string>
            {
                { "EN", "Master Volume" }, { "ES", "Volumen Principal" }, { "PT", "Volume Geral" }, { "FR", "Volume Principal" },
                { "DE", "Gesamtlautstärke" }, { "IT", "Volume Principale" }, { "PL", "Głośność Główna" }, { "TR", "Ana Ses" },
                { "TH", "ระดับเสียงหลัก" }, { "VI", "Âm lượng chính" }, { "ID", "Volume Utama" }, { "TL", "Pangunahing Volume" },
                { "KO", "마스터 볼륨" }, { "ZH-TW", "主音量" }, { "JA", "マスターボリューム" }
            });

            AddTranslations("music_volume", new Dictionary<string, string>
            {
                { "EN", "Music Volume" }, { "ES", "Volumen de Música" }, { "PT", "Volume da Música" }, { "FR", "Volume Musique" },
                { "DE", "Musiklautstärke" }, { "IT", "Volume Musica" }, { "PL", "Głośność Muzyki" }, { "TR", "Müzik Sesi" },
                { "TH", "ระดับเสียงเพลง" }, { "VI", "Âm lượng nhạc" }, { "ID", "Volume Musik" }, { "TL", "Volume ng Musika" },
                { "KO", "음악 볼륨" }, { "ZH-TW", "音樂音量" }, { "JA", "音楽ボリューム" }
            });

            AddTranslations("sfx_volume", new Dictionary<string, string>
            {
                { "EN", "SFX Volume" }, { "ES", "Volumen de Efectos" }, { "PT", "Volume dos Efeitos" }, { "FR", "Volume Effets" },
                { "DE", "Effektlautstärke" }, { "IT", "Volume Effetti" }, { "PL", "Głośność Efektów" }, { "TR", "Efekt Sesi" },
                { "TH", "ระดับเสียงเอฟเฟกต์" }, { "VI", "Âm lượng hiệu ứng" }, { "ID", "Volume SFX" }, { "TL", "Volume ng mga Tunog" },
                { "KO", "효과음 볼륨" }, { "ZH-TW", "音效音量" }, { "JA", "効果音ボリューム" }
            });

            // Quality Settings
            AddTranslations("quality", new Dictionary<string, string>
            {
                { "EN", "Quality" }, { "ES", "Calidad" }, { "PT", "Qualidade" }, { "FR", "Qualité" },
                { "DE", "Qualität" }, { "IT", "Qualità" }, { "PL", "Jakość" }, { "TR", "Kalite" },
                { "TH", "คุณภาพ" }, { "VI", "Chất lượng" }, { "ID", "Kualitas" }, { "TL", "Kalidad" },
                { "KO", "품질" }, { "ZH-TW", "品質" }, { "JA", "品質" }
            });

            AddTranslations("low", new Dictionary<string, string>
            {
                { "EN", "Low" }, { "ES", "Bajo" }, { "PT", "Baixo" }, { "FR", "Faible" },
                { "DE", "Niedrig" }, { "IT", "Basso" }, { "PL", "Niski" }, { "TR", "Düşük" },
                { "TH", "ต่ำ" }, { "VI", "Thấp" }, { "ID", "Rendah" }, { "TL", "Mababa" },
                { "KO", "낮음" }, { "ZH-TW", "低" }, { "JA", "低" }
            });

            AddTranslations("medium", new Dictionary<string, string>
            {
                { "EN", "Medium" }, { "ES", "Medio" }, { "PT", "Médio" }, { "FR", "Moyen" },
                { "DE", "Mittel" }, { "IT", "Medio" }, { "PL", "Średni" }, { "TR", "Orta" },
                { "TH", "กลาง" }, { "VI", "Trung bình" }, { "ID", "Sedang" }, { "TL", "Katamtaman" },
                { "KO", "보통" }, { "ZH-TW", "中" }, { "JA", "中" }
            });

            AddTranslations("high", new Dictionary<string, string>
            {
                { "EN", "High" }, { "ES", "Alto" }, { "PT", "Alto" }, { "FR", "Élevé" },
                { "DE", "Hoch" }, { "IT", "Alto" }, { "PL", "Wysoki" }, { "TR", "Yüksek" },
                { "TH", "สูง" }, { "VI", "Cao" }, { "ID", "Tinggi" }, { "TL", "Mataas" },
                { "KO", "높음" }, { "ZH-TW", "高" }, { "JA", "高" }
            });

            // Status Messages
            AddTranslations("loading", new Dictionary<string, string>
            {
                { "EN", "Loading..." }, { "ES", "Cargando..." }, { "PT", "Carregando..." }, { "FR", "Chargement..." },
                { "DE", "Laden..." }, { "IT", "Caricamento..." }, { "PL", "Ładowanie..." }, { "TR", "Yükleniyor..." },
                { "TH", "กำลังโหลด..." }, { "VI", "Đang tải..." }, { "ID", "Memuat..." }, { "TL", "Nilo-load..." },
                { "KO", "로딩 중..." }, { "ZH-TW", "載入中..." }, { "JA", "読み込み中..." }
            });

            AddTranslations("please_wait", new Dictionary<string, string>
            {
                { "EN", "Please wait..." }, { "ES", "Por favor espere..." }, { "PT", "Por favor aguarde..." }, { "FR", "Veuillez patienter..." },
                { "DE", "Bitte warten..." }, { "IT", "Attendere prego..." }, { "PL", "Proszę czekać..." }, { "TR", "Lütfen bekleyin..." },
                { "TH", "โปรดรอสักครู่..." }, { "VI", "Vui lòng chờ..." }, { "ID", "Mohon tunggu..." }, { "TL", "Maghintay po..." },
                { "KO", "잠시 기다려 주세요..." }, { "ZH-TW", "請稍等..." }, { "JA", "お待ちください..." }
            });

            AddTranslations("error", new Dictionary<string, string>
            {
                { "EN", "Error" }, { "ES", "Error" }, { "PT", "Erro" }, { "FR", "Erreur" },
                { "DE", "Fehler" }, { "IT", "Errore" }, { "PL", "Błąd" }, { "TR", "Hata" },
                { "TH", "ข้อผิดพลาด" }, { "VI", "Lỗi" }, { "ID", "Kesalahan" }, { "TL", "Mali" },
                { "KO", "오류" }, { "ZH-TW", "錯誤" }, { "JA", "エラー" }
            });

            AddTranslations("success", new Dictionary<string, string>
            {
                { "EN", "Success!" }, { "ES", "¡Éxito!" }, { "PT", "Sucesso!" }, { "FR", "Succès!" },
                { "DE", "Erfolg!" }, { "IT", "Successo!" }, { "PL", "Sukces!" }, { "TR", "Başarılı!" },
                { "TH", "สำเร็จ!" }, { "VI", "Thành công!" }, { "ID", "Berhasil!" }, { "TL", "Tagumpay!" },
                { "KO", "성공!" }, { "ZH-TW", "成功!" }, { "JA", "成功!" }
            });

            Debug.Log($"I18nTemplateManager: Initialized {translations.Count} template translations for {SupportedLanguages.Length} languages");
        }
        #endregion

        #region Utility Methods
        /// <summary>
        /// Get a formatted string with parameters
        /// </summary>
        public string GetTextFormatted(string key, params object[] args)
        {
            string text = GetText(key);
            try
            {
                return string.Format(text, args);
            }
            catch (System.Exception)
            {
                return text; // Return unformatted text if formatting fails
            }
        }

        /// <summary>
        /// Get the display name of a language in that language
        /// </summary>
        public static string GetLanguageDisplayName(SystemLanguage language)
        {
            switch (language)
            {
                case SystemLanguage.English: return "English";
                case SystemLanguage.Spanish: return "Español";
                case SystemLanguage.Portuguese: return "Português";
                case SystemLanguage.French: return "Français";
                case SystemLanguage.German: return "Deutsch";
                case SystemLanguage.Italian: return "Italiano";
                case SystemLanguage.Polish: return "Polski";
                case SystemLanguage.Turkish: return "Türkçe";
                case SystemLanguage.Thai: return "ไทย";
                case SystemLanguage.Vietnamese: return "Tiếng Việt";
                case SystemLanguage.Indonesian: return "Bahasa Indonesia";
                case SystemLanguage.Unknown: return "Filipino"; // Tagalog
                case SystemLanguage.Korean: return "한국어";
                case SystemLanguage.ChineseTraditional: return "繁體中文";
                case SystemLanguage.Japanese: return "日本語";
                default: return language.ToString();
            }
        }

        /// <summary>
        /// Debug method to dump all translations for a specific key
        /// </summary>
        public void DebugPrintTranslations(string key)
        {
            Debug.Log($"=== Translations for '{key}' ===");
            foreach (SystemLanguage lang in SupportedLanguages)
            {
                string translation = GetText(key, lang, "[NOT FOUND]");
                Debug.Log($"{GetLanguageCode(lang)} ({GetLanguageDisplayName(lang)}): {translation}");
            }
        }

        /// <summary>
        /// Get translation statistics
        /// </summary>
        public Dictionary<string, int> GetTranslationStats()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            
            foreach (SystemLanguage lang in SupportedLanguages)
            {
                string langCode = GetLanguageCode(lang);
                int count = 0;
                
                foreach (string fullKey in translations.Keys)
                {
                    if (fullKey.EndsWith("_" + langCode))
                        count++;
                }
                
                stats[langCode] = count;
            }
            
            return stats;
        }
        #endregion
    }
}