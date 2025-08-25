namespace Practico4
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.TBDesde = new System.Windows.Forms.TextBox();
            this.TBHasta = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BGenerarFuncion = new System.Windows.Forms.Button();
            this.LBListaNumeros = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BTNrosPares = new System.Windows.Forms.Button();
            this.BTNrosImpares = new System.Windows.Forms.Button();
            this.BTNrosPrimos = new System.Windows.Forms.Button();
            this.CHARTNumeros = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.CHARTNumeros)).BeginInit();
            this.SuspendLayout();
            // 
            // TBDesde
            // 
            this.TBDesde.Location = new System.Drawing.Point(71, 57);
            this.TBDesde.Name = "TBDesde";
            this.TBDesde.Size = new System.Drawing.Size(100, 20);
            this.TBDesde.TabIndex = 0;
            this.TBDesde.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBChequearNro);
            // 
            // TBHasta
            // 
            this.TBHasta.Location = new System.Drawing.Point(71, 117);
            this.TBHasta.Name = "TBHasta";
            this.TBHasta.Size = new System.Drawing.Size(100, 20);
            this.TBHasta.TabIndex = 1;
            this.TBHasta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBChequearNro);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(9, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Desde";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(13, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Hasta";
            // 
            // BGenerarFuncion
            // 
            this.BGenerarFuncion.Location = new System.Drawing.Point(228, 54);
            this.BGenerarFuncion.Name = "BGenerarFuncion";
            this.BGenerarFuncion.Size = new System.Drawing.Size(104, 23);
            this.BGenerarFuncion.TabIndex = 4;
            this.BGenerarFuncion.Text = "Generar Funcion";
            this.BGenerarFuncion.UseVisualStyleBackColor = true;
            this.BGenerarFuncion.Click += new System.EventHandler(this.BTGenerarLista);
            // 
            // LBListaNumeros
            // 
            this.LBListaNumeros.FormattingEnabled = true;
            this.LBListaNumeros.Location = new System.Drawing.Point(366, 57);
            this.LBListaNumeros.Name = "LBListaNumeros";
            this.LBListaNumeros.Size = new System.Drawing.Size(51, 277);
            this.LBListaNumeros.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.Location = new System.Drawing.Point(507, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Lista de Numeros";
            // 
            // BTNrosPares
            // 
            this.BTNrosPares.Location = new System.Drawing.Point(228, 99);
            this.BTNrosPares.Name = "BTNrosPares";
            this.BTNrosPares.Size = new System.Drawing.Size(104, 23);
            this.BTNrosPares.TabIndex = 7;
            this.BTNrosPares.Text = "Numeros Pares";
            this.BTNrosPares.UseVisualStyleBackColor = true;
            this.BTNrosPares.Click += new System.EventHandler(this.BTGenerarListaPares);
            // 
            // BTNrosImpares
            // 
            this.BTNrosImpares.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.BTNrosImpares.Location = new System.Drawing.Point(228, 142);
            this.BTNrosImpares.Name = "BTNrosImpares";
            this.BTNrosImpares.Size = new System.Drawing.Size(104, 23);
            this.BTNrosImpares.TabIndex = 8;
            this.BTNrosImpares.Text = "Numeros Impares";
            this.BTNrosImpares.UseVisualStyleBackColor = true;
            this.BTNrosImpares.Click += new System.EventHandler(this.BTgenerarListaImpares);
            // 
            // BTNrosPrimos
            // 
            this.BTNrosPrimos.Location = new System.Drawing.Point(228, 184);
            this.BTNrosPrimos.Name = "BTNrosPrimos";
            this.BTNrosPrimos.Size = new System.Drawing.Size(104, 23);
            this.BTNrosPrimos.TabIndex = 9;
            this.BTNrosPrimos.Text = "Numeros Primos";
            this.BTNrosPrimos.UseVisualStyleBackColor = true;
            this.BTNrosPrimos.Click += new System.EventHandler(this.BTGenerarListaPrimos);
            // 
            // CHARTNumeros
            // 
            chartArea3.Name = "ChartArea1";
            this.CHARTNumeros.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.CHARTNumeros.Legends.Add(legend3);
            this.CHARTNumeros.Location = new System.Drawing.Point(449, 54);
            this.CHARTNumeros.Name = "CHARTNumeros";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.CHARTNumeros.Series.Add(series3);
            this.CHARTNumeros.Size = new System.Drawing.Size(326, 300);
            this.CHARTNumeros.TabIndex = 10;
            this.CHARTNumeros.Text = "Grafico serie de numeros";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CHARTNumeros);
            this.Controls.Add(this.BTNrosPrimos);
            this.Controls.Add(this.BTNrosImpares);
            this.Controls.Add(this.BTNrosPares);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LBListaNumeros);
            this.Controls.Add(this.BGenerarFuncion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TBHasta);
            this.Controls.Add(this.TBDesde);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.CHARTNumeros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TBDesde;
        private System.Windows.Forms.TextBox TBHasta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BGenerarFuncion;
        private System.Windows.Forms.ListBox LBListaNumeros;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BTNrosPares;
        private System.Windows.Forms.Button BTNrosImpares;
        private System.Windows.Forms.Button BTNrosPrimos;
        private System.Windows.Forms.DataVisualization.Charting.Chart CHARTNumeros;
    }
}

