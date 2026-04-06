namespace lab20
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelHP;
        private Label labelState;
        private Button buttonRestart;
        private System.Windows.Forms.Timer gameTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelHP = new Label();
            labelState = new Label();
            buttonRestart = new Button();
            gameTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();

            
            labelHP.AutoSize = true;
            labelHP.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelHP.Location = new Point(12, 9);
            labelHP.Name = "labelHP";
            labelHP.Size = new Size(67, 21);
            labelHP.TabIndex = 0;
            labelHP.Text = "HP: 100";

            
            labelState.AutoSize = true;
            labelState.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelState.Location = new Point(12, 39);
            labelState.Name = "labelState";
            labelState.Size = new Size(115, 21);
            labelState.TabIndex = 1;
            labelState.Text = "State: Normal";

            
            buttonRestart.Location = new Point(12, 72);
            buttonRestart.Name = "buttonRestart";
            buttonRestart.Size = new Size(100, 32);
            buttonRestart.TabIndex = 2;
            buttonRestart.Text = "Restart";
            buttonRestart.UseVisualStyleBackColor = true;
            buttonRestart.Click += buttonRestart_Click;
            buttonRestart.TabStop = false; 

           
            gameTimer.Interval = 20; 
            gameTimer.Tick += gameTimer_Tick;

            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1157, 566);
            Controls.Add(buttonRestart);
            Controls.Add(labelState);
            Controls.Add(labelHP);
            DoubleBuffered = true;
            KeyPreview = true; 
            Name = "Form1";
            Text = "State Pattern Game";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}