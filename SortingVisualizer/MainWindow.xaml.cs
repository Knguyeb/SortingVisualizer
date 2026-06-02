using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Diagnostics;

namespace SortingVisualizer
{
    public partial class MainWindow : Window
    {
        private List<int> numbers = new();
        private List<Rectangle> rects = new();
        private List<TextBlock> texts = new();

        private int comparisonCount = 0;
        private int swapCount = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CreateArray_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                numbers = txtInput.Text
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

                ResetStatistics();
                InitializeBars();
            }
            catch
            {
                MessageBox.Show("Nhập số cách nhau bằng dấu cách!");
            }
        }

        private void ResetStatistics()
        {
            comparisonCount = 0;
            swapCount = 0;
            txtComparisons.Text = "0";
            txtSwaps.Text = "0";
            txtTime.Text = "0 ms";
            txtStatus.Text = "Sẵn sàng";
            UpdateColors(-1, -1, -1);

            // Xóa sạch danh sách lịch sử cũ
            lstHistory.Items.Clear();
        }

        // ==========================================
        // KHU VỰC TRÌNH PHÁT LẠI (PLAYBACK ENGINE)
        // ==========================================

        private async Task RunSortingAlgorithm(Func<List<int>, List<SortStep>> sortingAlgorithm)
        {
            if (numbers.Count == 0) return;
            ResetStatistics();

            // 1. Copy mảng để thuật toán chạy không làm hỏng giao diện
            List<int> arrayCopy = new List<int>(numbers);

            // 2. Chạy thuật toán ở Backend (Siêu nhanh) và đo thời gian
            Stopwatch sw = Stopwatch.StartNew();
            List<SortStep> historySteps = sortingAlgorithm(arrayCopy);
            sw.Stop();

            // Hiển thị ngay tốc độ xử lý thực của CPU
            txtTime.Text = $"{sw.Elapsed.TotalMilliseconds:F4} ms";

            // 3. Phát lại các bước lên giao diện (Chậm lại để người dùng xem)
            await PlayBackSteps(historySteps);

            // 4. Kết thúc
            txtResult.Text = string.Join(" ", numbers);
            txtStatus.Text = "Đã sắp xếp hoàn tất!";
            UpdateColors(-1, -1, 0); // Tô màu xanh lá toàn bộ mảng báo hiệu xong
        }

        private async Task PlayBackSteps(List<SortStep> steps)
        {
            foreach (var step in steps)
            {
                // 1. Thêm tin nhắn của bước này vào Khung lịch sử (Bỏ qua các bước rỗng)
                if (!string.IsNullOrEmpty(step.Message))
                {
                    lstHistory.Items.Add(step.Message);

                    // Tự động cuộn xuống dòng mới nhất để người dùng dễ theo dõi
                    lstHistory.ScrollIntoView(lstHistory.Items[lstHistory.Items.Count - 1]);
                }

                // 2. Xử lý UI như cũ
                if (step.Type == StepType.Compare)
                {
                    await CompareStep(step.Index1, step.Index2, step.Message);
                }
                else if (step.Type == StepType.Swap)
                {
                    (numbers[step.Index1], numbers[step.Index2]) = (numbers[step.Index2], numbers[step.Index1]);
                    await SwapStep(step.Index1, step.Index2, step.Message);
                }
                else if (step.Type == StepType.Overwrite)
                {
                    numbers[step.Index1] = step.Value;
                    await OverwriteStep(step.Index1, step.Value, step.Message);
                }
                else if (step.Type == StepType.MarkSorted)
                {
                    if (step.Index1 >= 0 && step.Index1 < rects.Count)
                    {
                        rects[step.Index1].Fill = Brushes.LimeGreen;
                    }
                }
            }
        }

        // ==========================================
        // CÁC HÀM HIỆU ỨNG UI
        // ==========================================

        private async Task CompareStep(int index1, int index2, string message)
        {
            comparisonCount++;
            txtComparisons.Text = comparisonCount.ToString();
            txtStatus.Text = message;

            // Đổi màu đỏ để báo hiệu đang so sánh
            rects[index1].Fill = Brushes.Red;
            rects[index2].Fill = Brushes.Red;

            await Task.Delay(300);

            // Trả lại màu cũ
            rects[index1].Fill = Brushes.SteelBlue;
            rects[index2].Fill = Brushes.SteelBlue;
        }

        private async Task SwapStep(int index1, int index2, string message)
        {
            swapCount++;
            txtSwaps.Text = swapCount.ToString();
            txtStatus.Text = message;
            txtResult.Text = string.Join(" ", numbers);

            await AnimateSwap(index1, index2);
        }

        private async Task OverwriteStep(int index, int newValue, string message)
        {
            swapCount++; // Vẫn tính vào biến đếm thay đổi
            txtSwaps.Text = swapCount.ToString();
            txtStatus.Text = message;
            txtResult.Text = string.Join(" ", numbers);

            Rectangle rect = rects[index];
            TextBlock text = texts[index];

            rect.Fill = Brushes.Orange;

            // Tính lại tỷ lệ co giãn y hệt như lúc khởi tạo
            int maxVal = numbers.Max();
            if (maxVal == 0) maxVal = 1;
            double availableHeight = Math.Max(10, canvasBars.ActualHeight - 40);
            double scale = availableHeight / maxVal;

            // Cập nhật lại chiều cao cột và con số theo tỷ lệ mới
            double newHeight = newValue * scale;
            rect.Height = newHeight;
            text.Text = newValue.ToString();

            // Căn lại vị trí để cột luôn bám dưới đáy
            Canvas.SetTop(rect, canvasBars.ActualHeight - newHeight);
            Canvas.SetTop(text, canvasBars.ActualHeight - newHeight - 25);

            await Task.Delay(300);

            // Trả về màu xanh dương
            rect.Fill = Brushes.SteelBlue;
        }

        private async Task AnimateSwap(int index1, int index2)
        {
            Rectangle rect1 = rects[index1];
            Rectangle rect2 = rects[index2];
            TextBlock text1 = texts[index1];
            TextBlock text2 = texts[index2];

            double x1 = Canvas.GetLeft(rect1);
            double x2 = Canvas.GetLeft(rect2);

            TimeSpan duration = TimeSpan.FromMilliseconds(300);
            DoubleAnimation anim1 = new DoubleAnimation(x2, duration);
            DoubleAnimation anim2 = new DoubleAnimation(x1, duration);

            rect1.BeginAnimation(Canvas.LeftProperty, anim1);
            rect2.BeginAnimation(Canvas.LeftProperty, anim2);
            text1.BeginAnimation(Canvas.LeftProperty, anim1);
            text2.BeginAnimation(Canvas.LeftProperty, anim2);

            await Task.Delay(300);

            rect1.BeginAnimation(Canvas.LeftProperty, null);
            rect2.BeginAnimation(Canvas.LeftProperty, null);
            text1.BeginAnimation(Canvas.LeftProperty, null);
            text2.BeginAnimation(Canvas.LeftProperty, null);

            Canvas.SetLeft(rect1, x2);
            Canvas.SetLeft(rect2, x1);
            Canvas.SetLeft(text1, x2);
            Canvas.SetLeft(text2, x1);

            rects[index1] = rect2;
            rects[index2] = rect1;
            texts[index1] = text2;
            texts[index2] = text1;
        }

        private void InitializeBars()
        {
            canvasBars.Children.Clear();
            rects.Clear();
            texts.Clear();

            if (numbers.Count == 0) return;

            double barWidth = 50;

            // 1. Tìm giá trị lớn nhất trong mảng
            int maxVal = numbers.Max();
            if (maxVal == 0) maxVal = 1; // Tránh lỗi chia cho 0 nếu mảng toàn số 0

            // 2. Tính toán tỷ lệ co giãn (Chừa ra 40px phía trên đỉnh để không bị lẹm chữ)
            double availableHeight = Math.Max(10, canvasBars.ActualHeight - 40);
            double scale = availableHeight / maxVal;

            for (int i = 0; i < numbers.Count; i++)
            {
                Rectangle rect = new Rectangle();
                rect.Width = barWidth;

                // 3. Chiều cao cột = Giá trị * Tỷ lệ co giãn
                rect.Height = numbers[i] * scale;
                rect.Fill = Brushes.SteelBlue;

                Canvas.SetLeft(rect, i * 60);
                Canvas.SetTop(rect, canvasBars.ActualHeight - rect.Height);
                canvasBars.Children.Add(rect);
                rects.Add(rect);

                TextBlock valueText = new TextBlock();
                valueText.Text = numbers[i].ToString();
                valueText.Width = barWidth;
                valueText.TextAlignment = TextAlignment.Center;
                valueText.FontWeight = FontWeights.Bold;

                Canvas.SetLeft(valueText, i * 60);
                Canvas.SetTop(valueText, canvasBars.ActualHeight - rect.Height - 25);
                canvasBars.Children.Add(valueText);
                texts.Add(valueText);
            }
        }

        private void UpdateColors(int compare1 = -1, int compare2 = -1, int sortedFrom = -1)
        {
            for (int i = 0; i < rects.Count; i++)
            {
                if (i == compare1 || i == compare2)
                    rects[i].Fill = Brushes.Red;
                else if (sortedFrom != -1 && i >= sortedFrom)
                    rects[i].Fill = Brushes.LimeGreen;
                else
                    rects[i].Fill = Brushes.SteelBlue;
            }
        }

        // ==========================================
        // CÁC NÚT BẤM KÍCH HOẠT THUẬT TOÁN
        // ==========================================
        private async void SelectionSort_Click(object sender, RoutedEventArgs e)=> await RunSortingAlgorithm(Sort.SelectionSort);
        private async void InsertionSort_Click(object sender, RoutedEventArgs e)=> await RunSortingAlgorithm(Sort.InsertionSort);
        private async void InterChangeSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.InterChangeSort);
        private async void BubbleSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.BubbleSort);
        private async void QuickSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.QuickSort);
        private async void MergeSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.MergeSort);
        private async void ShellSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.ShellSort);
        private async void HeapSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.HeapSort);
        private async void CountingSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.CountingSort);
        private async void GnomeSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.GnomeSort);
        private async void RadixSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.RadixSort);
    }
}