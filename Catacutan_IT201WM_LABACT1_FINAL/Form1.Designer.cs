namespace Catacutan_IT201WM_LABACT1_FINAL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Controls ──────────────────────────────────────────────
            this.grpRegistration   = new System.Windows.Forms.GroupBox();
            this.lblPlate          = new System.Windows.Forms.Label();
            this.txtPlate          = new System.Windows.Forms.TextBox();
            this.lblVehicleType    = new System.Windows.Forms.Label();
            this.cmbVehicleType    = new System.Windows.Forms.ComboBox();
            this.lblHours          = new System.Windows.Forms.Label();
            this.txtHours          = new System.Windows.Forms.TextBox();
            this.lblAssignedSlot   = new System.Windows.Forms.Label();
            this.txtAssignedSlot   = new System.Windows.Forms.TextBox();
            this.grpActions        = new System.Windows.Forms.GroupBox();
            this.btnRegister       = new System.Windows.Forms.Button();
            this.btnUpdateStatus   = new System.Windows.Forms.Button();

            this.grpParking        = new System.Windows.Forms.GroupBox();
            this.panelSlots        = new System.Windows.Forms.Panel();

            this.grpTransaction    = new System.Windows.Forms.GroupBox();
            this.lblLTPlate        = new System.Windows.Forms.Label();
            this.lblTPlate         = new System.Windows.Forms.Label();
            this.lblLTType         = new System.Windows.Forms.Label();
            this.lblTType          = new System.Windows.Forms.Label();
            this.lblLTDuration     = new System.Windows.Forms.Label();
            this.lblTDuration      = new System.Windows.Forms.Label();
            this.lblLTSlot         = new System.Windows.Forms.Label();
            this.lblTSlot          = new System.Windows.Forms.Label();
            this.lblLTOvertime     = new System.Windows.Forms.Label();
            this.lblTOvertime      = new System.Windows.Forms.Label();

            this.grpFee            = new System.Windows.Forms.GroupBox();
            this.lblLFStd          = new System.Windows.Forms.Label();
            this.lblFStd           = new System.Windows.Forms.Label();
            this.lblLFService      = new System.Windows.Forms.Label();
            this.lblFService       = new System.Windows.Forms.Label();
            this.lblLFTotal        = new System.Windows.Forms.Label();
            this.lblFTotal         = new System.Windows.Forms.Label();

            this.grpPayment        = new System.Windows.Forms.GroupBox();
            this.lblLDiscount      = new System.Windows.Forms.Label();
            this.cmbDiscount       = new System.Windows.Forms.ComboBox();
            this.lblLPayAmount     = new System.Windows.Forms.Label();
            this.txtPayAmount      = new System.Windows.Forms.TextBox();
            this.lblLChange        = new System.Windows.Forms.Label();
            this.lblChange         = new System.Windows.Forms.Label();
            this.txtReceipt        = new System.Windows.Forms.RichTextBox();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.btnGenerateReceipt= new System.Windows.Forms.Button();
            this.btnClearForm      = new System.Windows.Forms.Button();

            System.Drawing.Font baseFont = new System.Drawing.Font("Segoe UI", 9f);
            System.Drawing.Font boldFont = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            // ── FORM ──────────────────────────────────────────────────
            this.Text = "Smart Parking Management System";
            this.Size = new System.Drawing.Size(980, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Font = baseFont;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ── COL 1: Vehicle Registration ───────────────────────────
            this.grpRegistration.Text = "Vehicle Registration";
            this.grpRegistration.Location = new System.Drawing.Point(8, 8);
            this.grpRegistration.Size = new System.Drawing.Size(170, 230);
            this.grpRegistration.Font = baseFont;

            // Plate field (y=20)
            this.lblPlate.Text = "Plate Number";
            this.lblPlate.Location = new System.Drawing.Point(8, 20);
            this.lblPlate.Size = new System.Drawing.Size(150, 16);
            this.lblPlate.Font = baseFont;
            this.txtPlate.Location = new System.Drawing.Point(8, 38);
            this.txtPlate.Size = new System.Drawing.Size(150, 22);
            this.txtPlate.Font = baseFont;
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;

            // Vehicle Type field (y=68)
            this.lblVehicleType.Text = "Vehicle Type";
            this.lblVehicleType.Location = new System.Drawing.Point(8, 68);
            this.lblVehicleType.Size = new System.Drawing.Size(150, 16);
            this.lblVehicleType.Font = baseFont;
            this.cmbVehicleType.Location = new System.Drawing.Point(8, 86);
            this.cmbVehicleType.Size = new System.Drawing.Size(150, 22);
            this.cmbVehicleType.Font = baseFont;
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.Items.AddRange(new object[] { "Car", "Motorcycle", "Van" });
            this.cmbVehicleType.SelectedIndex = 0;

            // Hours field (y=116)
            this.lblHours.Text = "Hours Parked";
            this.lblHours.Location = new System.Drawing.Point(8, 116);
            this.lblHours.Size = new System.Drawing.Size(150, 16);
            this.lblHours.Font = baseFont;
            this.txtHours.Location = new System.Drawing.Point(8, 134);
            this.txtHours.Size = new System.Drawing.Size(150, 22);
            this.txtHours.Font = baseFont;

            // Assigned Slot field (y=164)
            this.lblAssignedSlot.Text = "Assigned Slot";
            this.lblAssignedSlot.Location = new System.Drawing.Point(8, 164);
            this.lblAssignedSlot.Size = new System.Drawing.Size(150, 16);
            this.lblAssignedSlot.Font = baseFont;
            this.txtAssignedSlot.Location = new System.Drawing.Point(8, 182);
            this.txtAssignedSlot.Size = new System.Drawing.Size(150, 22);
            this.txtAssignedSlot.Font = baseFont;

            this.grpRegistration.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPlate, this.txtPlate, this.lblVehicleType, this.cmbVehicleType,
                this.lblHours, this.txtHours, this.lblAssignedSlot, this.txtAssignedSlot
            });

            // ── Actions Group ────────────────────────────────────────
            this.grpActions.Text = "Actions";
            this.grpActions.Location = new System.Drawing.Point(8, 246);
            this.grpActions.Size = new System.Drawing.Size(170, 90);
            this.grpActions.Font = baseFont;

            this.btnRegister.Text = "Register Vehicle";
            this.btnRegister.Location = new System.Drawing.Point(8, 20);
            this.btnRegister.Size = new System.Drawing.Size(150, 28);
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnRegister.Font = baseFont;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.Location = new System.Drawing.Point(8, 54);
            this.btnUpdateStatus.Size = new System.Drawing.Size(150, 28);
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnUpdateStatus.Font = baseFont;
            this.btnUpdateStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);

            this.grpActions.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnRegister, this.btnUpdateStatus
            });

            // ── COL 2: Parking Status ─────────────────────────────────
            this.grpParking.Text = "Parking Status";
            this.grpParking.Location = new System.Drawing.Point(190, 8);
            this.grpParking.Size = new System.Drawing.Size(295, 328);
            this.grpParking.Font = baseFont;

            this.panelSlots.Location = new System.Drawing.Point(8, 18);
            this.panelSlots.Size = new System.Drawing.Size(278, 300);
            this.panelSlots.AutoScroll = false;
            this.grpParking.Controls.Add(this.panelSlots);

            // ── COL 3: Current Transaction ──────────────────────────
            this.grpTransaction.Text = "Current Transaction";
            this.grpTransaction.Location = new System.Drawing.Point(496, 8);
            this.grpTransaction.Size = new System.Drawing.Size(210, 170);
            this.grpTransaction.Font = baseFont;

            // Transaction row 1: Plate Number (y=22)
            this.lblLTPlate.Text = "Plate Number";
            this.lblLTPlate.Location = new System.Drawing.Point(8, 22);
            this.lblLTPlate.Size = new System.Drawing.Size(100, 18);
            this.lblLTPlate.Font = baseFont;
            this.lblTPlate.Text = "";
            this.lblTPlate.Location = new System.Drawing.Point(115, 22);
            this.lblTPlate.Size = new System.Drawing.Size(90, 18);
            this.lblTPlate.Font = boldFont;

            // Transaction row 2: Vehicle Info (y=50)
            this.lblLTType.Text = "Vehicle Info";
            this.lblLTType.Location = new System.Drawing.Point(8, 50);
            this.lblLTType.Size = new System.Drawing.Size(100, 18);
            this.lblLTType.Font = baseFont;
            this.lblTType.Text = "";
            this.lblTType.Location = new System.Drawing.Point(115, 50);
            this.lblTType.Size = new System.Drawing.Size(90, 18);
            this.lblTType.Font = boldFont;

            // Transaction row 3: Duration (y=78)
            this.lblLTDuration.Text = "Duration";
            this.lblLTDuration.Location = new System.Drawing.Point(8, 78);
            this.lblLTDuration.Size = new System.Drawing.Size(100, 18);
            this.lblLTDuration.Font = baseFont;
            this.lblTDuration.Text = "";
            this.lblTDuration.Location = new System.Drawing.Point(115, 78);
            this.lblTDuration.Size = new System.Drawing.Size(90, 18);
            this.lblTDuration.Font = boldFont;

            // Transaction row 4: Slot (y=106)
            this.lblLTSlot.Text = "Slot";
            this.lblLTSlot.Location = new System.Drawing.Point(8, 106);
            this.lblLTSlot.Size = new System.Drawing.Size(100, 18);
            this.lblLTSlot.Font = baseFont;
            this.lblTSlot.Text = "";
            this.lblTSlot.Location = new System.Drawing.Point(115, 106);
            this.lblTSlot.Size = new System.Drawing.Size(90, 18);
            this.lblTSlot.Font = boldFont;

            // Transaction row 5: Overtime Fee (y=134)
            this.lblLTOvertime.Text = "Overtime Fee";
            this.lblLTOvertime.Location = new System.Drawing.Point(8, 134);
            this.lblLTOvertime.Size = new System.Drawing.Size(100, 18);
            this.lblLTOvertime.Font = baseFont;
            this.lblTOvertime.Text = "";
            this.lblTOvertime.Location = new System.Drawing.Point(115, 134);
            this.lblTOvertime.Size = new System.Drawing.Size(90, 18);
            this.lblTOvertime.Font = boldFont;

            this.grpTransaction.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLTPlate, this.lblTPlate, this.lblLTType, this.lblTType, this.lblLTDuration, this.lblTDuration,
                this.lblLTSlot, this.lblTSlot, this.lblLTOvertime, this.lblTOvertime
            });

            // ── COL 3: Fee Calculation ──────────────────────────────
            this.grpFee.Text = "Fee Calculation";
            this.grpFee.Location = new System.Drawing.Point(496, 186);
            this.grpFee.Size = new System.Drawing.Size(210, 100);
            this.grpFee.Font = baseFont;

            // Fee row 1: Standard Fee (y=22)
            this.lblLFStd.Text = "Standard Fee";
            this.lblLFStd.Location = new System.Drawing.Point(8, 22);
            this.lblLFStd.Size = new System.Drawing.Size(100, 18);
            this.lblLFStd.Font = baseFont;
            this.lblFStd.Text = "";
            this.lblFStd.Location = new System.Drawing.Point(115, 22);
            this.lblFStd.Size = new System.Drawing.Size(90, 18);
            this.lblFStd.Font = boldFont;

            // Fee row 2: Service Charge (y=48)
            this.lblLFService.Text = "Service Charge";
            this.lblLFService.Location = new System.Drawing.Point(8, 48);
            this.lblLFService.Size = new System.Drawing.Size(100, 18);
            this.lblLFService.Font = baseFont;
            this.lblFService.Text = "P20";
            this.lblFService.Location = new System.Drawing.Point(115, 48);
            this.lblFService.Size = new System.Drawing.Size(90, 18);
            this.lblFService.Font = boldFont;

            // Fee row 3: Total (y=74)
            this.lblLFTotal.Text = "Total";
            this.lblLFTotal.Location = new System.Drawing.Point(8, 74);
            this.lblLFTotal.Size = new System.Drawing.Size(100, 18);
            this.lblLFTotal.Font = baseFont;
            this.lblFTotal.Text = "";
            this.lblFTotal.Location = new System.Drawing.Point(115, 74);
            this.lblFTotal.Size = new System.Drawing.Size(90, 18);
            this.lblFTotal.Font = boldFont;

            this.grpFee.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLFStd, this.lblFStd, this.lblLFService, this.lblFService, this.lblLFTotal, this.lblFTotal
            });

            // ── COL 4: Payments and Receipts ──────────────────────────
            this.grpPayment.Text = "Payments and Receipts";
            this.grpPayment.Location = new System.Drawing.Point(718, 8);
            this.grpPayment.Size = new System.Drawing.Size(240, 488);
            this.grpPayment.Font = baseFont;

            // Discount row (y=22)
            this.lblLDiscount.Text = "Discount";
            this.lblLDiscount.Location = new System.Drawing.Point(8, 22);
            this.lblLDiscount.Size = new System.Drawing.Size(80, 18);
            this.lblLDiscount.Font = baseFont;
            this.cmbDiscount.Location = new System.Drawing.Point(95, 20);
            this.cmbDiscount.Size = new System.Drawing.Size(136, 22);
            this.cmbDiscount.Font = baseFont;
            this.cmbDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscount.Items.AddRange(new object[] { "None", "Employee", "Senior Citizen" });
            this.cmbDiscount.SelectedIndex = 0;

            // Pay Amount row (y=52)
            this.lblLPayAmount.Text = "Pay Amount";
            this.lblLPayAmount.Location = new System.Drawing.Point(8, 52);
            this.lblLPayAmount.Size = new System.Drawing.Size(80, 18);
            this.lblLPayAmount.Font = baseFont;
            this.txtPayAmount.Location = new System.Drawing.Point(95, 50);
            this.txtPayAmount.Size = new System.Drawing.Size(136, 22);
            this.txtPayAmount.Font = baseFont;

            // Change row (y=82)
            this.lblLChange.Text = "Change";
            this.lblLChange.Location = new System.Drawing.Point(8, 82);
            this.lblLChange.Size = new System.Drawing.Size(80, 18);
            this.lblLChange.Font = baseFont;
            this.lblChange.Text = "0";
            this.lblChange.Location = new System.Drawing.Point(95, 82);
            this.lblChange.Size = new System.Drawing.Size(136, 18);
            this.lblChange.Font = boldFont;

            // Receipt text box (y=116)
            this.txtReceipt.Location = new System.Drawing.Point(8, 116);
            this.txtReceipt.Size = new System.Drawing.Size(222, 210);
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.Font = new System.Drawing.Font("Courier New", 8f);
            this.txtReceipt.BackColor = System.Drawing.Color.White;

            // Process Payment button (y=334)
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.Location = new System.Drawing.Point(8, 334);
            this.btnProcessPayment.Size = new System.Drawing.Size(222, 28);
            this.btnProcessPayment.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnProcessPayment.Font = baseFont;
            this.btnProcessPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcessPayment.BackColor = System.Drawing.Color.FromArgb(210, 225, 255);
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);

            // Generate Receipt button (y=366)
            this.btnGenerateReceipt.Text = "Generate Receipt";
            this.btnGenerateReceipt.Location = new System.Drawing.Point(8, 366);
            this.btnGenerateReceipt.Size = new System.Drawing.Size(222, 28);
            this.btnGenerateReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnGenerateReceipt.Font = baseFont;
            this.btnGenerateReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReceipt.Click += new System.EventHandler(this.btnGenerateReceipt_Click);

            // Clear Form button (y=398)
            this.btnClearForm.Text = "Clear Form";
            this.btnClearForm.Location = new System.Drawing.Point(8, 398);
            this.btnClearForm.Size = new System.Drawing.Size(222, 28);
            this.btnClearForm.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnClearForm.Font = baseFont;
            this.btnClearForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearForm.Click += new System.EventHandler(this.btnClearForm_Click);

            this.grpPayment.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLDiscount, this.cmbDiscount, this.lblLPayAmount, this.txtPayAmount,
                this.lblLChange, this.lblChange, this.txtReceipt,
                this.btnProcessPayment, this.btnGenerateReceipt, this.btnClearForm
            });

            // ── Add all to Form ───────────────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.grpRegistration, this.grpActions, this.grpParking, this.grpTransaction, this.grpFee, this.grpPayment
            });

            this.ResumeLayout(false);
        }

        // ── Field declarations ─────────────────────────────────────────
        private System.Windows.Forms.GroupBox grpRegistration, grpActions, grpParking, grpTransaction, grpFee, grpPayment;
        private System.Windows.Forms.Label lblPlate, lblVehicleType, lblHours, lblAssignedSlot;
        private System.Windows.Forms.TextBox txtPlate, txtHours, txtAssignedSlot;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.Button btnRegister, btnUpdateStatus;
        private System.Windows.Forms.Panel panelSlots;
        private System.Windows.Forms.Label lblLTPlate, lblTPlate, lblLTType, lblTType;
        private System.Windows.Forms.Label lblLTDuration, lblTDuration, lblLTSlot, lblTSlot;
        private System.Windows.Forms.Label lblLTOvertime, lblTOvertime;
        private System.Windows.Forms.Label lblLFStd, lblFStd, lblLFService, lblFService, lblLFTotal, lblFTotal;
        private System.Windows.Forms.Label lblLDiscount, lblLPayAmount, lblLChange, lblChange;
        private System.Windows.Forms.ComboBox cmbDiscount;
        private System.Windows.Forms.TextBox txtPayAmount;
        private System.Windows.Forms.RichTextBox txtReceipt;
        private System.Windows.Forms.Button btnProcessPayment, btnGenerateReceipt, btnClearForm;
    }
}
