using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using SubApp.Data;
using SubApp.Models;

namespace SubApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AppDbContext db = new AppDbContext();
        private User _selectedUser;
        private Plan _selectedPlan;
        private Subscription _selectedSubscription;
        private Account _currentAccount;

        public MainWindow()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadAllData();
        }
        public MainWindow(Account account)
        {
            InitializeComponent();

            _currentAccount = account;

            InitializeDatabase();

            LoadAllData();

            ConfigureAccess();
        }
        private void ConfigureAccess()
        {
            if (_currentAccount == null)
                return;

            if (_currentAccount.Role == "User")
            {
                tabUser.Visibility = Visibility.Collapsed;
                tabPlans.Visibility = Visibility.Collapsed;
            }
        }


        private void LoadAllData()
        {
            LoadUsers();
            LoadPlans();
            LoadSubscriptions();
            LoadComboBoxes();
            LoadStatistics();
        }


        private void InitializeDatabase()
        {
            db.Database.EnsureCreated();
        }

        private void LoadUsers()
        {
            db.Users.Load();
            dgUsers.ItemsSource = db.Users.Local.ToObservableCollection();
        }

        private void LoadPlans()
        {
            db.Plans.Load();
            dgPlans.ItemsSource = db.Plans.Local.ToObservableCollection();
        }

        private void LoadSubscriptions()
        {
            db.Subscriptions
                .Include(s => s.User)
                .Include(s => s.Plan)
                .Load();
            dgSubscriptions.ItemsSource = db.Subscriptions.Local.ToObservableCollection();
        }

        private void LoadComboBoxes()
        {
            try
            {
                cmbUser.ItemsSource = db.Users.Local.ToObservableCollection();
                cmbUser.SelectedValuePath = "ID_user";
                cmbUser.DisplayMemberPath = "full_name";

                cmbPlan.ItemsSource = db.Plans.Local.ToObservableCollection();
                cmbPlan.SelectedValuePath = "ID_Plan";
                cmbPlan.DisplayMemberPath = "name";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ComboBox: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                int userCount = db.Users.Count();
                txtUserStatus.Text = $"Всего пользователей: {userCount}";

                int planCount = db.Plans.Count();
                decimal avgPriceMonth = db.Plans.Any() ? db.Plans.Average(p => p.price_month) : 0;
                txtPlanStatus.Text = $"Всего тарифов: {planCount} | Средняя цена/мес: ${avgPriceMonth:F2}";

                int activeSubs = db.Subscriptions.Count(s => s.status == "Активна");
                int expiredSubs = db.Subscriptions.Count(s => s.status == "Просрочена");
                int trialSubs = db.Subscriptions.Count(s => s.status == "Триал");
                int cancelledSubs = db.Subscriptions.Count(s => s.status == "Отменена");

                txtSubStatus.Text = $"Активных: {activeSubs} | Просроченных: {expiredSubs} | Триал: {trialSubs} | Отменено: {cancelledSubs}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка статистики: {ex.Message}");
            }
        }

        private void ClearUserForm()
        {
            txtEmail.Text = "";
            txtFullName.Text = "";
            _selectedUser = null;
            dgUsers.SelectedItem = null;
        }

        private void ClearPlanForm()
        {
            txtPlanName.Text = "";
            txtPriceMonth.Text = "";
            txtPriceYear.Text = "";
            txtTrialDays.Text = "";
            _selectedPlan = null;
            dgPlans.SelectedItem = null;
        }

        private void ClearSubscriptionForm()
        {
            cmbUser.SelectedItem = null;
            cmbPlan.SelectedItem = null;
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            cmbStatus.SelectedIndex = -1;
            txtPaymentId.Text = "";
            _selectedSubscription = null;
            dgSubscriptions.SelectedItem = null;
        }

        private void RefreshAllData()
        {
            try
            {
                db.ChangeTracker.Clear();
                LoadAllData();
                ClearUserForm();
                ClearPlanForm();
                ClearSubscriptionForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Введите email пользователя!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Введите ФИО пользователя!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (db.Users.Any(u => u.mail == txtEmail.Text))
                {
                    MessageBox.Show("Пользователь с таким email уже существует!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var user = new User
                {
                    mail = txtEmail.Text,
                    full_name = txtFullName.Text,
                    registred = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                ClearUserForm();
                RefreshAllData();

                MessageBox.Show("Пользователь добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdateUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedUser == null)
                {
                    MessageBox.Show("Выберите пользователя для редактирования!");
                    return;
                }

                string email = txtEmail.Text.Trim();
                string fullName = txtFullName.Text.Trim();

                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Введите email!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show("Введите ФИО!");
                    return;
                }

                // Проверяем, есть ли другой пользователь с таким email
                bool emailExists = db.Users.Any(u =>
                    u.mail == email &&
                    u.ID_user != _selectedUser.ID_user);

                if (emailExists)
                {
                    MessageBox.Show("Пользователь с таким email уже существует!");
                    return;
                }

                // Получаем актуальную запись из БД
                var user = db.Users.FirstOrDefault(u =>
                    u.ID_user == _selectedUser.ID_user);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден!");
                    return;
                }

                user.mail = email;
                user.full_name = fullName;

                db.SaveChanges();

                LoadUsers();
                LoadStatistics();

                dgUsers.Items.Refresh();

                MessageBox.Show("Пользователь обновлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для удаления!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (db.Subscriptions.Any(s => s.ID_user == _selectedUser.ID_user))
            {
                MessageBox.Show($"Нельзя удалить пользователя '{_selectedUser.full_name}'! \n\nУ него есть активные подписки!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{_selectedUser.full_name}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                db.Users.Remove(_selectedUser);
                db.SaveChanges();
                ClearUserForm();
                RefreshAllData();

                MessageBox.Show("Пользователь удален!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnClearUser_Click(object sender, RoutedEventArgs e)
        {
            ClearUserForm();
        }

        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selected)
            {
                _selectedUser = selected;
                txtEmail.Text = selected.mail;
                txtFullName.Text = selected.full_name;
            }
        }

        // === CRUD ДЛЯ ПЛАНОВ ===
        private void btnAddPlan_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPlanName.Text))
                {
                    MessageBox.Show("Введите название тарифа!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPriceMonth.Text, out decimal priceMonth))
                {
                    MessageBox.Show("Введите корректную цену за месяц!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPriceYear.Text, out decimal priceYear))
                {
                    MessageBox.Show("Введите корректную цену за год!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(txtTrialDays.Text, out int trialDays))
                {
                    MessageBox.Show("Введите корректное количество дней триала!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var plan = new Plan
                {
                    name = txtPlanName.Text,
                    price_month = priceMonth,
                    price_year = priceYear,
                    trial_days = trialDays
                };

                db.Plans.Add(plan);
                db.SaveChanges();

                ClearPlanForm();
                RefreshAllData();

                MessageBox.Show("Тариф добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdatePlan_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedPlan == null)
                {
                    MessageBox.Show("Выберите тариф для редактирования!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPlanName.Text))
                {
                    MessageBox.Show("Введите название тарифа!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _selectedPlan.name = txtPlanName.Text;
                _selectedPlan.price_month = decimal.Parse(txtPriceMonth.Text);
                _selectedPlan.price_year = decimal.Parse(txtPriceYear.Text);
                _selectedPlan.trial_days = int.Parse(txtTrialDays.Text);

                db.SaveChanges();
                ClearPlanForm();
                RefreshAllData();

                MessageBox.Show("Тариф обновлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeletePlan_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPlan == null)
            {
                MessageBox.Show("Выберите тариф для удаления!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (db.Subscriptions.Any(s => s.ID_plan == _selectedPlan.ID_Plan))
            {
                MessageBox.Show($"Нельзя удалить тариф '{_selectedPlan.name}'! \n\nНа него есть активные подписки!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить тариф '{_selectedPlan.name}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                db.Plans.Remove(_selectedPlan);
                db.SaveChanges();
                ClearPlanForm();
                RefreshAllData();

                MessageBox.Show("Тариф удален!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnClearPlan_Click(object sender, RoutedEventArgs e)
        {
            ClearPlanForm();
        }

        private void dgPlans_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPlans.SelectedItem is Plan selected)
            {
                _selectedPlan = selected;
                txtPlanName.Text = selected.name;
                txtPriceMonth.Text = selected.price_month.ToString();
                txtPriceYear.Text = selected.price_year.ToString();
                txtTrialDays.Text = selected.trial_days.ToString();
            }
        }

        // === CRUD ДЛЯ ПОДПИСОК ===
        private void btnAddSubscription_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbUser.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cmbPlan.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тариф!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpStartDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату начала!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpEndDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату окончания!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var statusCombo = cmbStatus.SelectedItem as ComboBoxItem;
                string status = statusCombo?.Content.ToString() ?? "Активна";

                int paymentId = 0;
                if (!string.IsNullOrWhiteSpace(txtPaymentId.Text))
                {
                    int.TryParse(txtPaymentId.Text, out paymentId);
                }

                var subscription = new Subscription
                {
                    ID_user = (int)cmbUser.SelectedValue,
                    ID_plan = (int)cmbPlan.SelectedValue,  
                    start_date = dpStartDate.SelectedDate.Value,
                    end_date = dpEndDate.SelectedDate.Value,
                    status = status,
                    ID_payment = paymentId
                };

                db.Subscriptions.Add(subscription);
                db.SaveChanges();

                ClearSubscriptionForm();
                RefreshAllData();

                MessageBox.Show("Подписка добавлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdateSubscription_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedSubscription == null)
                {
                    MessageBox.Show("Выберите подписку для редактирования!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var statusCombo = cmbStatus.SelectedItem as ComboBoxItem;
                string status = statusCombo?.Content.ToString() ?? "Активна";

                int paymentId = 0;
                if (!string.IsNullOrWhiteSpace(txtPaymentId.Text))
                {
                    int.TryParse(txtPaymentId.Text, out paymentId);
                }

                _selectedSubscription.ID_user = (int)cmbUser.SelectedValue;
                _selectedSubscription.ID_plan = (int)cmbPlan.SelectedValue;  // ВНИМАНИЕ: ID_plan с маленькой буквы!
                _selectedSubscription.start_date = dpStartDate.SelectedDate.Value;
                _selectedSubscription.end_date = dpEndDate.SelectedDate.Value;
                _selectedSubscription.status = status;
                _selectedSubscription.ID_payment = paymentId;

                db.SaveChanges();
                ClearSubscriptionForm();
                RefreshAllData();

                MessageBox.Show("Подписка обновлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

       

        private void btnClearSubscription_Click(object sender, RoutedEventArgs e)
        {
            ClearSubscriptionForm();
        }

        private void dgSubscriptions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSubscriptions.SelectedItem is Subscription selected)
            {
                _selectedSubscription = selected;

                cmbUser.SelectedValue = selected.ID_user;
                cmbPlan.SelectedValue = selected.ID_plan;  
                dpStartDate.SelectedDate = selected.start_date;
                dpEndDate.SelectedDate = selected.end_date;

                foreach (ComboBoxItem item in cmbStatus.Items)
                {
                    if (item.Content.ToString() == selected.status)
                    {
                        cmbStatus.SelectedItem = item;
                        break;
                    }
                }

                txtPaymentId.Text = selected.ID_payment.ToString();
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadComboBoxes();
            LoadStatistics();
        }

        private void btnCancelSubscription_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSubscription.status == "Отменена")
            {
                MessageBox.Show(
                    "Нельзя изменить отменённую подписку!",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
            try
            {
                if (_selectedSubscription == null)
                {
                    MessageBox.Show(
                        "Выберите подписку!",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (_selectedSubscription.status == "Отменена")
                {
                    MessageBox.Show(
                        "Подписка уже отменена!",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    return;
                }

                var result = MessageBox.Show(
                    $"Отменить подписку пользователя '{_selectedSubscription.User?.full_name}'?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _selectedSubscription.status = "Отменена";

                    db.SaveChanges();

                    RefreshAllData();

                    MessageBox.Show(
                        "Подписка успешно отменена!",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка отмены подписки: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}