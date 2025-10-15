namespace Proyecto2GUIArchivos;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private UserSystem userSystem;
    private FatSystem fatSystem;
    private TextBox txtOutput;

    public Form1()
    {
        InitializeComponent();
        InitializeSystems();
        CreateGUI();
    }

    private void InitializeSystems()
    {
        userSystem = new UserSystem();
        fatSystem = new FatSystem(userSystem);
    }

    private void CreateGUI()
    {
        this.Size = new Size(800, 600);
        this.Text = "Sistema de Archivos FAT32";
        this.StartPosition = FormStartPosition.CenterScreen;
        CreateControls();
    }

    private void CreateControls()
    {
        // Panel para botones
        var panelButtons = new Panel();
        panelButtons.Dock = DockStyle.Left;
        panelButtons.Width = 200;
        panelButtons.BackColor = Color.LightGray;
        
        // Área de texto para salida
        txtOutput = new TextBox();
        txtOutput.Multiline = true;
        txtOutput.ScrollBars = ScrollBars.Vertical;
        txtOutput.Dock = DockStyle.Fill;
        txtOutput.ReadOnly = true;
        txtOutput.BackColor = Color.White;
        txtOutput.Font = new Font("Consolas", 10);

        // Crear botones esenciales
        CreateEssentialButtons(panelButtons);

        this.Controls.Add(txtOutput);
        this.Controls.Add(panelButtons);
        RedirectConsoleOutput();
    }

    private void CreateEssentialButtons(Panel panel)
    {
        var buttons = new[]
        {
            new { Text = "📄 Crear Archivo", Handler = new EventHandler(BtnCrearArchivo_Click) },
            new { Text = "🔓 Abrir Archivo", Handler = new EventHandler(BtnAbrirArchivo_Click) },
            new { Text = "✏️ Modificar Archivo", Handler = new EventHandler(BtnModificarArchivo_Click) },
            new { Text = "🗑️ Eliminar Archivo", Handler = new EventHandler(BtnEliminarArchivo_Click) },
            new { Text = "🔄 Recuperar", Handler = new EventHandler(BtnRecuperarArchivo_Click) },
            new { Text = "📋 Listar Archivos", Handler = new EventHandler(BtnListarArchivos_Click) },
            new { Text = "🗂️ Papelera", Handler = new EventHandler(BtnListarPapelera_Click) },
            new { Text = "🔑 Asignar Permiso", Handler = new EventHandler(BtnAsignarPermiso_Click) },
            new { Text = "🚫 Revocar Permiso", Handler = new EventHandler(BtnRevocarPermiso_Click) },
            new { Text = "👁️ Ver Permisos", Handler = new EventHandler(BtnVerPermisos_Click) },
            new { Text = "🚪 Login/Registro", Handler = new EventHandler(BtnLogin_Click) },
            new { Text = "🧹 Limpiar", Handler = new EventHandler(BtnLimpiar_Click) }
        };

        int y = 10;
        foreach (var buttonInfo in buttons)
        {
            var button = new Button();
            button.Text = buttonInfo.Text;
            button.Location = new Point(10, y);
            button.Size = new Size(180, 35);
            button.Font = new Font("Arial", 9);
            button.Click += buttonInfo.Handler;
            panel.Controls.Add(button);
            y += 40;
        }
    }

    private void RedirectConsoleOutput()
    {
        var writer = new TextBoxStreamWriter(txtOutput);
        Console.SetOut(writer);
    }

    private void BtnCrearArchivo_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Crear Archivo", "Nombre del archivo:", (nombre) =>
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                ShowMultiLineInputDialog("Contenido del archivo:", (contenido) =>
                {
                    if (contenido.Length > 20)
                    {
                        MessageBox.Show("Error, el archvio no puede tener mas de 20 caracteres", "Error");
                    }
                    else
                    {
                        fatSystem.CreateFile(nombre, contenido);
                    }     
                });
            }
        });
    }

    private void BtnAbrirArchivo_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Abrir Archivo", "Nombre del archivo:", (nombre) =>
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                fatSystem.OpenFile(nombre);
            }
        });
    }

    private void BtnModificarArchivo_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Modificar Archivo", "Nombre del archivo:", (nombre) =>
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                ShowMultiLineInputDialog("Nuevo contenido:", (contenido) =>
                {
                    fatSystem.ModifyFile(nombre, contenido);
                });
            }
        });
    }

    private void BtnEliminarArchivo_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Eliminar Archivo", "Nombre del archivo:", (nombre) =>
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                fatSystem.DeleteFile(nombre);
            }
        });
    }

    private void BtnRecuperarArchivo_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Recuperar Archivo", "Nombre del archivo:", (nombre) =>
        {
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                fatSystem.RecoverFile(nombre);
            }
        });
    }

    private void BtnListarArchivos_Click(object sender, EventArgs e)
    {
        fatSystem.ListFiles();
    }

    private void BtnListarPapelera_Click(object sender, EventArgs e)
    {
        fatSystem.ListRecycleBin();
    }

    private void BtnAsignarPermiso_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Asignar Permiso", "Archivo:", (archivo) =>
        {
            if (!string.IsNullOrWhiteSpace(archivo))
            {
                ShowInputDialog("Asignar Permiso", "Usuario:", (usuario) =>
                {
                    if (!string.IsNullOrWhiteSpace(usuario))
                    {
                        ShowOptionDialog("Tipo de permiso:", new[] { "Lectura (read)", "Escritura (write)" }, (opcion) =>
                        {
                            string permiso = opcion == 0 ? "read" : "write";
                            fatSystem.AssignPermission(archivo, usuario, permiso);
                        });
                    }
                });
            }
        });
    }

    private void BtnRevocarPermiso_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Revocar Permiso", "Archivo:", (archivo) =>
        {
            if (!string.IsNullOrWhiteSpace(archivo))
            {
                ShowInputDialog("Revocar Permiso", "Usuario:", (usuario) =>
                {
                    if (!string.IsNullOrWhiteSpace(usuario))
                    {
                        ShowOptionDialog("Permiso a revocar:", new[] { "Lectura (read)", "Escritura (write)" }, (opcion) =>
                        {
                            string permiso = opcion == 0 ? "read" : "write";
                            fatSystem.RevokePermission(archivo, usuario, permiso);
                        });
                    }
                });
            }
        });
    }

    private void BtnVerPermisos_Click(object sender, EventArgs e)
    {
        ShowInputDialog("Ver Permisos", "Archivo:", (archivo) =>
        {
            if (!string.IsNullOrWhiteSpace(archivo))
            {
                fatSystem.ShowFilePermissions(archivo);
            }
        });
    }

    private void BtnLogin_Click(object sender, EventArgs e)
    {
        ShowLoginDialog();
    }

    private void BtnLimpiar_Click(object sender, EventArgs e)
    {
        txtOutput.Clear();
    }

    // Métodos auxiliares para diálogos (se mantienen igual)
    private void ShowInputDialog(string title, string prompt, Action<string> callback)
    {
        using (var dialog = new Form())
        {
            dialog.Text = title;
            dialog.Size = new Size(300, 150);
            dialog.StartPosition = FormStartPosition.CenterParent;

            var label = new Label() { Text = prompt, Location = new Point(10, 10), Width = 260 };
            var textBox = new TextBox() { Location = new Point(10, 40), Width = 260 };
            var button = new Button() { Text = "Aceptar", Location = new Point(100, 70) };

            button.Click += (s, e) => { dialog.DialogResult = DialogResult.OK; };
            textBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) dialog.DialogResult = DialogResult.OK; };

            dialog.Controls.AddRange(new Control[] { label, textBox, button });
            dialog.AcceptButton = button;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                callback(textBox.Text);
            }
        }
    }

    private void ShowMultiLineInputDialog(string prompt, Action<string> callback)
    {
        using (var dialog = new Form())
        {
            dialog.Text = "Ingresar Contenido";
            dialog.Size = new Size(400, 300);
            dialog.StartPosition = FormStartPosition.CenterParent;

            var label = new Label() { Text = prompt, Location = new Point(10, 10), Width = 360 };
            var textBox = new TextBox() { 
                Location = new Point(10, 40), 
                Width = 360, 
                Height = 150, 
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            var button = new Button() { Text = "Aceptar", Location = new Point(150, 200) };

            button.Click += (s, e) => { dialog.DialogResult = DialogResult.OK; };

            dialog.Controls.AddRange(new Control[] { label, textBox, button });
            dialog.AcceptButton = button;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                callback(textBox.Text);
            }
        }
    }

    private void ShowOptionDialog(string prompt, string[] options, Action<int> callback)
    {
        using (var dialog = new Form())
        {
            dialog.Text = "Seleccionar Opción";
            dialog.Size = new Size(300, 200);
            dialog.StartPosition = FormStartPosition.CenterParent;

            var label = new Label() { Text = prompt, Location = new Point(10, 10), Width = 260 };
            var comboBox = new ComboBox() { Location = new Point(10, 40), Width = 260 };
            comboBox.Items.AddRange(options);
            comboBox.SelectedIndex = 0;

            var button = new Button() { Text = "Aceptar", Location = new Point(100, 80) };
            button.Click += (s, e) => { dialog.DialogResult = DialogResult.OK; };

            dialog.Controls.AddRange(new Control[] { label, comboBox, button });
            dialog.AcceptButton = button;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                callback(comboBox.SelectedIndex);
            }
        }
    }

    private void ShowLoginDialog()
    {
        using (var dialog = new Form())
        {
            dialog.Text = "Iniciar Sesión / Registro";
            dialog.Size = new Size(300, 200);
            dialog.StartPosition = FormStartPosition.CenterParent;

            var lblUser = new Label() { Text = "Usuario:", Location = new Point(10, 20), Width = 100 };
            var txtUser = new TextBox() { Location = new Point(120, 20), Width = 150 };

            var lblPass = new Label() { Text = "Contraseña:", Location = new Point(10, 60), Width = 100 };
            var txtPass = new TextBox() { Location = new Point(120, 60), Width = 150, UseSystemPasswordChar = true };

            var btnLogin = new Button() { Text = "Login", Location = new Point(80, 100), Width = 60 };
            var btnRegister = new Button() { Text = "Registrar", Location = new Point(160, 100), Width = 60 };

            btnLogin.Click += (s, e) => 
            {
                if (userSystem.Login(txtUser.Text, txtPass.Text))
                {
                    MessageBox.Show($"Bienvenido {txtUser.Text}!", "Login Exitoso");
                    dialog.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Credenciales incorrectas", "Error");
                }
            };

            btnRegister.Click += (s, e) => 
            {
                if (!string.IsNullOrWhiteSpace(txtUser.Text) && (txtUser.Text.Length < 8) && !string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    userSystem.RegisterUser(txtUser.Text, txtPass.Text);
                    MessageBox.Show("Usuario registrado exitosamente", "Registro");
                }
            };

            dialog.Controls.AddRange(new Control[] { lblUser, txtUser, lblPass, txtPass, btnLogin, btnRegister });
            dialog.AcceptButton = btnLogin;

            dialog.ShowDialog();
        }
    }
}

// Clase para redirigir la salida de consola (se mantiene igual)
public class TextBoxStreamWriter : TextWriter
{
    private TextBox _output;
    
    public TextBoxStreamWriter(TextBox output)
    {
        _output = output;
    }
    
    public override void Write(char value)
    {
        MethodInvoker action = delegate { _output.AppendText(value.ToString()); };
        _output.BeginInvoke(action);
    }
    
    public override void Write(string value)
    {
        MethodInvoker action = delegate { _output.AppendText(value); };
        _output.BeginInvoke(action);
    }
    
    public override Encoding Encoding => Encoding.UTF8;
}