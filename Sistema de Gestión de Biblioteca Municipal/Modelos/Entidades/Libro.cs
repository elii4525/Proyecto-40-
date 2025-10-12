    using Modelos.ConexionDB;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace Modelos.Entidades
    {
        public class Libro
        {
            private int idLibro;
            private string titulo;
            private string isbn;
            private int paginas;
            private DateTime fechaPublicacion;
            private int idAutor;
            private int idEditorial;
            private int stock;
            private int idCategoria;

            public int IdLibro { get => idLibro; set => idLibro = value; }
            public string Titulo { get => titulo; set => titulo = value; }
            public string Isbn { get => isbn; set => isbn = value; }
            public int Paginas { get => paginas; set => paginas = value; }
            public DateTime FechaPublicacion { get => fechaPublicacion; set => fechaPublicacion = value; }
            public int IdAutor { get => idAutor; set => idAutor = value; }
            public int IdEditorial { get => idEditorial; set => idEditorial = value; }
            public int Stock { get => stock; set => stock = value; }
            public int IdCategoria { get => idCategoria; set => idCategoria = value; }

            public static DataTable CargarLibros()
            {
                SqlConnection con = Conexion.Conectar();
                string comando = @"SELECT 
                    l.idLibro AS Código,
                    l.isbn AS ISBN,
                    l.titulo AS Título,
                    l.paginas AS [Número de Páginas],
                    l.stock AS Stock,
                    l.fechaPublicacion AS [Fecha de Publicación],
                    e.nombre AS Editorial,
                    a.nombre + ' ' + a.apellido AS Autor,
                    c.nombreCategoria AS Categoría
                FROM Libro l
                INNER JOIN Editorial e ON e.idEditorial = l.id_editorial
                INNER JOIN Autor a ON a.idAutor = l.id_autor
                INNER JOIN Categoria c ON c.idCategoria = l.id_categoria";
                SqlDataAdapter add = new SqlDataAdapter(comando, con);
                DataTable dt = new DataTable();
                add.Fill(dt);
                return dt;
            }

        public static DataTable BuscarLibro(string titulo)
        {
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    string query = @"SELECT 
                    l.idLibro AS Código,
                    l.isbn AS ISBN,
                    l.titulo AS Título,
                    l.paginas AS [Número de Páginas],
                    l.stock AS Stock,
                    l.fechaPublicacion AS [Fecha de Publicación],
                    e.nombre AS Editorial,
                    a.nombre + ' ' + a.apellido AS Autor,
                    c.nombreCategoria AS Categoría
                FROM Libro l
                INNER JOIN Editorial e ON e.idEditorial = l.id_editorial
                INNER JOIN Autor a ON a.idAutor = l.id_autor
                INNER JOIN Categoria c ON c.idCategoria = l.id_categoria
                             WHERE l.titulo LIKE '%' + @titulo + '%'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@titulo", titulo.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar libro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public bool EliminarLibro(int idLibro)
        {
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    string query = @"
                DELETE FROM LibroCategoria WHERE id_libro = @id;
                DELETE FROM DetallePrestamo WHERE id_libro = @id;
                DELETE FROM Libro WHERE idLibro = @id;
            ";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", idLibro);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el libro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool ActualizarStock(int idLibro, int nuevoStock)
        {
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    string query = "UPDATE Libro SET stock = @stock WHERE idLibro = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@stock", nuevoStock);
                    cmd.Parameters.AddWithValue("@id", idLibro);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el stock: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }





        public bool InsertarLibro()
            {
                try
                {
                    SqlConnection con = Conexion.Conectar();
                    string comando = @"INSERT INTO Libro 
                       (titulo, isbn, paginas, fechaPublicacion, stock, id_autor, id_editorial, id_categoria)
                       VALUES (@titulo, @isbn, @paginas, @fechaPublicacion, @stock, @id_autor, @id_editorial, @id_categoria)";
                    SqlCommand cmd = new SqlCommand(comando, con);
                    cmd.Parameters.AddWithValue("@isbn", Isbn);
                    cmd.Parameters.AddWithValue("@titulo", Titulo);
                    cmd.Parameters.AddWithValue("@paginas", Paginas);
                    cmd.Parameters.AddWithValue("@stock", Stock);
                    cmd.Parameters.AddWithValue("@fechaPublicacion", FechaPublicacion);
                    cmd.Parameters.AddWithValue("@id_editorial", IdEditorial);
                    cmd.Parameters.AddWithValue("@id_autor", IdAutor);
                    cmd.Parameters.AddWithValue("@id_categoria", IdCategoria);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
            
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar libro: " + ex.Message);
                    return false;
                }

                
            }

       

        
        }
    }
