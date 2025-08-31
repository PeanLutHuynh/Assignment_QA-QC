namespace QuadraticEquationSolver.WinForms;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblEquation = new System.Windows.Forms.Label();
        this.lblA = new System.Windows.Forms.Label();
        this.txtA = new System.Windows.Forms.TextBox();
        this.lblB = new System.Windows.Forms.Label();
        this.txtB = new System.Windows.Forms.TextBox();
        this.lblC = new System.Windows.Forms.Label();
        this.txtC = new System.Windows.Forms.TextBox();
        this.btnSolve = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();
        this.lblResult = new System.Windows.Forms.Label();
        this.txtResult = new System.Windows.Forms.TextBox();
        this.groupBoxInput = new System.Windows.Forms.GroupBox();
        this.groupBoxOutput = new System.Windows.Forms.GroupBox();
        this.groupBoxInput.SuspendLayout();
        this.groupBoxOutput.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
        this.lblTitle.Location = new System.Drawing.Point(100, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(300, 26);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "GIẢI PHƯƠNG TRÌNH BẬC 2";
        // 
        // lblEquation
        // 
        this.lblEquation.AutoSize = true;
        this.lblEquation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        this.lblEquation.Location = new System.Drawing.Point(150, 60);
        this.lblEquation.Name = "lblEquation";
        this.lblEquation.Size = new System.Drawing.Size(200, 20);
        this.lblEquation.TabIndex = 1;
        this.lblEquation.Text = "ax² + bx + c = 0";
        // 
        // lblA
        // 
        this.lblA.AutoSize = true;
        this.lblA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblA.Location = new System.Drawing.Point(20, 30);
        this.lblA.Name = "lblA";
        this.lblA.Size = new System.Drawing.Size(80, 17);
        this.lblA.TabIndex = 2;
        this.lblA.Text = "Hệ số a:";
        // 
        // txtA
        // 
        this.txtA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtA.Location = new System.Drawing.Point(120, 27);
        this.txtA.Name = "txtA";
        this.txtA.Size = new System.Drawing.Size(200, 23);
        this.txtA.TabIndex = 3;
        // 
        // lblB
        // 
        this.lblB.AutoSize = true;
        this.lblB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblB.Location = new System.Drawing.Point(20, 70);
        this.lblB.Name = "lblB";
        this.lblB.Size = new System.Drawing.Size(80, 17);
        this.lblB.TabIndex = 4;
        this.lblB.Text = "Hệ số b:";
        // 
        // txtB
        // 
        this.txtB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtB.Location = new System.Drawing.Point(120, 67);
        this.txtB.Name = "txtB";
        this.txtB.Size = new System.Drawing.Size(200, 23);
        this.txtB.TabIndex = 5;
        // 
        // lblC
        // 
        this.lblC.AutoSize = true;
        this.lblC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblC.Location = new System.Drawing.Point(20, 110);
        this.lblC.Name = "lblC";
        this.lblC.Size = new System.Drawing.Size(80, 17);
        this.lblC.TabIndex = 6;
        this.lblC.Text = "Hệ số c:";
        // 
        // txtC
        // 
        this.txtC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtC.Location = new System.Drawing.Point(120, 107);
        this.txtC.Name = "txtC";
        this.txtC.Size = new System.Drawing.Size(200, 23);
        this.txtC.TabIndex = 7;
        // 
        // btnSolve
        // 
        this.btnSolve.BackColor = System.Drawing.Color.LightBlue;
        this.btnSolve.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSolve.Location = new System.Drawing.Point(120, 150);
        this.btnSolve.Name = "btnSolve";
        this.btnSolve.Size = new System.Drawing.Size(90, 35);
        this.btnSolve.TabIndex = 8;
        this.btnSolve.Text = "GIẢI";
        this.btnSolve.UseVisualStyleBackColor = false;
        this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);
        // 
        // btnClear
        // 
        this.btnClear.BackColor = System.Drawing.Color.LightCoral;
        this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnClear.Location = new System.Drawing.Point(230, 150);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(90, 35);
        this.btnClear.TabIndex = 9;
        this.btnClear.Text = "XÓA";
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        // 
        // lblResult
        // 
        this.lblResult.AutoSize = true;
        this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblResult.Location = new System.Drawing.Point(20, 30);
        this.lblResult.Name = "lblResult";
        this.lblResult.Size = new System.Drawing.Size(70, 17);
        this.lblResult.TabIndex = 10;
        this.lblResult.Text = "Kết quả:";
        // 
        // txtResult
        // 
        this.txtResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtResult.Location = new System.Drawing.Point(20, 60);
        this.txtResult.Multiline = true;
        this.txtResult.Name = "txtResult";
        this.txtResult.ReadOnly = true;
        this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtResult.Size = new System.Drawing.Size(420, 100);
        this.txtResult.TabIndex = 11;
        // 
        // groupBoxInput
        // 
        this.groupBoxInput.Controls.Add(this.lblA);
        this.groupBoxInput.Controls.Add(this.txtA);
        this.groupBoxInput.Controls.Add(this.lblB);
        this.groupBoxInput.Controls.Add(this.txtB);
        this.groupBoxInput.Controls.Add(this.lblC);
        this.groupBoxInput.Controls.Add(this.txtC);
        this.groupBoxInput.Controls.Add(this.btnSolve);
        this.groupBoxInput.Controls.Add(this.btnClear);
        this.groupBoxInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.groupBoxInput.Location = new System.Drawing.Point(30, 100);
        this.groupBoxInput.Name = "groupBoxInput";
        this.groupBoxInput.Size = new System.Drawing.Size(460, 200);
        this.groupBoxInput.TabIndex = 12;
        this.groupBoxInput.TabStop = false;
        this.groupBoxInput.Text = "Nhập hệ số";
        // 
        // groupBoxOutput
        // 
        this.groupBoxOutput.Controls.Add(this.lblResult);
        this.groupBoxOutput.Controls.Add(this.txtResult);
        this.groupBoxOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.groupBoxOutput.Location = new System.Drawing.Point(30, 320);
        this.groupBoxOutput.Name = "groupBoxOutput";
        this.groupBoxOutput.Size = new System.Drawing.Size(460, 180);
        this.groupBoxOutput.TabIndex = 13;
        this.groupBoxOutput.TabStop = false;
        this.groupBoxOutput.Text = "Kết quả";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.LightGray;
        this.ClientSize = new System.Drawing.Size(520, 520);
        this.Controls.Add(this.groupBoxOutput);
        this.Controls.Add(this.groupBoxInput);
        this.Controls.Add(this.lblEquation);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Giải Phương Trình Bậc 2";
        this.groupBoxInput.ResumeLayout(false);
        this.groupBoxInput.PerformLayout();
        this.groupBoxOutput.ResumeLayout(false);
        this.groupBoxOutput.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblEquation;
    private System.Windows.Forms.Label lblA;
    private System.Windows.Forms.TextBox txtA;
    private System.Windows.Forms.Label lblB;
    private System.Windows.Forms.TextBox txtB;
    private System.Windows.Forms.Label lblC;
    private System.Windows.Forms.TextBox txtC;
    private System.Windows.Forms.Button btnSolve;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.TextBox txtResult;
    private System.Windows.Forms.GroupBox groupBoxInput;
    private System.Windows.Forms.GroupBox groupBoxOutput;
}
