using System.Collections.ObjectModel;
using System.Windows.Input;
using PhoneBook.Models;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// Главная ViewModel приложения.
    /// Содержит коллекцию контактов, поля ввода и команды.
    /// </summary>
    public class MainViewModel : ObservableObject
    {
        // Коллекция с автоматическим уведомлением UI об изменениях
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        // Команды
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            // Инициализация команды добавления (без параметра)
            AddCommand = new RelayCommand(AddContact, CanAddContact);

            // Инициализация команды удаления (с параметром)
            DeleteCommand = new RelayCommand<Contact?>(DeleteContact, CanDeleteContact);
        }

        /// <summary>
        /// Добавление нового контакта.
        /// </summary>
        private void AddContact()
        {
            try
            {
                var newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);

                // Очистка полей ввода после успешного добавления
                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException ex)
            {
                // В реальном приложении здесь можно показать сообщение через DialogService
                System.Windows.MessageBox.Show(ex.Message, "Ошибка валидации",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Проверка возможности добавления контакта.
        /// </summary>
        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        /// <summary>
        /// Удаление выбранного контакта.
        /// </summary>
        private void DeleteContact(Contact? contact)
        {
            if (contact != null && Contacts.Contains(contact))
            {
                Contacts.Remove(contact);
            }
        }

        /// <summary>
        /// Проверка возможности удаления (выбран ли контакт).
        /// </summary>
        private bool CanDeleteContact(Contact? contact)
        {
            return contact != null;
        }
    }
}