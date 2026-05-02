using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Catacutan_IT201WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        // Rows A-G, columns 1-5
        private readonly string[] ROWS = { "A", "B", "C", "D", "E", "F", "G" };
        private const int COLS = 5;
        private Dictionary<string, ParkingSlot> slots = new Dictionary<string, ParkingSlot>();
        private Dictionary<string, Button> slotButtons = new Dictionary<string, Button>();
        private Vehicle currentVehicle = null;

        public Form1()
        {
            InitializeComponent();
            InitializeSlots();
            BuildSlotGrid();
        }

        private void InitializeSlots()
        {
            slots.Clear();
            slotButtons.Clear();
            foreach (var row in ROWS)
                for (int c = 1; c <= COLS; c++)
                {
                    string id = row + c;
                    slots[id] = new ParkingSlot(id);
                }
        }

        private void BuildSlotGrid()
        {
            panelSlots.Controls.Clear();
            slotButtons.Clear();
            int bw = 46, bh = 30, gapX = 5, gapY = 5;
            for (int r = 0; r < ROWS.Length; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    string id = ROWS[r] + (c + 1);
                    Button btn = new Button();
                    btn.Text = id;
                    btn.Size = new Size(bw, bh);
                    btn.Location = new Point(c * (bw + gapX) + 5, r * (bh + gapY) + 5);
                    btn.BackColor = Color.Lime;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.DarkGreen;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
                    btn.Tag = id;
                    btn.Cursor = Cursors.Hand;
                    btn.Click += SlotBtn_Click;
                    panelSlots.Controls.Add(btn);
                    slotButtons[id] = btn;
                }
            }
        }

        private void SlotBtn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string id = btn.Tag.ToString();
            if (!slots[id].IsOccupied)
                txtAssignedSlot.Text = id;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.Trim().ToUpper();
            string slot  = txtAssignedSlot.Text.Trim().ToUpper();
            string vtype = cmbVehicleType.Text;

            if (string.IsNullOrEmpty(plate)) { MessageBox.Show("Enter plate number."); return; }
            if (!slots.ContainsKey(slot))    { MessageBox.Show("Enter a valid slot (e.g. A1, C3)."); return; }
            if (slots[slot].IsOccupied)      { MessageBox.Show($"Slot {slot} is already occupied by {slots[slot].OccupiedByPlate}."); return; }
            if (!double.TryParse(txtHours.Text, out double hours) || hours <= 0)
            { MessageBox.Show("Enter valid hours parked."); return; }

            bool hasDisc  = cmbDiscount.Text != "None";
            string discType = hasDisc ? cmbDiscount.Text : "None";

            currentVehicle = new Vehicle(plate, vtype, hours, slot, hasDisc, discType);
            slots[slot].Occupy(plate);
            RefreshSlotButton(slot);
            UpdateTransactionDisplay();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            UpdateTransactionDisplay();
        }

        private void UpdateTransactionDisplay()
        {
            if (currentVehicle == null) return;

            double rate    = currentVehicle.GetHourlyRate();
            double stdFee  = currentVehicle.ComputeStandardFee();
            double otFee   = currentVehicle.ComputeOvertimeFee();
            double baseFee = currentVehicle.ComputeBaseFee();
            double disc    = currentVehicle.ComputeDiscount(baseFee);
            double total   = currentVehicle.ComputeTotalFee();

            lblTPlate.Text    = currentVehicle.PlateNumber;
            lblTType.Text     = currentVehicle.VehicleType;
            lblTDuration.Text = currentVehicle.HoursParked + " hrs";
            lblTSlot.Text     = currentVehicle.SlotNumber;
            lblTOvertime.Text = "P" + otFee.ToString("F0");

            lblFStd.Text   = "P" + stdFee.ToString("F0");
            lblFTotal.Text = "P" + total.ToString("F0");
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (currentVehicle == null) { MessageBox.Show("Register a vehicle first."); return; }
            if (!double.TryParse(txtPayAmount.Text, out double pay)) { MessageBox.Show("Enter a valid pay amount."); return; }
            double total = currentVehicle.ComputeTotalFee();
            if (pay < total) { MessageBox.Show($"Insufficient. Total is P{total:F0}."); return; }
            lblChange.Text = (pay - total).ToString("F0");
            GenerateAndShowReceipt();
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            if (currentVehicle == null) { MessageBox.Show("Register a vehicle first."); return; }
            GenerateAndShowReceipt();
        }

        private void GenerateAndShowReceipt()
        {
            // Apply discount from dropdown at payment time
            currentVehicle.HasDiscount  = cmbDiscount.Text != "None";
            currentVehicle.DiscountType = cmbDiscount.Text == "None" ? "None" : cmbDiscount.Text;
            txtReceipt.Text = currentVehicle.GenerateReceipt();
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();
            txtReceipt.Clear();
            cmbVehicleType.SelectedIndex = 0;
            cmbDiscount.SelectedIndex = 0;
            lblTPlate.Text = lblTType.Text = lblTDuration.Text = lblTSlot.Text = lblTOvertime.Text = "";
            lblFStd.Text = lblFTotal.Text = "";
            lblChange.Text = "0";
            currentVehicle = null;
        }

        private void RefreshSlotButton(string id)
        {
            if (!slotButtons.ContainsKey(id)) return;
            Button btn = slotButtons[id];
            if (slots[id].IsOccupied)
            {
                btn.Text = slots[id].OccupiedByPlate.Length > 5
                    ? slots[id].OccupiedByPlate.Substring(0, 5)
                    : slots[id].OccupiedByPlate;
                btn.BackColor = Color.Red;
                btn.FlatAppearance.BorderColor = Color.DarkRed;
            }
            else
            {
                btn.Text = id;
                btn.BackColor = Color.Lime;
                btn.FlatAppearance.BorderColor = Color.DarkGreen;
            }
        }
    }
}
