using System;
using System.Drawing;
using System.Windows.Forms;

namespace NetworkTask1
{
    public class DataGridViewProgressBarCell : DataGridViewCell
    {
        public DataGridViewProgressBarCell()
        {
            this.ValueType = typeof(int);
        }

        protected override void Paint(Graphics g, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
        {
            int progressVal = 0;
            if (value is int)
            {
                progressVal = (int)value;
            }

            // Draw the cell background and border
            base.Paint(g, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            // Calculate progress bar dimensions
            Rectangle progressBarRect = new Rectangle(cellBounds.X + 2, cellBounds.Y + 2, cellBounds.Width - 4, cellBounds.Height - 4);
            int fillWidth = (int)((float)progressVal / 100 * progressBarRect.Width);

            // Draw the filled part (progress)
            g.FillRectangle(Brushes.SeaGreen, progressBarRect.X, progressBarRect.Y, fillWidth, progressBarRect.Height);

            // Draw the unfilled part (remaining)
            g.FillRectangle(Brushes.LightGray, progressBarRect.X + fillWidth, progressBarRect.Y, progressBarRect.Width - fillWidth, progressBarRect.Height);

            // Draw the status text over the progress bar
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;

                string statusText = this.DataGridView.Rows[rowIndex].Cells["Status"].Value?.ToString();

                string displayValue = statusText;
                if (statusText == "Downloading" || statusText == "Paused")
                {
                    displayValue = progressVal.ToString() + "%";
                }
                else if (statusText == "Completed" || statusText == "Failed" || statusText == "Cancelled")
                {
                    displayValue = statusText;
                }

                g.DrawString(displayValue, cellStyle.Font, Brushes.Black, cellBounds, format);
            }
        }
    }

    public class DataGridViewProgressBarColumn : DataGridViewColumn
    {
        public DataGridViewProgressBarColumn()
        {
            this.CellTemplate = new DataGridViewProgressBarCell();
        }
    }
}