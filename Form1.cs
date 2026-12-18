using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace SkolskyPlanovac
{
    public class Form1 : Form
    {
        // Zoznam vsetkych uloh v aplikacii.
        private readonly BindingList<TaskItem> tasks = new BindingList<TaskItem>();

        // Cesta, kam sa budu ukladat ulohy.
        private readonly string dataFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkolskyPlanovac", "ulohy.xml");

        // Deklarovanie komponentov, ktore pouzivame vo formulari.
        private TextBox txtName, txtNote;
        private ComboBox cmbSubject, cmbPriority, cmbFilter;
        private DateTimePicker dtpDeadline;
        private DataGridView grid;
        private ProgressBar progress;
        private Label lblStats;
        private ErrorProvider errors;

        // Konstruktor sa spusti pri otvoreni aplikacie.
        public Form1()
        {
            BuildInterface();
            LoadTasks();
            RefreshGrid();
        }

        // Vytvorenie celeho grafickeho rozhrania aplikacie.
        private void BuildInterface()
        {
            Text = "Školský plánovač úloh";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1050, 700);
            MinimumSize = new Size(900, 600);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            // Komponent na zobrazovanie chyb pri nespravnom vstupe.
            errors = new ErrorProvider
            {
                ContainerControl = this,
                BlinkStyle = ErrorBlinkStyle.NeverBlink
            };

            Label heading = new Label
            {
                Text = "ŠKOLSKÝ PLÁNOVAČ",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 85),
                AutoSize = true,
                Location = new Point(24, 18)
            };

            Label subheading = new Label
            {
                Text = "Maj svoje školské povinnosti pod kontrolou.",
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(27, 57)
            };

            Controls.Add(heading);
            Controls.Add(subheading);

            // Skupina komponentov na pridavanie novej ulohy.
            GroupBox input = new GroupBox
            {
                Text = "Pridať novú úlohu",
                Location = new Point(24, 95),
                Size = new Size(985, 150),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.Add(input);

            input.Controls.Add(MakeLabel("Názov úlohy", 16, 27));

            // TextBox na zadanie nazvu ulohy.
            txtName = new TextBox
            {
                Location = new Point(18, 50),
                Width = 250,
                MaxLength = 80
            };

            input.Controls.Add(txtName);
            input.Controls.Add(MakeLabel("Predmet", 285, 27));

            // ComboBox na vyber predmetu.
            cmbSubject = new ComboBox
            {
                Location = new Point(287, 50),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbSubject.Items.AddRange(new object[] {
                "Slovenský jazyk", "Anglický jazyk",
                "Matematika", "Informatika",
                "Odborný predmet", "Iné"
            });

            cmbSubject.SelectedIndex = 0;
            input.Controls.Add(cmbSubject);

            input.Controls.Add(MakeLabel("Priorita", 465, 27));

            // Vyber priority ulohy.
            cmbPriority = new ComboBox
            {
                Location = new Point(467, 50),
                Width = 115,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbPriority.Items.AddRange(new object[] {
                "Nízka", "Stredná", "Vysoká"
            });

            cmbPriority.SelectedIndex = 1;
            input.Controls.Add(cmbPriority);

            input.Controls.Add(MakeLabel("Termín", 600, 27));

            // DateTimePicker sluzi na vyber terminu odovzdania.
            dtpDeadline = new DateTimePicker
            {
                Location = new Point(602, 50),
                Width = 145,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };

            input.Controls.Add(dtpDeadline);

            // Tlacidlo na pridanie ulohy.
            Button add = MakeButton(
                "+ Pridať úlohu", 765, 48, 195, 32,
                Color.FromArgb(38, 115, 190)
            );

            add.Click += AddTask;
            input.Controls.Add(add);

            input.Controls.Add(MakeLabel("Poznámka (nepovinné)", 16, 88));

            // TextBox na doplnujucu poznamku.
            txtNote = new TextBox
            {
                Location = new Point(18, 111),
                Width = 730,
                MaxLength = 200
            };

            input.Controls.Add(txtNote);

            Label hint = new Label
            {
                Text = "Vyplň názov, vyber predmet, prioritu a termín.",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(765, 115)
            };

            input.Controls.Add(hint);

            Label listTitle = new Label
            {
                Text = "MOJE ÚLOHY",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 85),
                AutoSize = true,
                Location = new Point(25, 260)
            };

            Controls.Add(listTitle);
            Controls.Add(MakeLabel("Zobraziť:", 600, 263));

            // Filter na zobrazenie uloh.
            cmbFilter = new ComboBox
            {
                Location = new Point(665, 258),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            cmbFilter.Items.AddRange(new object[] {
                "Všetky úlohy", "Nesplnené", "Splnené"
            });

            cmbFilter.SelectedIndex = 0;

            // Pri zmene filtra sa obnovi tabulka.
            cmbFilter.SelectedIndexChanged += (s, e) => RefreshGrid();

            Controls.Add(cmbFilter);

            // DataGridView zobrazuje vsetky ulohy v tabulke.
            grid = new DataGridView
            {
                Location = new Point(24, 292),
                Size = new Size(985, 270),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Jednotlive stlpce tabulky.
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Úloha",
                DataPropertyName = "Name",
                FillWeight = 190
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Predmet",
                DataPropertyName = "Subject",
                FillWeight = 115
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Priorita",
                DataPropertyName = "Priority",
                FillWeight = 75
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Termín",
                DataPropertyName = "Deadline",
                FillWeight = 85,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "dd.MM.yyyy"
                }
            });

            grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Splnené",
                DataPropertyName = "IsCompleted",
                FillWeight = 60
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Poznámka",
                DataPropertyName = "Note",
                FillWeight = 130
            });

            // Nastavenie farieb jednotlivych riadkov.
            grid.CellFormatting += FormatRows;

            Controls.Add(grid);

            // Tlacidlo na oznacenie ulohy ako splnenej.
            Button done = MakeButton(
                "Označiť ako splnené", 24, 575, 190, 34,
                Color.FromArgb(35, 145, 105)
            );

            done.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            done.Click += CompleteTask;
            Controls.Add(done);

            // Tlacidlo na odstranenie ulohy.
            Button delete = MakeButton(
                "Odstrániť úlohu", 224, 575, 160, 34,
                Color.FromArgb(190, 70, 70)
            );

            delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            delete.Click += DeleteTask;
            Controls.Add(delete);

            // Tlacidlo na zobrazenie poznamky.
            Button details = MakeButton(
                "Zobraziť poznámku", 394, 575, 175, 34,
                Color.FromArgb(90, 105, 130)
            );

            details.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            details.Click += ShowNote;
            Controls.Add(details);

            // Informacie o pocte splnenych uloh.
            lblStats = new Label
            {
                Location = new Point(590, 575),
                AutoSize = true,
                ForeColor = Color.FromArgb(45, 60, 80),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            Controls.Add(lblStats);

            // ProgressBar ukazuje percento splnenych uloh.
            progress = new ProgressBar
            {
                Location = new Point(590, 603),
                Size = new Size(419, 18),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };

            Controls.Add(progress);

            Label footer = new Label
            {
                Text = "Úlohy sa automaticky ukladajú do počítača.",
                Location = new Point(25, 630),
                AutoSize = true,
                ForeColor = Color.Gray,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            Controls.Add(footer);
        }

        // Pomocna metoda na vytvorenie popisneho textu.
        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(55, 65, 80)
            };
        }

        // Pomocna metoda na vytvorenie tlacidla.
        private Button MakeButton(
            string text, int x, int y,
            int width, int height, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        // Metoda na pridanie novej ulohy.
        private void AddTask(object sender, EventArgs e)
        {
            // Najprv vymazeme stare chybove upozornenia.
            errors.SetError(txtName, "");
            errors.SetError(dtpDeadline, "");

            // Kontrola, ci pouzivatel zadal nazov ulohy.
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errors.SetError(txtName, "Zadaj názov úlohy.");
                txtName.Focus();
                return;
            }

            // Kontrola, ci termin nie je v minulosti.
            if (dtpDeadline.Value.Date < DateTime.Today)
            {
                errors.SetError(
                    dtpDeadline,
                    "Termín nemôže byť v minulosti."
                );
                return;
            }

            // Vytvorenie novej ulohy a pridanie do zoznamu.
            tasks.Add(new TaskItem
            {
                Name = txtName.Text.Trim(),
                Subject = cmbSubject.Text,
                Priority = cmbPriority.Text,
                Deadline = dtpDeadline.Value.Date,
                IsCompleted = false,
                Note = txtNote.Text.Trim()
            });

            // Vymazanie vstupnych poli.
            txtName.Clear();
            txtNote.Clear();
            cmbPriority.SelectedIndex = 1;

            // Ulozenie zmien a obnovenie tabulky.
            SaveTasks();
            RefreshGrid();
        }

        // Metoda obnovi tabulku podla zvoleneho filtra.
        private void RefreshGrid()
        {
            IEnumerable<TaskItem> visible = tasks;

            // Filter zobrazi iba nesplnene ulohy.
            if (cmbFilter != null && cmbFilter.SelectedIndex == 1)
                visible = tasks.Where(t => !t.IsCompleted);

            // Filter zobrazi iba splnene ulohy.
            else if (cmbFilter != null && cmbFilter.SelectedIndex == 2)
                visible = tasks.Where(t => t.IsCompleted);

            // Ulohy zoradime podla splnenia a terminu.
            grid.DataSource = new BindingList<TaskItem>(
                visible.OrderBy(t => t.IsCompleted)
                       .ThenBy(t => t.Deadline)
                       .ToList()
            );

            // Vypocet poctu splnenych uloh.
            int total = tasks.Count;
            int completed = tasks.Count(t => t.IsCompleted);

            lblStats.Text = "Splnené: " + completed + " / " + total;

            // Vypocet percenta splnenych uloh.
            progress.Value = total == 0
                ? 0
                : (int)Math.Round(completed * 100.0 / total);
        }

        // Metoda meni farbu riadkov podla stavu ulohy.
        private void FormatRows(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                grid.Rows[e.RowIndex].DataBoundItem == null)
                return;

            TaskItem task =
                (TaskItem)grid.Rows[e.RowIndex].DataBoundItem;

            // Splnene ulohy budu sive.
            if (task.IsCompleted)
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;

            // Ulohy po termine budu cervenkaste.
            else if (task.Deadline.Date < DateTime.Today)
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;

            // Ulohy s vysokou prioritou budu zlte.
            else if (task.Priority == "Vysoká")
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LemonChiffon;
        }

        // Zistenie, ktoru ulohu pouzivatel oznacil v tabulke.
        private TaskItem SelectedTask()
        {
            if (grid.CurrentRow == null ||
                grid.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show(
                    "Najprv vyber úlohu v tabuľke.",
                    "Upozornenie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return null;
            }

            return (TaskItem)grid.CurrentRow.DataBoundItem;
        }

        // Oznacenie vybratej ulohy ako splnenej.
        private void CompleteTask(object sender, EventArgs e)
        {
            TaskItem task = SelectedTask();
            if (task == null) return;

            task.IsCompleted = true;

            SaveTasks();
            RefreshGrid();
        }

        // Odstranenie vybratej ulohy po potvrdeni.
        private void DeleteTask(object sender, EventArgs e)
        {
            TaskItem task = SelectedTask();
            if (task == null) return;

            if (MessageBox.Show(
                "Naozaj chceš odstrániť úlohu '" + task.Name + "'?",
                "Potvrdenie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                tasks.Remove(task);
                SaveTasks();
                RefreshGrid();
            }
        }

        // Zobrazenie poznamky k vybratej ulohe.
        private void ShowNote(object sender, EventArgs e)
        {
            TaskItem task = SelectedTask();
            if (task == null) return;

            MessageBox.Show(
                string.IsNullOrWhiteSpace(task.Note)
                    ? "K tejto úlohe nie je žiadna poznámka."
                    : task.Note,
                task.Name,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Ulozenie uloh do XML suboru.
        private void SaveTasks()
        {
            try
            {
                // Vytvorenie priecinka, ak este neexistuje.
                string folder = Path.GetDirectoryName(dataFile);

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                // XmlSerializer prevedie zoznam uloh na XML.
                XmlSerializer serializer =
                    new XmlSerializer(typeof(List<TaskItem>));

                using (FileStream stream = File.Create(dataFile))
                {
                    serializer.Serialize(stream, tasks.ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Úlohy sa nepodarilo uložiť: " + ex.Message,
                    "Chyba",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Nacitanie uloh pri spusteni aplikacie.
        private void LoadTasks()
        {
            try
            {
                // Ak subor neexistuje, nie je co nacitat.
                if (!File.Exists(dataFile))
                    return;

                XmlSerializer serializer =
                    new XmlSerializer(typeof(List<TaskItem>));

                using (FileStream stream = File.OpenRead(dataFile))
                {
                    List<TaskItem> loaded =
                        (List<TaskItem>)serializer.Deserialize(stream);

                    // Nacitane ulohy pridame do hlavneho zoznamu.
                    foreach (TaskItem task in loaded)
                        tasks.Add(task);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uložené úlohy sa nepodarilo načítať: " + ex.Message,
                    "Chyba",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}