namespace Quiz_03_flowchart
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
            bonkButton = new Button();
            OutputLabel = new Label();
            inputAnwser = new TextBox();
            scoreOutput = new Label();
            SuspendLayout();
            // 
            // bonkButton
            // 
            bonkButton.Location = new Point(194, 266);
            bonkButton.Name = "bonkButton";
            bonkButton.Size = new Size(355, 81);
            bonkButton.TabIndex = 0;
            bonkButton.Text = "Bonk";
            bonkButton.UseVisualStyleBackColor = true;
            bonkButton.Click += bonkButton_Click;
            // 
            // OutputLabel
            // 
            OutputLabel.Location = new Point(194, 45);
            OutputLabel.Name = "OutputLabel";
            OutputLabel.Size = new Size(355, 94);
            OutputLabel.TabIndex = 1;
            OutputLabel.Text = "Bonk the Button!";
            OutputLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // inputAnwser
            // 
            inputAnwser.Location = new Point(308, 170);
            inputAnwser.Name = "inputAnwser";
            inputAnwser.Size = new Size(125, 27);
            inputAnwser.TabIndex = 2;
            inputAnwser.Visible = false;
            // 
            // scoreOutput
            // 
            scoreOutput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            scoreOutput.Location = new Point(308, 391);
            scoreOutput.Name = "scoreOutput";
            scoreOutput.Size = new Size(216, 39);
            scoreOutput.TabIndex = 3;
            scoreOutput.Text = "Score: 10";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(scoreOutput);
            Controls.Add(inputAnwser);
            Controls.Add(OutputLabel);
            Controls.Add(bonkButton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bonkButton;
        private Label OutputLabel;
        private TextBox inputAnwser;
        private Label scoreOutput;
    }
}
