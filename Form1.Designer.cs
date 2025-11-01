namespace pizza
{
    partial class Form1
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
            this.grBoxSize = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.rbLarg = new System.Windows.Forms.RadioButton();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.grBoxCrust = new System.Windows.Forms.GroupBox();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.rbThinkCrust = new System.Windows.Forms.RadioButton();
            this.grBoxTopping = new System.Windows.Forms.GroupBox();
            this.chkGreenPeppars = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkTomatoes = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkExstraChees = new System.Windows.Forms.CheckBox();
            this.grBoxWherToEat = new System.Windows.Forms.GroupBox();
            this.RbEatIn = new System.Windows.Forms.RadioButton();
            this.rbEatOut = new System.Windows.Forms.RadioButton();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.btnRestForm = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lbSize = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbTopping = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbCrustType = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbWhereToEat = new System.Windows.Forms.Label();
            this.grBoxOrderSammery = new System.Windows.Forms.GroupBox();
            this.lbTotalPrice = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.grBoxSize.SuspendLayout();
            this.grBoxCrust.SuspendLayout();
            this.grBoxTopping.SuspendLayout();
            this.grBoxWherToEat.SuspendLayout();
            this.grBoxOrderSammery.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Haettenschweiler", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(146, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(484, 91);
            this.label1.TabIndex = 0;
            this.label1.Text = "MAKE YOUR PIZZA";
            // 
            // grBoxSize
            // 
            this.grBoxSize.Controls.Add(this.checkBox1);
            this.grBoxSize.Controls.Add(this.rbLarg);
            this.grBoxSize.Controls.Add(this.rbMeduim);
            this.grBoxSize.Controls.Add(this.rbSmall);
            this.grBoxSize.Location = new System.Drawing.Point(27, 118);
            this.grBoxSize.Name = "grBoxSize";
            this.grBoxSize.Size = new System.Drawing.Size(120, 138);
            this.grBoxSize.TabIndex = 1;
            this.grBoxSize.TabStop = false;
            this.grBoxSize.Text = "Size";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(406, 117);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(119, 21);
            this.checkBox1.TabIndex = 0;
            this.checkBox1.Text = "Green Peppars";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // rbLarg
            // 
            this.rbLarg.AutoSize = true;
            this.rbLarg.Location = new System.Drawing.Point(7, 101);
            this.rbLarg.Name = "rbLarg";
            this.rbLarg.Size = new System.Drawing.Size(56, 21);
            this.rbLarg.TabIndex = 2;
            this.rbLarg.TabStop = true;
            this.rbLarg.Tag = "30";
            this.rbLarg.Text = "Larg";
            this.rbLarg.UseVisualStyleBackColor = true;
            this.rbLarg.CheckedChanged += new System.EventHandler(this.rbLarg_CheckedChanged);
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.Location = new System.Drawing.Point(5, 64);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(76, 21);
            this.rbMeduim.TabIndex = 1;
            this.rbMeduim.TabStop = true;
            this.rbMeduim.Tag = "20";
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.rbMeduim_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(7, 24);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(60, 21);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "10";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // grBoxCrust
            // 
            this.grBoxCrust.Controls.Add(this.rbThinCrust);
            this.grBoxCrust.Controls.Add(this.rbThinkCrust);
            this.grBoxCrust.Location = new System.Drawing.Point(27, 288);
            this.grBoxCrust.Name = "grBoxCrust";
            this.grBoxCrust.Size = new System.Drawing.Size(120, 100);
            this.grBoxCrust.TabIndex = 2;
            this.grBoxCrust.TabStop = false;
            this.grBoxCrust.Text = "Crust Type";
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Location = new System.Drawing.Point(6, 73);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(92, 21);
            this.rbThinCrust.TabIndex = 0;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "10";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // rbThinkCrust
            // 
            this.rbThinkCrust.AutoSize = true;
            this.rbThinkCrust.Location = new System.Drawing.Point(7, 36);
            this.rbThinkCrust.Name = "rbThinkCrust";
            this.rbThinkCrust.Size = new System.Drawing.Size(99, 21);
            this.rbThinkCrust.TabIndex = 0;
            this.rbThinkCrust.TabStop = true;
            this.rbThinkCrust.Tag = "0";
            this.rbThinkCrust.Text = "Think Crust";
            this.rbThinkCrust.UseVisualStyleBackColor = true;
            this.rbThinkCrust.CheckedChanged += new System.EventHandler(this.rbThinkCrust_CheckedChanged);
            // 
            // grBoxTopping
            // 
            this.grBoxTopping.Controls.Add(this.chkGreenPeppars);
            this.grBoxTopping.Controls.Add(this.chkOlives);
            this.grBoxTopping.Controls.Add(this.chkOnion);
            this.grBoxTopping.Controls.Add(this.chkTomatoes);
            this.grBoxTopping.Controls.Add(this.chkMushrooms);
            this.grBoxTopping.Controls.Add(this.chkExstraChees);
            this.grBoxTopping.Location = new System.Drawing.Point(279, 118);
            this.grBoxTopping.Name = "grBoxTopping";
            this.grBoxTopping.Size = new System.Drawing.Size(264, 145);
            this.grBoxTopping.TabIndex = 3;
            this.grBoxTopping.TabStop = false;
            this.grBoxTopping.Text = "Topping";
            this.grBoxTopping.Enter += new System.EventHandler(this.grBoxTopping_Enter);
            // 
            // chkGreenPeppars
            // 
            this.chkGreenPeppars.AutoSize = true;
            this.chkGreenPeppars.Location = new System.Drawing.Point(143, 117);
            this.chkGreenPeppars.Name = "chkGreenPeppars";
            this.chkGreenPeppars.Size = new System.Drawing.Size(119, 21);
            this.chkGreenPeppars.TabIndex = 0;
            this.chkGreenPeppars.Tag = "5";
            this.chkGreenPeppars.Text = "Green Peppars";
            this.chkGreenPeppars.UseVisualStyleBackColor = true;
            this.chkGreenPeppars.CheckedChanged += new System.EventHandler(this.chkGreenPeppars_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Location = new System.Drawing.Point(143, 78);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(65, 21);
            this.chkOlives.TabIndex = 0;
            this.chkOlives.Tag = "5";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkOnion
            // 
            this.chkOnion.AutoSize = true;
            this.chkOnion.Location = new System.Drawing.Point(143, 36);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(66, 21);
            this.chkOnion.TabIndex = 0;
            this.chkOnion.Tag = "5";
            this.chkOnion.Text = "Onion";
            this.chkOnion.UseVisualStyleBackColor = true;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);
            // 
            // chkTomatoes
            // 
            this.chkTomatoes.AutoSize = true;
            this.chkTomatoes.Location = new System.Drawing.Point(6, 117);
            this.chkTomatoes.Name = "chkTomatoes";
            this.chkTomatoes.Size = new System.Drawing.Size(91, 21);
            this.chkTomatoes.TabIndex = 0;
            this.chkTomatoes.Tag = "5";
            this.chkTomatoes.Text = "Tomatoes";
            this.chkTomatoes.UseVisualStyleBackColor = true;
            this.chkTomatoes.CheckedChanged += new System.EventHandler(this.chkTomatoes_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.Location = new System.Drawing.Point(6, 78);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(101, 21);
            this.chkMushrooms.TabIndex = 0;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkExstraChees
            // 
            this.chkExstraChees.AutoSize = true;
            this.chkExstraChees.Location = new System.Drawing.Point(6, 36);
            this.chkExstraChees.Name = "chkExstraChees";
            this.chkExstraChees.Size = new System.Drawing.Size(110, 21);
            this.chkExstraChees.TabIndex = 0;
            this.chkExstraChees.Tag = "5";
            this.chkExstraChees.Text = "Exstra Chees";
            this.chkExstraChees.UseVisualStyleBackColor = true;
            this.chkExstraChees.CheckedChanged += new System.EventHandler(this.chkExstraChees_CheckedChanged);
            // 
            // grBoxWherToEat
            // 
            this.grBoxWherToEat.Controls.Add(this.RbEatIn);
            this.grBoxWherToEat.Controls.Add(this.rbEatOut);
            this.grBoxWherToEat.Location = new System.Drawing.Point(279, 288);
            this.grBoxWherToEat.Name = "grBoxWherToEat";
            this.grBoxWherToEat.Size = new System.Drawing.Size(200, 43);
            this.grBoxWherToEat.TabIndex = 4;
            this.grBoxWherToEat.TabStop = false;
            this.grBoxWherToEat.Text = "Where to eat";
            // 
            // RbEatIn
            // 
            this.RbEatIn.AutoSize = true;
            this.RbEatIn.Location = new System.Drawing.Point(6, 23);
            this.RbEatIn.Name = "RbEatIn";
            this.RbEatIn.Size = new System.Drawing.Size(65, 21);
            this.RbEatIn.TabIndex = 2;
            this.RbEatIn.TabStop = true;
            this.RbEatIn.Text = "Eat In";
            this.RbEatIn.UseVisualStyleBackColor = true;
            this.RbEatIn.CheckedChanged += new System.EventHandler(this.RbEatIn_CheckedChanged);
            // 
            // rbEatOut
            // 
            this.rbEatOut.AutoSize = true;
            this.rbEatOut.Location = new System.Drawing.Point(118, 23);
            this.rbEatOut.Name = "rbEatOut";
            this.rbEatOut.Size = new System.Drawing.Size(76, 21);
            this.rbEatOut.TabIndex = 2;
            this.rbEatOut.TabStop = true;
            this.rbEatOut.Text = "Eat Out";
            this.rbEatOut.UseVisualStyleBackColor = true;
            this.rbEatOut.CheckedChanged += new System.EventHandler(this.rbEatOut_CheckedChanged);
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.Location = new System.Drawing.Point(279, 391);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(101, 51);
            this.btnOrderPizza.TabIndex = 5;
            this.btnOrderPizza.Text = "Order Pizza";
            this.btnOrderPizza.UseVisualStyleBackColor = true;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // btnRestForm
            // 
            this.btnRestForm.Location = new System.Drawing.Point(413, 391);
            this.btnRestForm.Name = "btnRestForm";
            this.btnRestForm.Size = new System.Drawing.Size(101, 51);
            this.btnRestForm.TabIndex = 5;
            this.btnRestForm.Text = "Rest Form";
            this.btnRestForm.UseVisualStyleBackColor = true;
            this.btnRestForm.Click += new System.EventHandler(this.btnRestForm_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "Size:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbSize
            // 
            this.lbSize.AutoSize = true;
            this.lbSize.Location = new System.Drawing.Point(59, 40);
            this.lbSize.Name = "lbSize";
            this.lbSize.Size = new System.Drawing.Size(42, 17);
            this.lbSize.TabIndex = 8;
            this.lbSize.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(19, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 18);
            this.label4.TabIndex = 9;
            this.label4.Text = "Topping";
            // 
            // lbTopping
            // 
            this.lbTopping.AutoSize = true;
            this.lbTopping.Location = new System.Drawing.Point(92, 82);
            this.lbTopping.Name = "lbTopping";
            this.lbTopping.Size = new System.Drawing.Size(42, 17);
            this.lbTopping.TabIndex = 10;
            this.lbTopping.Text = "label3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 18);
            this.label3.TabIndex = 11;
            this.label3.Text = "Crust type";
            // 
            // lbCrustType
            // 
            this.lbCrustType.AutoSize = true;
            this.lbCrustType.Location = new System.Drawing.Point(108, 127);
            this.lbCrustType.Name = "lbCrustType";
            this.lbCrustType.Size = new System.Drawing.Size(42, 17);
            this.lbCrustType.TabIndex = 12;
            this.lbCrustType.Text = "label5";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 18);
            this.label5.TabIndex = 13;
            this.label5.Text = "Where to eat";
            // 
            // lbWhereToEat
            // 
            this.lbWhereToEat.AutoSize = true;
            this.lbWhereToEat.Location = new System.Drawing.Point(115, 162);
            this.lbWhereToEat.Name = "lbWhereToEat";
            this.lbWhereToEat.Size = new System.Drawing.Size(42, 17);
            this.lbWhereToEat.TabIndex = 14;
            this.lbWhereToEat.Text = "label6";
            // 
            // grBoxOrderSammery
            // 
            this.grBoxOrderSammery.Controls.Add(this.lbTotalPrice);
            this.grBoxOrderSammery.Controls.Add(this.label6);
            this.grBoxOrderSammery.Controls.Add(this.lbWhereToEat);
            this.grBoxOrderSammery.Controls.Add(this.label5);
            this.grBoxOrderSammery.Controls.Add(this.lbCrustType);
            this.grBoxOrderSammery.Controls.Add(this.label3);
            this.grBoxOrderSammery.Controls.Add(this.lbTopping);
            this.grBoxOrderSammery.Controls.Add(this.label4);
            this.grBoxOrderSammery.Controls.Add(this.lbSize);
            this.grBoxOrderSammery.Controls.Add(this.label2);
            this.grBoxOrderSammery.Location = new System.Drawing.Point(630, 118);
            this.grBoxOrderSammery.Name = "grBoxOrderSammery";
            this.grBoxOrderSammery.Size = new System.Drawing.Size(219, 264);
            this.grBoxOrderSammery.TabIndex = 7;
            this.grBoxOrderSammery.TabStop = false;
            this.grBoxOrderSammery.Text = "Order Sammery";
            // 
            // lbTotalPrice
            // 
            this.lbTotalPrice.AutoSize = true;
            this.lbTotalPrice.Location = new System.Drawing.Point(95, 206);
            this.lbTotalPrice.Name = "lbTotalPrice";
            this.lbTotalPrice.Size = new System.Drawing.Size(42, 17);
            this.lbTotalPrice.TabIndex = 16;
            this.lbTotalPrice.Text = "label7";
            this.lbTotalPrice.Click += new System.EventHandler(this.lbTotalPrice_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 206);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 17);
            this.label6.TabIndex = 15;
            this.label6.Text = "label6";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 483);
            this.Controls.Add(this.grBoxOrderSammery);
            this.Controls.Add(this.btnRestForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.grBoxWherToEat);
            this.Controls.Add(this.grBoxTopping);
            this.Controls.Add(this.grBoxCrust);
            this.Controls.Add(this.grBoxSize);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Pizza Order";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grBoxSize.ResumeLayout(false);
            this.grBoxSize.PerformLayout();
            this.grBoxCrust.ResumeLayout(false);
            this.grBoxCrust.PerformLayout();
            this.grBoxTopping.ResumeLayout(false);
            this.grBoxTopping.PerformLayout();
            this.grBoxWherToEat.ResumeLayout(false);
            this.grBoxWherToEat.PerformLayout();
            this.grBoxOrderSammery.ResumeLayout(false);
            this.grBoxOrderSammery.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grBoxSize;
        private System.Windows.Forms.RadioButton rbLarg;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox grBoxCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.RadioButton rbThinkCrust;
        private System.Windows.Forms.GroupBox grBoxTopping;
        private System.Windows.Forms.CheckBox chkGreenPeppars;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.CheckBox chkTomatoes;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkExstraChees;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.GroupBox grBoxWherToEat;
        private System.Windows.Forms.RadioButton RbEatIn;
        private System.Windows.Forms.RadioButton rbEatOut;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button btnRestForm;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbSize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbTopping;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbCrustType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbWhereToEat;
        private System.Windows.Forms.GroupBox grBoxOrderSammery;
        private System.Windows.Forms.Label lbTotalPrice;
        private System.Windows.Forms.Label label6;
    }
}

