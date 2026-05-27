namespace Gestion_utilisateur
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labeltitre = new Label();
            textBoxNom = new TextBox();
            textBoxPostnom = new TextBox();
            textBoxAge = new TextBox();
            textBoxAdresse = new TextBox();
            labelnom = new Label();
            labelpostnom = new Label();
            labelage = new Label();
            labeladresse = new Label();
            labelTitreTab = new Label();
            sexeGbox = new GroupBox();
            radioButtonFemme = new RadioButton();
            radioButtonHomme = new RadioButton();
            dataGridView1 = new DataGridView();
            buttonRecherche = new Button();
            buttonAjouter = new Button();
            buttonActualiser = new Button();
            buttonModifier = new Button();
            buttonSupprimer = new Button();
            textBoxRecherce = new TextBox();
            labelTelephone = new Label();
            textBoxTelephone = new TextBox();
            sexeGbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labeltitre
            // 
            labeltitre.AutoSize = true;
            labeltitre.BackColor = SystemColors.MenuHighlight;
            labeltitre.Font = new Font("Segoe UI Black", 30F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            labeltitre.Location = new Point(59, 27);
            labeltitre.Name = "labeltitre";
            labeltitre.Size = new Size(896, 54);
            labeltitre.TabIndex = 0;
            labeltitre.Text = "GEstion de Etudiant de l'informatique bacc 3";
            // 
            // textBoxNom
            // 
            textBoxNom.Location = new Point(151, 121);
            textBoxNom.Name = "textBoxNom";
            textBoxNom.Size = new Size(254, 23);
            textBoxNom.TabIndex = 1;
            // 
            // textBoxPostnom
            // 
            textBoxPostnom.Location = new Point(151, 174);
            textBoxPostnom.Name = "textBoxPostnom";
            textBoxPostnom.Size = new Size(254, 23);
            textBoxPostnom.TabIndex = 2;
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(528, 124);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.Size = new Size(232, 23);
            textBoxAge.TabIndex = 3;
            // 
            // textBoxAdresse
            // 
            textBoxAdresse.Location = new Point(528, 177);
            textBoxAdresse.Name = "textBoxAdresse";
            textBoxAdresse.Size = new Size(232, 23);
            textBoxAdresse.TabIndex = 4;
            // 
            // labelnom
            // 
            labelnom.AutoSize = true;
            labelnom.Location = new Point(59, 129);
            labelnom.Name = "labelnom";
            labelnom.Size = new Size(45, 15);
            labelnom.TabIndex = 5;
            labelnom.Text = "NOM : ";
            // 
            // labelpostnom
            // 
            labelpostnom.AutoSize = true;
            labelpostnom.Location = new Point(59, 177);
            labelpostnom.Name = "labelpostnom";
            labelpostnom.Size = new Size(74, 15);
            labelpostnom.TabIndex = 6;
            labelpostnom.Text = "POST NOM :";
            // 
            // labelage
            // 
            labelage.AutoSize = true;
            labelage.Location = new Point(435, 127);
            labelage.Name = "labelage";
            labelage.Size = new Size(35, 15);
            labelage.TabIndex = 7;
            labelage.Text = "AGE :";
            // 
            // labeladresse
            // 
            labeladresse.AutoSize = true;
            labeladresse.Location = new Point(435, 180);
            labeladresse.Name = "labeladresse";
            labeladresse.Size = new Size(60, 15);
            labeladresse.TabIndex = 8;
            labeladresse.Text = "ADRESSE :";
            // 
            // labelTitreTab
            // 
            labelTitreTab.AutoSize = true;
            labelTitreTab.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            labelTitreTab.Location = new Point(59, 227);
            labelTitreTab.Name = "labelTitreTab";
            labelTitreTab.Size = new Size(443, 30);
            labelTitreTab.TabIndex = 9;
            labelTitreTab.Text = "TABLE DES ETUDIANT DE L'INFORMATIQUE";
            // 
            // sexeGbox
            // 
            sexeGbox.Controls.Add(radioButtonFemme);
            sexeGbox.Controls.Add(radioButtonHomme);
            sexeGbox.Location = new Point(789, 100);
            sexeGbox.Name = "sexeGbox";
            sexeGbox.Size = new Size(166, 100);
            sexeGbox.TabIndex = 10;
            sexeGbox.TabStop = false;
            sexeGbox.Text = "SEXE :";
            // 
            // radioButtonFemme
            // 
            radioButtonFemme.AutoSize = true;
            radioButtonFemme.Location = new Point(6, 60);
            radioButtonFemme.Name = "radioButtonFemme";
            radioButtonFemme.Size = new Size(65, 19);
            radioButtonFemme.TabIndex = 1;
            radioButtonFemme.TabStop = true;
            radioButtonFemme.Text = "FEMME";
            radioButtonFemme.UseVisualStyleBackColor = true;
            // 
            // radioButtonHomme
            // 
            radioButtonHomme.AutoSize = true;
            radioButtonHomme.Location = new Point(6, 31);
            radioButtonHomme.Name = "radioButtonHomme";
            radioButtonHomme.Size = new Size(71, 19);
            radioButtonHomme.TabIndex = 0;
            radioButtonHomme.TabStop = true;
            radioButtonHomme.Text = "HOMME";
            radioButtonHomme.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(59, 279);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(644, 218);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // buttonRecherche
            // 
            buttonRecherche.Location = new Point(777, 334);
            buttonRecherche.Name = "buttonRecherche";
            buttonRecherche.Size = new Size(128, 29);
            buttonRecherche.TabIndex = 12;
            buttonRecherche.Text = "RECHERCHE";
            buttonRecherche.UseVisualStyleBackColor = true;
            buttonRecherche.Click += buttonRecherche_Click;
            // 
            // buttonAjouter
            // 
            buttonAjouter.BackColor = Color.FromArgb(0, 192, 0);
            buttonAjouter.Location = new Point(723, 401);
            buttonAjouter.Name = "buttonAjouter";
            buttonAjouter.Size = new Size(84, 32);
            buttonAjouter.TabIndex = 13;
            buttonAjouter.Text = "AJOUTER";
            buttonAjouter.UseVisualStyleBackColor = false;
            buttonAjouter.Click += buttonAjouter_Click;
            // 
            // buttonActualiser
            // 
            buttonActualiser.BackColor = Color.Orange;
            buttonActualiser.Location = new Point(861, 401);
            buttonActualiser.Name = "buttonActualiser";
            buttonActualiser.Size = new Size(94, 32);
            buttonActualiser.TabIndex = 14;
            buttonActualiser.Text = "ACTUALISER";
            buttonActualiser.UseVisualStyleBackColor = false;
            buttonActualiser.Click += buttonActualiser_Click;
            // 
            // buttonModifier
            // 
            buttonModifier.BackColor = Color.Teal;
            buttonModifier.Location = new Point(723, 448);
            buttonModifier.Name = "buttonModifier";
            buttonModifier.Size = new Size(87, 30);
            buttonModifier.TabIndex = 15;
            buttonModifier.Text = "MODIFIER";
            buttonModifier.UseVisualStyleBackColor = false;
            buttonModifier.Click += buttonModifier_Click;
            // 
            // buttonSupprimer
            // 
            buttonSupprimer.BackColor = Color.Crimson;
            buttonSupprimer.Location = new Point(845, 446);
            buttonSupprimer.Name = "buttonSupprimer";
            buttonSupprimer.Size = new Size(110, 32);
            buttonSupprimer.TabIndex = 16;
            buttonSupprimer.Text = "SUPPRIMER";
            buttonSupprimer.UseVisualStyleBackColor = false;
            buttonSupprimer.Click += buttonSupprimer_Click;
            // 
            // textBoxRecherce
            // 
            textBoxRecherce.Location = new Point(733, 305);
            textBoxRecherce.Name = "textBoxRecherce";
            textBoxRecherce.Size = new Size(222, 23);
            textBoxRecherce.TabIndex = 17;
            textBoxRecherce.TextChanged += textBoxRecherce_TextChanged;
            // 
            // labelTelephone
            // 
            labelTelephone.AutoSize = true;
            labelTelephone.Location = new Point(535, 225);
            labelTelephone.Name = "labelTelephone";
            labelTelephone.Size = new Size(81, 15);
            labelTelephone.TabIndex = 19;
            labelTelephone.Text = "TELEPHONE : ";
            // 
            // textBoxTelephone
            // 
            textBoxTelephone.Location = new Point(627, 217);
            textBoxTelephone.Name = "textBoxTelephone";
            textBoxTelephone.Size = new Size(254, 23);
            textBoxTelephone.TabIndex = 18;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1001, 533);
            Controls.Add(labelTelephone);
            Controls.Add(textBoxTelephone);
            Controls.Add(textBoxRecherce);
            Controls.Add(buttonSupprimer);
            Controls.Add(buttonModifier);
            Controls.Add(buttonActualiser);
            Controls.Add(buttonAjouter);
            Controls.Add(buttonRecherche);
            Controls.Add(dataGridView1);
            Controls.Add(sexeGbox);
            Controls.Add(labelTitreTab);
            Controls.Add(labeladresse);
            Controls.Add(labelage);
            Controls.Add(labelpostnom);
            Controls.Add(labelnom);
            Controls.Add(textBoxAdresse);
            Controls.Add(textBoxAge);
            Controls.Add(textBoxPostnom);
            Controls.Add(textBoxNom);
            Controls.Add(labeltitre);
            Name = "Form1";
            Text = "GESTION DES ETUDIANTS";
            Load += Form1_Load;
            sexeGbox.ResumeLayout(false);
            sexeGbox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labeltitre;
        private TextBox textBoxNom;
        private TextBox textBoxPostnom;
        private TextBox textBoxAge;
        private TextBox textBoxAdresse;
        private Label labelnom;
        private Label labelpostnom;
        private Label labelage;
        private Label labeladresse;
        private Label labelTitreTab;
        private GroupBox sexeGbox;
        private RadioButton radioButtonFemme;
        private RadioButton radioButtonHomme;
        private DataGridView dataGridView1;
        private Button buttonRecherche;
        private Button buttonAjouter;
        private Button buttonActualiser;
        private Button buttonModifier;
        private Button buttonSupprimer;
        private TextBox textBoxRecherce;
        private Label labelTelephone;
        private TextBox textBoxTelephone;
    }
}
