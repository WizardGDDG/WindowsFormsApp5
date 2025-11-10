using LibraryApp.Services;
using System;
using System.Security.Policy;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class MainForm : Form
    {
        private BookService _bookService;
        private AuthorService _authorService;
        private PublisherService _publisherService;

        public MainForm()
        {
            InitializeComponent();
            _bookService = new BookService();
            _authorService = new AuthorService();
            _publisherService = new PublisherService();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadAuthors();
            LoadPublishers();
        }

        private void LoadBooks()
        {
            dataGridViewBooks.DataSource = _bookService.GetAllBooks();
            dataGridViewBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadAuthors()
        {
            dataGridViewAuthors.DataSource = _authorService.GetAllAuthors();
            dataGridViewAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadPublishers()
        {
            dataGridViewPublishers.DataSource = _publisherService.GetAllPublishers();
            dataGridViewPublishers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Кнопки для Books
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            var form = new BookForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void btnEditBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow?.DataBoundItem is Book book)
            {
                var form = new BookForm(book);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadBooks();
                }
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow?.DataBoundItem is Book book)
            {
                var result = MessageBox.Show("Удалить эту книгу?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _bookService.DeleteBook(book.BookId);
                    LoadBooks();
                }
            }
        }

        // Кнопки для Authors
        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            var form = new AuthorForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadAuthors();
            }
        }

        private void btnEditAuthor_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.CurrentRow?.DataBoundItem is Author author)
            {
                var form = new AuthorForm(author);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAuthors();
                }
            }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.CurrentRow?.DataBoundItem is Author author)
            {
                var result = MessageBox.Show("Удалить этого автора?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _authorService.DeleteAuthor(author.AuthorId);
                    LoadAuthors();
                }
            }
        }

        // Кнопки для Publishers
        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            var form = new PublisherForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPublishers();
            }
        }

        private void btnEditPublisher_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Publisher publisher)
            {
                var form = new PublisherForm(publisher);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPublishers();
                }
            }
        }

        private void btnDeletePublisher_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Publisher publisher)
            {
                var result = MessageBox.Show("Удалить этого издателя?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _publisherService.DeletePublisher(publisher.PublisherId);
                    LoadPublishers();
                }
            }
        }
    }
}