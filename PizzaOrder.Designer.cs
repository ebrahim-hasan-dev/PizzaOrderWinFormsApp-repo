namespace PizzaOrderProject
{
    partial class PizzaOrder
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
            this.label1 = new System.Windows.Forms.Label();
            this.gpSize = new System.Windows.Forms.GroupBox();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gpToppings = new System.Windows.Forms.GroupBox();
            this.cbOlives = new System.Windows.Forms.CheckBox();
            this.cbGreenPeppers = new System.Windows.Forms.CheckBox();
            this.cbOnion = new System.Windows.Forms.CheckBox();
            this.cbMushrooms = new System.Windows.Forms.CheckBox();
            this.cbTomatoes = new System.Windows.Forms.CheckBox();
            this.cbExtraChees = new System.Windows.Forms.CheckBox();
            this.gbCrustType = new System.Windows.Forms.GroupBox();
            this.rbThickCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.bOrderPizza = new System.Windows.Forms.Button();
            this.bResetForm = new System.Windows.Forms.Button();
            this.lOrderSummary = new System.Windows.Forms.Label();
            this.lSize = new System.Windows.Forms.Label();
            this.lResultOfSize = new System.Windows.Forms.Label();
            this.lToppings = new System.Windows.Forms.Label();
            this.lWhereToEat = new System.Windows.Forms.Label();
            this.lCrustType = new System.Windows.Forms.Label();
            this.lResultofCrustType = new System.Windows.Forms.Label();
            this.lResultOfWhereToEat = new System.Windows.Forms.Label();
            this.lTotalPrice = new System.Windows.Forms.Label();
            this.lPrice = new System.Windows.Forms.Label();
            this.lResultOfToppings = new System.Windows.Forms.Label();
            this.DallarSin = new System.Windows.Forms.Label();
            this.bAdd = new System.Windows.Forms.Button();
            this.lResultOfTotalPrice = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.bAddSamePizza = new System.Windows.Forms.Button();
            this.lNumberOfPizza = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gpSize.SuspendLayout();
            this.gpToppings.SuspendLayout();
            this.gbCrustType.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Wide Latin", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(157, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(656, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make Your Pizza";
            // 
            // gpSize
            // 
            this.gpSize.Controls.Add(this.rbMeduim);
            this.gpSize.Controls.Add(this.rbLarge);
            this.gpSize.Controls.Add(this.rbSmall);
            this.gpSize.Location = new System.Drawing.Point(53, 109);
            this.gpSize.Name = "gpSize";
            this.gpSize.Size = new System.Drawing.Size(103, 127);
            this.gpSize.TabIndex = 4;
            this.gpSize.TabStop = false;
            this.gpSize.Text = "Size";
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.Location = new System.Drawing.Point(19, 64);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(76, 20);
            this.rbMeduim.TabIndex = 6;
            this.rbMeduim.TabStop = true;
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.HandelAllRadioButton_CheckedChanged);
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(19, 94);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(63, 20);
            this.rbLarge.TabIndex = 5;
            this.rbLarge.TabStop = true;
            this.rbLarge.Text = "Large";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.HandelAllRadioButton_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(19, 34);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(62, 20);
            this.rbSmall.TabIndex = 4;
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.HandelAllRadioButton_CheckedChanged);
            // 
            // gpToppings
            // 
            this.gpToppings.Controls.Add(this.cbOlives);
            this.gpToppings.Controls.Add(this.cbGreenPeppers);
            this.gpToppings.Controls.Add(this.cbOnion);
            this.gpToppings.Controls.Add(this.cbMushrooms);
            this.gpToppings.Controls.Add(this.cbTomatoes);
            this.gpToppings.Controls.Add(this.cbExtraChees);
            this.gpToppings.Location = new System.Drawing.Point(323, 109);
            this.gpToppings.Name = "gpToppings";
            this.gpToppings.Size = new System.Drawing.Size(274, 149);
            this.gpToppings.TabIndex = 7;
            this.gpToppings.TabStop = false;
            this.gpToppings.Text = "Toppings";
            // 
            // cbOlives
            // 
            this.cbOlives.AutoSize = true;
            this.cbOlives.Location = new System.Drawing.Point(146, 74);
            this.cbOlives.Name = "cbOlives";
            this.cbOlives.Size = new System.Drawing.Size(67, 20);
            this.cbOlives.TabIndex = 16;
            this.cbOlives.Text = "Olives";
            this.cbOlives.UseVisualStyleBackColor = true;
            this.cbOlives.CheckedChanged += new System.EventHandler(this.HandelAllCheckBoxes_CheckedChanged);
            // 
            // cbGreenPeppers
            // 
            this.cbGreenPeppers.AutoSize = true;
            this.cbGreenPeppers.Location = new System.Drawing.Point(146, 114);
            this.cbGreenPeppers.Name = "cbGreenPeppers";
            this.cbGreenPeppers.Size = new System.Drawing.Size(121, 20);
            this.cbGreenPeppers.TabIndex = 15;
            this.cbGreenPeppers.Text = "Green Peppers";
            this.cbGreenPeppers.UseVisualStyleBackColor = true;
            this.cbGreenPeppers.CheckedChanged += new System.EventHandler(this.HandelAllCheckBoxes_CheckedChanged);
            // 
            // cbOnion
            // 
            this.cbOnion.AutoSize = true;
            this.cbOnion.Location = new System.Drawing.Point(146, 34);
            this.cbOnion.Name = "cbOnion";
            this.cbOnion.Size = new System.Drawing.Size(64, 20);
            this.cbOnion.TabIndex = 14;
            this.cbOnion.Text = "Onion";
            this.cbOnion.UseVisualStyleBackColor = true;
            this.cbOnion.CheckedChanged += new System.EventHandler(this.HandelAllCheckBoxes_CheckedChanged);
            // 
            // cbMushrooms
            // 
            this.cbMushrooms.AutoSize = true;
            this.cbMushrooms.Location = new System.Drawing.Point(10, 73);
            this.cbMushrooms.Name = "cbMushrooms";
            this.cbMushrooms.Size = new System.Drawing.Size(99, 20);
            this.cbMushrooms.TabIndex = 13;
            this.cbMushrooms.Text = "Mushrooms";
            this.cbMushrooms.UseVisualStyleBackColor = true;
            this.cbMushrooms.CheckedChanged += new System.EventHandler(this.HandelAllCheckBoxes_CheckedChanged);
            // 
            // cbTomatoes
            // 
            this.cbTomatoes.AutoSize = true;
            this.cbTomatoes.Location = new System.Drawing.Point(10, 113);
            this.cbTomatoes.Name = "cbTomatoes";
            this.cbTomatoes.Size = new System.Drawing.Size(91, 20);
            this.cbTomatoes.TabIndex = 12;
            this.cbTomatoes.Text = "Tomatoes";
            this.cbTomatoes.UseVisualStyleBackColor = true;
            this.cbTomatoes.CheckedChanged += new System.EventHandler(this.HandelAllCheckBoxes_CheckedChanged);
            // 
            // cbExtraChees
            // 
            this.cbExtraChees.AutoSize = true;
            this.cbExtraChees.Location = new System.Drawing.Point(10, 36);
            this.cbExtraChees.Name = "cbExtraChees";
            this.cbExtraChees.Size = new System.Drawing.Size(101, 20);
            this.cbExtraChees.TabIndex = 11;
            this.cbExtraChees.Text = "Extra Chees";
            this.cbExtraChees.UseVisualStyleBackColor = true;
            this.cbExtraChees.CheckedChanged += new System.EventHandler(this.HandelAllCheckBoxes_CheckedChanged);
            // 
            // gbCrustType
            // 
            this.gbCrustType.Controls.Add(this.rbThickCrust);
            this.gbCrustType.Controls.Add(this.rbThinCrust);
            this.gbCrustType.Location = new System.Drawing.Point(53, 334);
            this.gbCrustType.Name = "gbCrustType";
            this.gbCrustType.Size = new System.Drawing.Size(109, 107);
            this.gbCrustType.TabIndex = 7;
            this.gbCrustType.TabStop = false;
            this.gbCrustType.Text = "Crust Type";
            // 
            // rbThickCrust
            // 
            this.rbThickCrust.AutoSize = true;
            this.rbThickCrust.Location = new System.Drawing.Point(8, 28);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(94, 20);
            this.rbThickCrust.TabIndex = 7;
            this.rbThickCrust.TabStop = true;
            this.rbThickCrust.Text = "Thick Crust";
            this.rbThickCrust.UseVisualStyleBackColor = true;
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.rbThickCrust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Location = new System.Drawing.Point(8, 63);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(87, 20);
            this.rbThinCrust.TabIndex = 8;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Location = new System.Drawing.Point(323, 334);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(248, 83);
            this.gbWhereToEat.TabIndex = 9;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where To Eat";
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Location = new System.Drawing.Point(104, 44);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(83, 20);
            this.rbTakeOut.TabIndex = 7;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.HandelRadioButtonEatINOrTakeOut_CheckedChanged);
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Location = new System.Drawing.Point(17, 44);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(61, 20);
            this.rbEatIn.TabIndex = 8;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.HandelRadioButtonEatINOrTakeOut_CheckedChanged);
            // 
            // bOrderPizza
            // 
            this.bOrderPizza.BackColor = System.Drawing.Color.Silver;
            this.bOrderPizza.Location = new System.Drawing.Point(279, 530);
            this.bOrderPizza.Name = "bOrderPizza";
            this.bOrderPizza.Size = new System.Drawing.Size(131, 79);
            this.bOrderPizza.TabIndex = 10;
            this.bOrderPizza.Text = "Order Pizza";
            this.bOrderPizza.UseVisualStyleBackColor = false;
            this.bOrderPizza.Click += new System.EventHandler(this.bOrderPizza_Click);
            // 
            // bResetForm
            // 
            this.bResetForm.BackColor = System.Drawing.Color.Silver;
            this.bResetForm.Location = new System.Drawing.Point(520, 530);
            this.bResetForm.Name = "bResetForm";
            this.bResetForm.Size = new System.Drawing.Size(131, 79);
            this.bResetForm.TabIndex = 11;
            this.bResetForm.Text = "Reset Form";
            this.bResetForm.UseVisualStyleBackColor = false;
            this.bResetForm.Click += new System.EventHandler(this.bResetForm_Click);
            // 
            // lOrderSummary
            // 
            this.lOrderSummary.AutoSize = true;
            this.lOrderSummary.Location = new System.Drawing.Point(683, 109);
            this.lOrderSummary.Name = "lOrderSummary";
            this.lOrderSummary.Size = new System.Drawing.Size(101, 16);
            this.lOrderSummary.TabIndex = 12;
            this.lOrderSummary.Text = "Order Summary";
            // 
            // lSize
            // 
            this.lSize.AutoSize = true;
            this.lSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lSize.Location = new System.Drawing.Point(683, 149);
            this.lSize.Name = "lSize";
            this.lSize.Size = new System.Drawing.Size(49, 16);
            this.lSize.TabIndex = 13;
            this.lSize.Text = "Size : ";
            // 
            // lResultOfSize
            // 
            this.lResultOfSize.AutoSize = true;
            this.lResultOfSize.Location = new System.Drawing.Point(732, 149);
            this.lResultOfSize.Name = "lResultOfSize";
            this.lResultOfSize.Size = new System.Drawing.Size(41, 16);
            this.lResultOfSize.TabIndex = 14;
            this.lResultOfSize.Text = "Small";
            // 
            // lToppings
            // 
            this.lToppings.AutoSize = true;
            this.lToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lToppings.Location = new System.Drawing.Point(683, 177);
            this.lToppings.Name = "lToppings";
            this.lToppings.Size = new System.Drawing.Size(81, 16);
            this.lToppings.TabIndex = 15;
            this.lToppings.Text = "Toppings :";
            // 
            // lWhereToEat
            // 
            this.lWhereToEat.AutoSize = true;
            this.lWhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lWhereToEat.Location = new System.Drawing.Point(683, 324);
            this.lWhereToEat.Name = "lWhereToEat";
            this.lWhereToEat.Size = new System.Drawing.Size(114, 16);
            this.lWhereToEat.TabIndex = 17;
            this.lWhereToEat.Text = "Where To Eat : ";
            // 
            // lCrustType
            // 
            this.lCrustType.AutoSize = true;
            this.lCrustType.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lCrustType.Location = new System.Drawing.Point(683, 289);
            this.lCrustType.Name = "lCrustType";
            this.lCrustType.Size = new System.Drawing.Size(90, 16);
            this.lCrustType.TabIndex = 18;
            this.lCrustType.Text = "Crust Type :";
            // 
            // lResultofCrustType
            // 
            this.lResultofCrustType.AutoSize = true;
            this.lResultofCrustType.Location = new System.Drawing.Point(779, 289);
            this.lResultofCrustType.Name = "lResultofCrustType";
            this.lResultofCrustType.Size = new System.Drawing.Size(66, 16);
            this.lResultofCrustType.TabIndex = 19;
            this.lResultofCrustType.Text = "Thin Crust";
            // 
            // lResultOfWhereToEat
            // 
            this.lResultOfWhereToEat.AutoSize = true;
            this.lResultOfWhereToEat.Location = new System.Drawing.Point(803, 324);
            this.lResultOfWhereToEat.Name = "lResultOfWhereToEat";
            this.lResultOfWhereToEat.Size = new System.Drawing.Size(62, 16);
            this.lResultOfWhereToEat.TabIndex = 20;
            this.lResultOfWhereToEat.Text = "Take Out";
            // 
            // lTotalPrice
            // 
            this.lTotalPrice.AutoSize = true;
            this.lTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTotalPrice.Location = new System.Drawing.Point(682, 498);
            this.lTotalPrice.Name = "lTotalPrice";
            this.lTotalPrice.Size = new System.Drawing.Size(68, 22);
            this.lTotalPrice.TabIndex = 21;
            this.lTotalPrice.Text = "Price :";
            // 
            // lPrice
            // 
            this.lPrice.AutoSize = true;
            this.lPrice.Font = new System.Drawing.Font("Microsoft YaHei UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lPrice.Location = new System.Drawing.Point(826, 481);
            this.lPrice.Name = "lPrice";
            this.lPrice.Size = new System.Drawing.Size(52, 57);
            this.lPrice.TabIndex = 22;
            this.lPrice.Text = "0";
            // 
            // lResultOfToppings
            // 
            this.lResultOfToppings.Location = new System.Drawing.Point(723, 207);
            this.lResultOfToppings.Name = "lResultOfToppings";
            this.lResultOfToppings.Size = new System.Drawing.Size(274, 60);
            this.lResultOfToppings.TabIndex = 23;
            this.lResultOfToppings.Text = "No Toppings";
            // 
            // DallarSin
            // 
            this.DallarSin.AutoSize = true;
            this.DallarSin.Font = new System.Drawing.Font("Microsoft YaHei UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DallarSin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.DallarSin.Location = new System.Drawing.Point(755, 481);
            this.DallarSin.Name = "DallarSin";
            this.DallarSin.Size = new System.Drawing.Size(65, 57);
            this.DallarSin.TabIndex = 24;
            this.DallarSin.Text = "$ ";
            // 
            // bAdd
            // 
            this.bAdd.BackColor = System.Drawing.Color.Silver;
            this.bAdd.Location = new System.Drawing.Point(520, 441);
            this.bAdd.Name = "bAdd";
            this.bAdd.Size = new System.Drawing.Size(131, 79);
            this.bAdd.TabIndex = 25;
            this.bAdd.Text = "Add";
            this.bAdd.UseVisualStyleBackColor = false;
            this.bAdd.Click += new System.EventHandler(this.bAdd_Click);
            // 
            // lResultOfTotalPrice
            // 
            this.lResultOfTotalPrice.AutoSize = true;
            this.lResultOfTotalPrice.Font = new System.Drawing.Font("Microsoft YaHei UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lResultOfTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lResultOfTotalPrice.Location = new System.Drawing.Point(932, 546);
            this.lResultOfTotalPrice.Name = "lResultOfTotalPrice";
            this.lResultOfTotalPrice.Size = new System.Drawing.Size(56, 62);
            this.lResultOfTotalPrice.TabIndex = 27;
            this.lResultOfTotalPrice.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(681, 563);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 29);
            this.label3.TabIndex = 26;
            this.label3.Text = "Totale Price :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(857, 546);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 62);
            this.label4.TabIndex = 28;
            this.label4.Text = "$ ";
            // 
            // bAddSamePizza
            // 
            this.bAddSamePizza.BackColor = System.Drawing.Color.Silver;
            this.bAddSamePizza.Location = new System.Drawing.Point(279, 441);
            this.bAddSamePizza.Name = "bAddSamePizza";
            this.bAddSamePizza.Size = new System.Drawing.Size(131, 79);
            this.bAddSamePizza.TabIndex = 29;
            this.bAddSamePizza.Text = "Add Same Pizze With Same Toppings";
            this.bAddSamePizza.UseVisualStyleBackColor = false;
            this.bAddSamePizza.Click += new System.EventHandler(this.bAddSamePizza_Click);
            // 
            // lNumberOfPizza
            // 
            this.lNumberOfPizza.AutoSize = true;
            this.lNumberOfPizza.Location = new System.Drawing.Point(818, 366);
            this.lNumberOfPizza.Name = "lNumberOfPizza";
            this.lNumberOfPizza.Size = new System.Drawing.Size(14, 16);
            this.lNumberOfPizza.TabIndex = 31;
            this.lNumberOfPizza.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(683, 366);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 16);
            this.label5.TabIndex = 30;
            this.label5.Text = "Number Of Pizza :";
            // 
            // PizzaOrder
            // 
            this.AcceptButton = this.bAdd;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1087, 621);
            this.Controls.Add(this.lNumberOfPizza);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.bAddSamePizza);
            this.Controls.Add(this.lResultOfTotalPrice);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.bAdd);
            this.Controls.Add(this.lPrice);
            this.Controls.Add(this.lResultOfToppings);
            this.Controls.Add(this.lTotalPrice);
            this.Controls.Add(this.lResultOfWhereToEat);
            this.Controls.Add(this.lResultofCrustType);
            this.Controls.Add(this.lCrustType);
            this.Controls.Add(this.lWhereToEat);
            this.Controls.Add(this.lToppings);
            this.Controls.Add(this.lResultOfSize);
            this.Controls.Add(this.lSize);
            this.Controls.Add(this.lOrderSummary);
            this.Controls.Add(this.bResetForm);
            this.Controls.Add(this.bOrderPizza);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.gbCrustType);
            this.Controls.Add(this.gpToppings);
            this.Controls.Add(this.gpSize);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DallarSin);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1105, 668);
            this.MinimumSize = new System.Drawing.Size(1105, 668);
            this.Name = "PizzaOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pizza Order";
            this.gpSize.ResumeLayout(false);
            this.gpSize.PerformLayout();
            this.gpToppings.ResumeLayout(false);
            this.gpToppings.PerformLayout();
            this.gbCrustType.ResumeLayout(false);
            this.gbCrustType.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpSize;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox gpToppings;
        private System.Windows.Forms.CheckBox cbOlives;
        private System.Windows.Forms.CheckBox cbGreenPeppers;
        private System.Windows.Forms.CheckBox cbOnion;
        private System.Windows.Forms.CheckBox cbMushrooms;
        private System.Windows.Forms.CheckBox cbTomatoes;
        private System.Windows.Forms.CheckBox cbExtraChees;
        private System.Windows.Forms.GroupBox gbCrustType;
        private System.Windows.Forms.RadioButton rbThickCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.Button bOrderPizza;
        private System.Windows.Forms.Button bResetForm;
        private System.Windows.Forms.Label lOrderSummary;
        private System.Windows.Forms.Label lSize;
        private System.Windows.Forms.Label lResultOfSize;
        private System.Windows.Forms.Label lToppings;
        private System.Windows.Forms.Label lWhereToEat;
        private System.Windows.Forms.Label lCrustType;
        private System.Windows.Forms.Label lResultofCrustType;
        private System.Windows.Forms.Label lResultOfWhereToEat;
        private System.Windows.Forms.Label lTotalPrice;
        private System.Windows.Forms.Label lPrice;
        private System.Windows.Forms.Label lResultOfToppings;
        private System.Windows.Forms.Label DallarSin;
        private System.Windows.Forms.Button bAdd;
        private System.Windows.Forms.Label lResultOfTotalPrice;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bAddSamePizza;
        private System.Windows.Forms.Label lNumberOfPizza;
        private System.Windows.Forms.Label label5;
    }
}