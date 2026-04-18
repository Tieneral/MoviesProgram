using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MoviesProgram
{
    public partial class Form1 : Form
    {
        public static string ConnectionString => $"Data Source={Path.Combine(AppContext.BaseDirectory, "..\\..\\..\\Films.db")};Version=3;";

        public class Movie
        {
            [Browsable(false)]
            public int Id { get; set; }
            [DisplayName("Название")]
            public string Name { get; set; }
            [DisplayName("Год")]
            public int Year { get; set; }
            [DisplayName("Автор")]
            public string Author { get; set; }
            [DisplayName("Режисер")]
            public string Director { get; set; }
        }

        private List<Movie> allMovies = new List<Movie>();
        private bool isEditMode = false;
        private int editingMovieId = -1;

        public Form1()
        {
            InitializeComponent();
            LoadMovies();
            FilterData();
        }

        private void LoadMovies()
        {
                allMovies.Clear();
                using var conn = new SQLiteConnection(ConnectionString);
                conn.Open();

                using var cmd = new SQLiteCommand("SELECT * FROM Films ORDER BY Year DESC", conn);
                using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                allMovies.Add(new Movie
                {
                    Id = reader.GetInt32(0),
                    Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Year = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    Author = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Director = reader.IsDBNull(4) ? "" : reader.GetString(4)
                });
            }
        }

        private bool AddMovie(Movie movie)
        {
            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using var cmd = new SQLiteCommand(
                "INSERT INTO Films (Name, Year, Author, Director) VALUES (@Name, @Year, @Author, @Director); SELECT last_insert_rowid();",
                conn);

            cmd.Parameters.AddWithValue("@Name", movie.Name ?? "");
            cmd.Parameters.AddWithValue("@Year", movie.Year);
            cmd.Parameters.AddWithValue("@Author", movie.Author ?? "");
            cmd.Parameters.AddWithValue("@Director", movie.Director ?? "");

            movie.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return true;
        }

        private bool UpdateMovie(Movie movie)
        {
            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using var cmd = new SQLiteCommand(
                "UPDATE Films SET Name=@Name, Year=@Year, Author=@Author, Director=@Director WHERE FilmID=@FilmID",
                conn);

            cmd.Parameters.AddWithValue("@FilmID", movie.Id);
            cmd.Parameters.AddWithValue("@Name", movie.Name ?? "");
            cmd.Parameters.AddWithValue("@Year", movie.Year);
            cmd.Parameters.AddWithValue("@Author", movie.Author ?? "");
            cmd.Parameters.AddWithValue("@Director", movie.Director ?? "");

            cmd.ExecuteNonQuery();
            return true;
        }

        private bool DeleteMovie(int id)
        {
            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using var cmd = new SQLiteCommand("DELETE FROM Films WHERE FilmID=@FilmID", conn);
            cmd.Parameters.AddWithValue("@FilmID", id);
            cmd.ExecuteNonQuery();
            return true;
        }

        private void FilterData()
        {
            string filter = txtSearch.Text.ToLower();

            var filteredMovies = allMovies.Where(movie =>
                string.IsNullOrEmpty(filter) ||
                movie.Name.ToLower().Contains(filter) ||
                movie.Year.ToString().Contains(filter) ||
                (movie.Author?.ToLower().Contains(filter) ?? false) ||
                (movie.Director?.ToLower().Contains(filter) ?? false)
            ).ToList();

            dgvMovies.DataSource = null;
            dgvMovies.DataSource = filteredMovies;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название фильма", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1800 || year > 2100)
            {
                MessageBox.Show("Год должен быть числом от 1800 до 2100", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return;
            }

            var movie = new Movie
            {
                Name = txtTitle.Text.Trim(),
                Year = year,
                Author = txtAuthor.Text?.Trim(),
                Director = txtDirector.Text?.Trim()
            };

            bool success = false;
            if (isEditMode && editingMovieId > 0)
            {
                movie.Id = editingMovieId;
                success = UpdateMovie(movie);
                if (success)
                {
                    var cached = allMovies.FirstOrDefault(m => m.Id == movie.Id);
                    if (cached != null)
                    {
                        cached.Name = movie.Name;
                        cached.Year = movie.Year;
                        cached.Author = movie.Author;
                        cached.Director = movie.Director;
                    }
                }
            }
            else
            {
                success = AddMovie(movie);
                if (success)
                {
                    allMovies.Add(movie);
                }
            }

            if (success)
            {
                ClearForm();
                FilterData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var movie = dgvMovies.SelectedRows[0].DataBoundItem as Movie;
            if (movie == null) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить этот фильм?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (DeleteMovie(movie.Id))
                {
                    allMovies.RemoveAll(m => m.Id == movie.Id);
                    FilterData();
                    if (isEditMode && editingMovieId == movie.Id)
                        ClearForm();
                }
            }
        }

        private void dgvMovies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var movie = dgvMovies.Rows[e.RowIndex].DataBoundItem as Movie;
            if (movie == null) return;

            txtTitle.Text = movie.Name;
            txtYear.Text = movie.Year.ToString();
            txtAuthor.Text = movie.Author;
            txtDirector.Text = movie.Director;

            isEditMode = true;
            editingMovieId = movie.Id;
            btnSave.Text = "Сохранить изменения";
        }

        private void ClearForm()
        {
            txtTitle.Clear();
            txtYear.Clear();
            txtAuthor.Clear();
            txtDirector.Clear();
            isEditMode = false;
            editingMovieId = -1;
            btnSave.Text = "Добавить";
            txtTitle.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}