using System;
using System.Windows.Forms;

namespace BookLibrary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Создаем объект myBook и устанавливаем его поля
            Book myBook = new Book();
            myBook.title = "Война и мир";
            myBook.author = "Лев Толстой";
            myBook.year = 1869;

            // Создаем объект unknownBook с полями по умолчанию
            Book unknownBook = new Book();

            // Отображаем информацию о книгах в текстовых полях
            txtMyBookInfo.Text = myBook.GetInfo();
            txtUnknownBookInfo.Text = unknownBook.GetInfo();

            // Дополнительно выводим информацию в консоль (для отладки)
            System.Diagnostics.Debug.WriteLine(myBook.GetInfo());
            System.Diagnostics.Debug.WriteLine(unknownBook.GetInfo());
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            // Создаем новую книгу с пользовательскими данными
            Book userBook = new Book();

            if (!string.IsNullOrWhiteSpace(txtTitle.Text))
                userBook.title = txtTitle.Text;

            if (!string.IsNullOrWhiteSpace(txtAuthor.Text))
                userBook.author = txtAuthor.Text;

            if (int.TryParse(txtYear.Text, out int year))
                userBook.year = year;

            // Показываем информацию о созданной книге
            MessageBox.Show(userBook.GetInfo(), "Информация о книге");

            // Обновляем информацию в списке
            UpdateBooksList(userBook);
        }

        private void UpdateBooksList(Book book)
        {
            // Добавляем информацию о книге в список
            listBoxBooks.Items.Add(book.GetInfo());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Очищаем поля ввода
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
        }
    }
}