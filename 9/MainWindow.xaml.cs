using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CharacterCreator
{
    public partial class MainWindow : Window
    {
        private int maxSkillPoints = 10;
        private Dictionary<CheckBox, int> skillCosts = new Dictionary<CheckBox, int>();

        private static readonly Dictionary<string, string[]> classAllowedSkills = new()
        {
            { "Воин",   new[] { "SmithingCheck", "StealthCheck" } },
            { "Маг",    new[] { "AlchemyCheck", "PotionCheck" } },
            { "Лучник", new[] { "PotionCheck", "StealthCheck" } },
            { "Вор",    new[] { "AlchemyCheck", "LockpickCheck", "StealthCheck" } }
        };

        private static readonly Dictionary<string, (string color, string icon, string label)> classThemes = new()
        {
            { "Воин",   ("#B71C1C", "⚔", "Воин") },
            { "Маг",    ("#4A148C", "🔮", "Маг") },
            { "Лучник", ("#1B5E20", "🏹", "Лучник") },
            { "Вор",    ("#212121", "🗡", "Вор") }
        };

        public MainWindow()
        {
            InitializeComponent();
            InitializeSkillCosts();
            UpdateSkillAvailability();
            UpdatePointsDisplay();
        }

        private void InitializeSkillCosts()
        {
            skillCosts[SmithingCheck] = 3;
            skillCosts[AlchemyCheck] = 4;
            skillCosts[PotionCheck] = 4;
            skillCosts[LockpickCheck] = 2;
            skillCosts[StealthCheck] = 3;
        }

        private string GetSelectedClass()
        {
            if (WarriorRadio.IsChecked == true) return "Воин";
            if (MageRadio.IsChecked == true) return "Маг";
            if (ArcherRadio.IsChecked == true) return "Лучник";
            if (RogueRadio.IsChecked == true) return "Вор";
            return "Не выбран";
        }

        private List<string> GetSelectedSkills()
        {
            var skills = new List<string>();
            if (SmithingCheck.IsChecked == true) skills.Add("Кузнечное дело");
            if (AlchemyCheck.IsChecked == true) skills.Add("Алхимия");
            if (PotionCheck.IsChecked == true) skills.Add("Зельеварение");
            if (LockpickCheck.IsChecked == true) skills.Add("Взлом замков");
            if (StealthCheck.IsChecked == true) skills.Add("Скрытность");
            return skills;
        }

        private int GetTotalCost()
        {
            return skillCosts.Where(kvp => kvp.Key.IsChecked == true).Sum(kvp => kvp.Value);
        }

        private void UpdatePointsDisplay()
        {
            int used = GetTotalCost();
            PointsTextBlock.Text = $"Очки: {used} / {maxSkillPoints}";
            PointsTextBlock.Foreground = used > maxSkillPoints
                ? new SolidColorBrush(Colors.Red)
                : new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50));
        }

        private void UpdateSkillAvailability()
        {
            string currentClass = GetSelectedClass();
            string[] allowed = classAllowedSkills.ContainsKey(currentClass)
                ? classAllowedSkills[currentClass]
                : new string[0];

            foreach (var kvp in skillCosts)
            {
                CheckBox check = kvp.Key;
                bool isAllowed = allowed.Contains(check.Name);
                check.IsEnabled = isAllowed;
                if (!isAllowed)
                    check.IsChecked = false;
            }
        }

        private void UpdateClassTheme()
        {
            string currentClass = GetSelectedClass();
            if (!classThemes.ContainsKey(currentClass)) return;

            var (colorHex, icon, label) = classThemes[currentClass];
            var color = (Color)ColorConverter.ConvertFromString(colorHex);
            ClassBanner.Background = new SolidColorBrush(color);
            ClassBannerText.Text = $"{icon}  {label}";
        }

        private void ClassRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (!IsInitialized) return;
            UpdateSkillAvailability();
            UpdatePointsDisplay();
            UpdateClassTheme();
        }

        private void Skill_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsInitialized) return;

            int used = GetTotalCost();
            if (used > maxSkillPoints)
            {
                ((CheckBox)sender).IsChecked = false;
                MessageBox.Show($"Превышен лимит очков навыков! (макс. {maxSkillPoints})",
                    "Лимит очков", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UpdatePointsDisplay();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя персонажа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string characterClass = GetSelectedClass();
            List<string> skills = GetSelectedSkills();
            int totalCost = GetTotalCost();

            string result = "=== Персонаж создан ===\n\n";
            result += $"Имя:    {name}\n";
            result += $"Класс:  {characterClass}\n";
            result += $"Очки навыков: {totalCost} / {maxSkillPoints}\n\n";

            if (skills.Count > 0)
            {
                result += "Навыки:\n";
                foreach (string skill in skills)
                    result += $"  • {skill}\n";
            }
            else
            {
                result += "Навыки: не выбраны\n";
            }

            ResultTextBlock.Text = result;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = string.Empty;
            WarriorRadio.IsChecked = true;
            SmithingCheck.IsChecked = false;
            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;
            ResultTextBlock.Text = string.Empty;
            UpdateSkillAvailability();
            UpdatePointsDisplay();
            UpdateClassTheme();
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            var random = new Random();

            string[] names = { "Артур", "Мерлин", "Леголас", "Арагорн", "Гэндальф", "Торин", "Боромир", "Фарамир" };
            NameTextBox.Text = names[random.Next(names.Length)];

            RadioButton[] classRadios = { WarriorRadio, MageRadio, ArcherRadio, RogueRadio };
            classRadios[random.Next(classRadios.Length)].IsChecked = true;

            UpdateSkillAvailability();

            var availableSkills = skillCosts.Keys.Where(c => c.IsEnabled).ToArray();
            foreach (var check in availableSkills)
                check.IsChecked = false;

            int maxCount = Math.Min(availableSkills.Length, random.Next(1, availableSkills.Length + 1));
            var shuffled = availableSkills.OrderBy(_ => random.Next()).ToArray();

            int usedPoints = 0;
            foreach (var check in shuffled)
            {
                int cost = skillCosts[check];
                if (usedPoints + cost <= maxSkillPoints)
                {
                    check.IsChecked = true;
                    usedPoints += cost;
                }
            }

            UpdatePointsDisplay();
        }
    }
}
