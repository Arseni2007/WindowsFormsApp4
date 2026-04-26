namespace WindowsFormsApp4
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label iD_ПоставщикаLabel;
            System.Windows.Forms.Label iD_ЗаказаLabel;
            System.Windows.Forms.Label фамилияLabel;
            System.Windows.Forms.Label имяLabel;
            System.Windows.Forms.Label отчествоLabel;
            System.Windows.Forms.Label электронная_ПочтаLabel;
            System.Windows.Forms.Label телефонLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.система_управления_продажами_плодовощной_продукцииDataSet = new WindowsFormsApp4.Система_управления_продажами_плодовощной_продукцииDataSet();
            this.продавцыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.продавцыTableAdapter = new WindowsFormsApp4.Система_управления_продажами_плодовощной_продукцииDataSetTableAdapters.ПродавцыTableAdapter();
            this.tableAdapterManager = new WindowsFormsApp4.Система_управления_продажами_плодовощной_продукцииDataSetTableAdapters.TableAdapterManager();
            this.продавцыBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.продавцыBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.продавцыDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iD_ПоставщикаTextBox = new System.Windows.Forms.TextBox();
            this.iD_ЗаказаTextBox = new System.Windows.Forms.TextBox();
            this.фамилияTextBox = new System.Windows.Forms.TextBox();
            this.имяTextBox = new System.Windows.Forms.TextBox();
            this.отчествоTextBox = new System.Windows.Forms.TextBox();
            this.электронная_ПочтаTextBox = new System.Windows.Forms.TextBox();
            this.телефонTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            iD_ПоставщикаLabel = new System.Windows.Forms.Label();
            iD_ЗаказаLabel = new System.Windows.Forms.Label();
            фамилияLabel = new System.Windows.Forms.Label();
            имяLabel = new System.Windows.Forms.Label();
            отчествоLabel = new System.Windows.Forms.Label();
            электронная_ПочтаLabel = new System.Windows.Forms.Label();
            телефонLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.система_управления_продажами_плодовощной_продукцииDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.продавцыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.продавцыBindingNavigator)).BeginInit();
            this.продавцыBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.продавцыDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_ПоставщикаLabel
            // 
            iD_ПоставщикаLabel.AutoSize = true;
            iD_ПоставщикаLabel.Location = new System.Drawing.Point(59, 77);
            iD_ПоставщикаLabel.Name = "iD_ПоставщикаLabel";
            iD_ПоставщикаLabel.Size = new System.Drawing.Size(106, 16);
            iD_ПоставщикаLabel.TabIndex = 2;
            iD_ПоставщикаLabel.Text = "ID Поставщика:";
            // 
            // iD_ЗаказаLabel
            // 
            iD_ЗаказаLabel.AutoSize = true;
            iD_ЗаказаLabel.Location = new System.Drawing.Point(59, 130);
            iD_ЗаказаLabel.Name = "iD_ЗаказаLabel";
            iD_ЗаказаLabel.Size = new System.Drawing.Size(74, 16);
            iD_ЗаказаLabel.TabIndex = 4;
            iD_ЗаказаLabel.Text = "ID Заказа:";
            // 
            // фамилияLabel
            // 
            фамилияLabel.AutoSize = true;
            фамилияLabel.Location = new System.Drawing.Point(76, 179);
            фамилияLabel.Name = "фамилияLabel";
            фамилияLabel.Size = new System.Drawing.Size(69, 16);
            фамилияLabel.TabIndex = 6;
            фамилияLabel.Text = "Фамилия:";
            // 
            // имяLabel
            // 
            имяLabel.AutoSize = true;
            имяLabel.Location = new System.Drawing.Point(79, 225);
            имяLabel.Name = "имяLabel";
            имяLabel.Size = new System.Drawing.Size(36, 16);
            имяLabel.TabIndex = 8;
            имяLabel.Text = "Имя:";
            // 
            // отчествоLabel
            // 
            отчествоLabel.AutoSize = true;
            отчествоLabel.Location = new System.Drawing.Point(82, 271);
            отчествоLabel.Name = "отчествоLabel";
            отчествоLabel.Size = new System.Drawing.Size(73, 16);
            отчествоLabel.TabIndex = 10;
            отчествоLabel.Text = "Отчество:";
            // 
            // электронная_ПочтаLabel
            // 
            электронная_ПочтаLabel.AutoSize = true;
            электронная_ПочтаLabel.Location = new System.Drawing.Point(86, 316);
            электронная_ПочтаLabel.Name = "электронная_ПочтаLabel";
            электронная_ПочтаLabel.Size = new System.Drawing.Size(141, 16);
            электронная_ПочтаLabel.TabIndex = 12;
            электронная_ПочтаLabel.Text = "Электронная Почта:";
            // 
            // телефонLabel
            // 
            телефонLabel.AutoSize = true;
            телефонLabel.Location = new System.Drawing.Point(92, 364);
            телефонLabel.Name = "телефонLabel";
            телефонLabel.Size = new System.Drawing.Size(70, 16);
            телефонLabel.TabIndex = 14;
            телефонLabel.Text = "Телефон:";
            // 
            // система_управления_продажами_плодовощной_продукцииDataSet
            // 
            this.система_управления_продажами_плодовощной_продукцииDataSet.DataSetName = "Система_управления_продажами_плодовощной_продукцииDataSet";
            this.система_управления_продажами_плодовощной_продукцииDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // продавцыBindingSource
            // 
            this.продавцыBindingSource.DataMember = "Продавцы";
            this.продавцыBindingSource.DataSource = this.система_управления_продажами_плодовощной_продукцииDataSet;
            // 
            // продавцыTableAdapter
            // 
            this.продавцыTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = WindowsFormsApp4.Система_управления_продажами_плодовощной_продукцииDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ПродавцыTableAdapter = this.продавцыTableAdapter;
            this.tableAdapterManager.ПродуктыTableAdapter = null;
            // 
            // продавцыBindingNavigator
            // 
            this.продавцыBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.продавцыBindingNavigator.BindingSource = this.продавцыBindingSource;
            this.продавцыBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.продавцыBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.продавцыBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.продавцыBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.продавцыBindingNavigatorSaveItem});
            this.продавцыBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.продавцыBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.продавцыBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.продавцыBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.продавцыBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.продавцыBindingNavigator.Name = "продавцыBindingNavigator";
            this.продавцыBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.продавцыBindingNavigator.Size = new System.Drawing.Size(802, 31);
            this.продавцыBindingNavigator.TabIndex = 0;
            this.продавцыBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(55, 28);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 31);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // продавцыBindingNavigatorSaveItem
            // 
            this.продавцыBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.продавцыBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("продавцыBindingNavigatorSaveItem.Image")));
            this.продавцыBindingNavigatorSaveItem.Name = "продавцыBindingNavigatorSaveItem";
            this.продавцыBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 28);
            this.продавцыBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.продавцыBindingNavigatorSaveItem.Click += new System.EventHandler(this.продавцыBindingNavigatorSaveItem_Click);
            // 
            // продавцыDataGridView
            // 
            this.продавцыDataGridView.AutoGenerateColumns = false;
            this.продавцыDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.продавцыDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7});
            this.продавцыDataGridView.DataSource = this.продавцыBindingSource;
            this.продавцыDataGridView.Location = new System.Drawing.Point(419, 292);
            this.продавцыDataGridView.Name = "продавцыDataGridView";
            this.продавцыDataGridView.RowHeadersWidth = 51;
            this.продавцыDataGridView.RowTemplate.Height = 24;
            this.продавцыDataGridView.Size = new System.Drawing.Size(300, 220);
            this.продавцыDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID_Поставщика";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID_Поставщика";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ID_Заказа";
            this.dataGridViewTextBoxColumn2.HeaderText = "ID_Заказа";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Фамилия";
            this.dataGridViewTextBoxColumn3.HeaderText = "Фамилия";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Имя";
            this.dataGridViewTextBoxColumn4.HeaderText = "Имя";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Отчество";
            this.dataGridViewTextBoxColumn5.HeaderText = "Отчество";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Электронная_Почта";
            this.dataGridViewTextBoxColumn6.HeaderText = "Электронная_Почта";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Телефон";
            this.dataGridViewTextBoxColumn7.HeaderText = "Телефон";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 125;
            // 
            // iD_ПоставщикаTextBox
            // 
            this.iD_ПоставщикаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "ID_Поставщика", true));
            this.iD_ПоставщикаTextBox.Location = new System.Drawing.Point(171, 74);
            this.iD_ПоставщикаTextBox.Name = "iD_ПоставщикаTextBox";
            this.iD_ПоставщикаTextBox.Size = new System.Drawing.Size(100, 22);
            this.iD_ПоставщикаTextBox.TabIndex = 3;
            // 
            // iD_ЗаказаTextBox
            // 
            this.iD_ЗаказаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "ID_Заказа", true));
            this.iD_ЗаказаTextBox.Location = new System.Drawing.Point(139, 127);
            this.iD_ЗаказаTextBox.Name = "iD_ЗаказаTextBox";
            this.iD_ЗаказаTextBox.Size = new System.Drawing.Size(100, 22);
            this.iD_ЗаказаTextBox.TabIndex = 5;
            // 
            // фамилияTextBox
            // 
            this.фамилияTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "Фамилия", true));
            this.фамилияTextBox.Location = new System.Drawing.Point(151, 176);
            this.фамилияTextBox.Name = "фамилияTextBox";
            this.фамилияTextBox.Size = new System.Drawing.Size(100, 22);
            this.фамилияTextBox.TabIndex = 7;
            // 
            // имяTextBox
            // 
            this.имяTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "Имя", true));
            this.имяTextBox.Location = new System.Drawing.Point(121, 222);
            this.имяTextBox.Name = "имяTextBox";
            this.имяTextBox.Size = new System.Drawing.Size(100, 22);
            this.имяTextBox.TabIndex = 9;
            // 
            // отчествоTextBox
            // 
            this.отчествоTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "Отчество", true));
            this.отчествоTextBox.Location = new System.Drawing.Point(161, 268);
            this.отчествоTextBox.Name = "отчествоTextBox";
            this.отчествоTextBox.Size = new System.Drawing.Size(100, 22);
            this.отчествоTextBox.TabIndex = 11;
            // 
            // электронная_ПочтаTextBox
            // 
            this.электронная_ПочтаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "Электронная_Почта", true));
            this.электронная_ПочтаTextBox.Location = new System.Drawing.Point(233, 313);
            this.электронная_ПочтаTextBox.Name = "электронная_ПочтаTextBox";
            this.электронная_ПочтаTextBox.Size = new System.Drawing.Size(100, 22);
            this.электронная_ПочтаTextBox.TabIndex = 13;
            // 
            // телефонTextBox
            // 
            this.телефонTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.продавцыBindingSource, "Телефон", true));
            this.телефонTextBox.Location = new System.Drawing.Point(168, 361);
            this.телефонTextBox.Name = "телефонTextBox";
            this.телефонTextBox.Size = new System.Drawing.Size(100, 22);
            this.телефонTextBox.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(363, 69);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 53);
            this.button1.TabIndex = 16;
            this.button1.Text = "Вернуться на главную";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(363, 171);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(106, 70);
            this.button2.TabIndex = 17;
            this.button2.Text = "Предыдущая запись";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(544, 171);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(107, 70);
            this.button3.TabIndex = 18;
            this.button3.Text = "Следующая запись";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(802, 539);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(телефонLabel);
            this.Controls.Add(this.телефонTextBox);
            this.Controls.Add(электронная_ПочтаLabel);
            this.Controls.Add(this.электронная_ПочтаTextBox);
            this.Controls.Add(отчествоLabel);
            this.Controls.Add(this.отчествоTextBox);
            this.Controls.Add(имяLabel);
            this.Controls.Add(this.имяTextBox);
            this.Controls.Add(фамилияLabel);
            this.Controls.Add(this.фамилияTextBox);
            this.Controls.Add(iD_ЗаказаLabel);
            this.Controls.Add(this.iD_ЗаказаTextBox);
            this.Controls.Add(iD_ПоставщикаLabel);
            this.Controls.Add(this.iD_ПоставщикаTextBox);
            this.Controls.Add(this.продавцыDataGridView);
            this.Controls.Add(this.продавцыBindingNavigator);
            this.Name = "Form4";
            this.Text = "Продавцы";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.система_управления_продажами_плодовощной_продукцииDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.продавцыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.продавцыBindingNavigator)).EndInit();
            this.продавцыBindingNavigator.ResumeLayout(false);
            this.продавцыBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.продавцыDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Система_управления_продажами_плодовощной_продукцииDataSet система_управления_продажами_плодовощной_продукцииDataSet;
        private System.Windows.Forms.BindingSource продавцыBindingSource;
        private Система_управления_продажами_плодовощной_продукцииDataSetTableAdapters.ПродавцыTableAdapter продавцыTableAdapter;
        private Система_управления_продажами_плодовощной_продукцииDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator продавцыBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton продавцыBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView продавцыDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.TextBox iD_ПоставщикаTextBox;
        private System.Windows.Forms.TextBox iD_ЗаказаTextBox;
        private System.Windows.Forms.TextBox фамилияTextBox;
        private System.Windows.Forms.TextBox имяTextBox;
        private System.Windows.Forms.TextBox отчествоTextBox;
        private System.Windows.Forms.TextBox электронная_ПочтаTextBox;
        private System.Windows.Forms.TextBox телефонTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}