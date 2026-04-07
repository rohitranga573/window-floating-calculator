﻿namespace CalculatorApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private TextBox display;
    private Button buttonC;
    private Button buttonPlusMinus;
    private Button buttonPercent;
    private Button buttonDivide;
    private Button button7;
    private Button button8;
    private Button button9;
    private Button buttonMultiply;
    private Button button4;
    private Button button5;
    private Button button6;
    private Button buttonSubtract;
    private Button button1;
    private Button button2;
    private Button button3;
    private Button buttonAdd;
    private Button button0;
    private Button buttonDot;
    private Button buttonEquals;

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
        components = new System.ComponentModel.Container();
        this.display = new TextBox();
        this.buttonC = new Button();
        this.buttonPlusMinus = new Button();
        this.buttonPercent = new Button();
        this.buttonDivide = new Button();
        this.button7 = new Button();
        this.button8 = new Button();
        this.button9 = new Button();
        this.buttonMultiply = new Button();
        this.button4 = new Button();
        this.button5 = new Button();
        this.button6 = new Button();
        this.buttonSubtract = new Button();
        this.button1 = new Button();
        this.button2 = new Button();
        this.button3 = new Button();
        this.buttonAdd = new Button();
        this.button0 = new Button();
        this.buttonDot = new Button();
        this.buttonEquals = new Button();
        this.SuspendLayout();
        // 
        // display
        // 
        this.display.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
        this.display.Font = new Font("Segoe UI", 16F);
        this.display.Location = new Point(12, 12);
        this.display.ReadOnly = true;
        this.display.Size = new Size(260, 50);
        this.display.TabIndex = 0;
        this.display.TextAlign = HorizontalAlignment.Right;
        // 
        // buttonC
        // 
        this.buttonC.Location = new Point(12, 80);
        this.buttonC.Size = new Size(70, 50);
        this.buttonC.TabIndex = 1;
        this.buttonC.Text = "C";
        this.buttonC.UseVisualStyleBackColor = true;
        this.buttonC.Click += buttonC_Click;
        // 
        // buttonPlusMinus
        // 
        this.buttonPlusMinus.Location = new Point(92, 80);
        this.buttonPlusMinus.Size = new Size(70, 50);
        this.buttonPlusMinus.TabIndex = 2;
        this.buttonPlusMinus.Text = "+/-";
        this.buttonPlusMinus.UseVisualStyleBackColor = true;
        this.buttonPlusMinus.Click += buttonPlusMinus_Click;
        // 
        // buttonPercent
        // 
        this.buttonPercent.Location = new Point(172, 80);
        this.buttonPercent.Size = new Size(70, 50);
        this.buttonPercent.TabIndex = 3;
        this.buttonPercent.Text = "%";
        this.buttonPercent.UseVisualStyleBackColor = true;
        this.buttonPercent.Click += operatorButton_Click;
        // 
        // buttonDivide
        // 
        this.buttonDivide.Location = new Point(252, 80);
        this.buttonDivide.Size = new Size(70, 50);
        this.buttonDivide.TabIndex = 4;
        this.buttonDivide.Text = "/";
        this.buttonDivide.UseVisualStyleBackColor = true;
        this.buttonDivide.Click += operatorButton_Click;
        // 
        // button7
        // 
        this.button7.Location = new Point(12, 140);
        this.button7.Size = new Size(70, 50);
        this.button7.TabIndex = 5;
        this.button7.Text = "7";
        this.button7.UseVisualStyleBackColor = true;
        this.button7.Click += digitButton_Click;
        // 
        // button8
        // 
        this.button8.Location = new Point(92, 140);
        this.button8.Size = new Size(70, 50);
        this.button8.TabIndex = 6;
        this.button8.Text = "8";
        this.button8.UseVisualStyleBackColor = true;
        this.button8.Click += digitButton_Click;
        // 
        // button9
        // 
        this.button9.Location = new Point(172, 140);
        this.button9.Size = new Size(70, 50);
        this.button9.TabIndex = 7;
        this.button9.Text = "9";
        this.button9.UseVisualStyleBackColor = true;
        this.button9.Click += digitButton_Click;
        // 
        // buttonMultiply
        // 
        this.buttonMultiply.Location = new Point(252, 140);
        this.buttonMultiply.Size = new Size(70, 50);
        this.buttonMultiply.TabIndex = 8;
        this.buttonMultiply.Text = "*";
        this.buttonMultiply.UseVisualStyleBackColor = true;
        this.buttonMultiply.Click += operatorButton_Click;
        // 
        // button4
        // 
        this.button4.Location = new Point(12, 200);
        this.button4.Size = new Size(70, 50);
        this.button4.TabIndex = 9;
        this.button4.Text = "4";
        this.button4.UseVisualStyleBackColor = true;
        this.button4.Click += digitButton_Click;
        // 
        // button5
        // 
        this.button5.Location = new Point(92, 200);
        this.button5.Size = new Size(70, 50);
        this.button5.TabIndex = 10;
        this.button5.Text = "5";
        this.button5.UseVisualStyleBackColor = true;
        this.button5.Click += digitButton_Click;
        // 
        // button6
        // 
        this.button6.Location = new Point(172, 200);
        this.button6.Size = new Size(70, 50);
        this.button6.TabIndex = 11;
        this.button6.Text = "6";
        this.button6.UseVisualStyleBackColor = true;
        this.button6.Click += digitButton_Click;
        // 
        // buttonSubtract
        // 
        this.buttonSubtract.Location = new Point(252, 200);
        this.buttonSubtract.Size = new Size(70, 50);
        this.buttonSubtract.TabIndex = 12;
        this.buttonSubtract.Text = "-";
        this.buttonSubtract.UseVisualStyleBackColor = true;
        this.buttonSubtract.Click += operatorButton_Click;
        // 
        // button1
        // 
        this.button1.Location = new Point(12, 260);
        this.button1.Size = new Size(70, 50);
        this.button1.TabIndex = 13;
        this.button1.Text = "1";
        this.button1.UseVisualStyleBackColor = true;
        this.button1.Click += digitButton_Click;
        // 
        // button2
        // 
        this.button2.Location = new Point(92, 260);
        this.button2.Size = new Size(70, 50);
        this.button2.TabIndex = 14;
        this.button2.Text = "2";
        this.button2.UseVisualStyleBackColor = true;
        this.button2.Click += digitButton_Click;
        // 
        // button3
        // 
        this.button3.Location = new Point(172, 260);
        this.button3.Size = new Size(70, 50);
        this.button3.TabIndex = 15;
        this.button3.Text = "3";
        this.button3.UseVisualStyleBackColor = true;
        this.button3.Click += digitButton_Click;
        // 
        // buttonAdd
        // 
        this.buttonAdd.Location = new Point(252, 260);
        this.buttonAdd.Size = new Size(70, 50);
        this.buttonAdd.TabIndex = 16;
        this.buttonAdd.Text = "+";
        this.buttonAdd.UseVisualStyleBackColor = true;
        this.buttonAdd.Click += operatorButton_Click;
        // 
        // button0
        // 
        this.button0.Location = new Point(12, 320);
        this.button0.Size = new Size(150, 50);
        this.button0.TabIndex = 17;
        this.button0.Text = "0";
        this.button0.UseVisualStyleBackColor = true;
        this.button0.Click += digitButton_Click;
        // 
        // buttonDot
        // 
        this.buttonDot.Location = new Point(172, 320);
        this.buttonDot.Size = new Size(70, 50);
        this.buttonDot.TabIndex = 18;
        this.buttonDot.Text = ".";
        this.buttonDot.UseVisualStyleBackColor = true;
        this.buttonDot.Click += dotButton_Click;
        // 
        // buttonEquals
        // 
        this.buttonEquals.Location = new Point(252, 320);
        this.buttonEquals.Size = new Size(70, 50);
        this.buttonEquals.TabIndex = 19;
        this.buttonEquals.Text = "=";
        this.buttonEquals.UseVisualStyleBackColor = true;
        this.buttonEquals.Click += buttonEquals_Click;
        // 
        // Form1
        // 
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(300, 400);
        this.Controls.Add(this.display);
        this.Controls.Add(this.buttonC);
        this.Controls.Add(this.buttonPlusMinus);
        this.Controls.Add(this.buttonPercent);
        this.Controls.Add(this.buttonDivide);
        this.Controls.Add(this.button7);
        this.Controls.Add(this.button8);
        this.Controls.Add(this.button9);
        this.Controls.Add(this.buttonMultiply);
        this.Controls.Add(this.button4);
        this.Controls.Add(this.button5);
        this.Controls.Add(this.button6);
        this.Controls.Add(this.buttonSubtract);
        this.Controls.Add(this.button1);
        this.Controls.Add(this.button2);
        this.Controls.Add(this.button3);
        this.Controls.Add(this.buttonAdd);
        this.Controls.Add(this.button0);
        this.Controls.Add(this.buttonDot);
        this.Controls.Add(this.buttonEquals);
        this.Name = "Form1";
        this.Text = "Calculator";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion
}

