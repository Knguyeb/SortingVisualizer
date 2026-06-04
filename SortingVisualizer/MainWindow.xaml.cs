using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using System.Threading;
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
        private bool isUpdating = false;
        private CancellationTokenSource _cts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Nếu hệ thống đang tự động sửa text thì bỏ qua, không chạy hàm nữa
            if (isUpdating) return;

            string currentText = txtInput.Text;
            string filteredText = Regex.Replace(currentText, @"[^0-9\s]", "");

            if (currentText != filteredText)
            {
                // Bật cờ lên để báo rằng "Hệ thống chuẩn bị sửa text"
                isUpdating = true;

                int caretIndex = txtInput.CaretIndex;
                txtInput.Text = filteredText;
                txtInput.CaretIndex = Math.Max(0, caretIndex - 1);

                // Sửa xong thì tắt cờ đi
                isUpdating = false;

                return;
            }

            // ==========================================
            // XỬ LÝ VẼ CỘT 
            // ==========================================
            try
            {
                _cts?.Cancel();

                if (string.IsNullOrWhiteSpace(filteredText))
                {
                    numbers.Clear();
                    canvasBars.Children.Clear();
                    rects.Clear();
                    texts.Clear();
                    ResetStatistics();
                    return;
                }

                numbers = filteredText
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                ResetStatistics();
                InitializeBars();
            }
            catch
            {
                // Bỏ qua lỗi trong lúc người dùng đang gõ dở dang
            }
        }

        private void Again_Click(object sender, RoutedEventArgs e)
        {
            // 1. Phanh gấp thuật toán đang chạy!
            _cts?.Cancel();

            try
            {
                numbers = txtInput.Text
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

                txtLogTitle.Text = "Nhật ký chạy thuật toán";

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

        private async Task RunSortingAlgorithm(Func<List<int>, List<SortStep>> sortingAlgorithm, string algorithmName)
        {
            if (numbers.Count == 0) return;

            // DỪNG THUẬT TOÁN CŨ (nếu người dùng bấm liên tục nhiều nút thuật toán)
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token; // Tạo thẻ bài mới

            ResetStatistics();
            txtLogTitle.Text = $"Nhật ký: {algorithmName}";

            List<int> arrayCopy = new List<int>(numbers);

            Stopwatch sw = Stopwatch.StartNew();
            List<SortStep> historySteps = sortingAlgorithm(arrayCopy);
            sw.Stop();

            txtTime.Text = $"{sw.Elapsed.TotalMilliseconds:F4} ms";

            try
            {
                // Bắt đầu chiếu phim và cầm theo thẻ bài
                await PlayBackSteps(historySteps, token);

                // Dòng này chỉ chạy tới nếu không bị bấm dừng
                txtResult.Text = string.Join(" ", numbers);
                txtStatus.Text = "Đã sắp xếp hoàn tất!";
                UpdateColors(-1, -1, 0); 
            }
            catch (TaskCanceledException)
            {
                // BẮT LỖI DỪNG: Khi bị ép dừng ngang, Task.Delay sẽ quăng lỗi này. 
                // Ta bắt lại và không làm gì cả để ứng dụng tiếp tục mượt mà.
            }
        }

        private async Task PlayBackSteps(List<SortStep> steps, CancellationToken token)
        {
            foreach (var step in steps)
            {
                // Kiểm tra xem thẻ bài có bị thu hồi (bấm dừng) chưa
                token.ThrowIfCancellationRequested();

                if (!string.IsNullOrEmpty(step.Message))
                {
                    lstHistory.Items.Add(step.Message);
                    lstHistory.ScrollIntoView(lstHistory.Items[lstHistory.Items.Count - 1]);
                }

                if (step.Type == StepType.Compare)
                {
                    await CompareStep(step.Index1, step.Index2, step.Message, token);
                }
                else if (step.Type == StepType.Swap)
                {
                    (numbers[step.Index1], numbers[step.Index2]) = (numbers[step.Index2], numbers[step.Index1]);
                    await SwapStep(step.Index1, step.Index2, step.Message, token);
                }
                else if (step.Type == StepType.Overwrite)
                {
                    numbers[step.Index1] = step.Value;
                    await OverwriteStep(step.Index1, step.Value, step.Message, token);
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
        // CÁC HÀM HIỆU ỨNG UI (Được truyền thêm CancellationToken)
        // ==========================================

        private async Task CompareStep(int index1, int index2, string message, CancellationToken token)
        {
            comparisonCount++;
            txtComparisons.Text = comparisonCount.ToString();
            txtStatus.Text = message;

            rects[index1].Fill = Brushes.Red;
            rects[index2].Fill = Brushes.Red;

            await Task.Delay(300, token); // Sửa ở đây

            rects[index1].Fill = Brushes.SteelBlue;
            rects[index2].Fill = Brushes.SteelBlue;
        }

        private async Task SwapStep(int index1, int index2, string message, CancellationToken token)
        {
            swapCount++;
            txtSwaps.Text = swapCount.ToString();
            txtStatus.Text = message;
            txtResult.Text = string.Join(" ", numbers);

            await AnimateSwap(index1, index2, token);
        }

        private async Task OverwriteStep(int index, int newValue, string message, CancellationToken token)
        {
            swapCount++;
            txtSwaps.Text = swapCount.ToString();
            txtStatus.Text = message;
            txtResult.Text = string.Join(" ", numbers);

            Rectangle rect = rects[index];
            TextBlock text = texts[index];

            rect.Fill = Brushes.Orange;

            int maxVal = numbers.Max();
            if (maxVal == 0) maxVal = 1;

            double canvasHeight = canvasBars.ActualHeight;
            if (canvasHeight == 0) canvasHeight = 450; 
            
            double scale = (canvasHeight - 40) / maxVal;

            double newHeight = newValue * scale;
            rect.Height = newHeight;
            text.Text = newValue.ToString();

            Canvas.SetTop(rect, canvasHeight - newHeight);
            Canvas.SetTop(text, canvasHeight - newHeight - 25);

            await Task.Delay(300, token); // Sửa ở đây

            rect.Fill = Brushes.SteelBlue;
        }

        private async Task AnimateSwap(int index1, int index2, CancellationToken token)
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

            await Task.Delay(300, token); 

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

            // 1. Cập nhật giao diện để lấy được chiều rộng/cao thực tế của Canvas ngay lập tức
            canvasBars.UpdateLayout();

            double canvasWidth = canvasBars.ActualWidth;
            double canvasHeight = canvasBars.ActualHeight;

            // Nếu khởi động lần đầu Canvas chưa kịp load kích thước, gán tạm 1 giá trị
            if (canvasWidth == 0) canvasWidth = 650;
            if (canvasHeight == 0) canvasHeight = 450;

            // ==========================================
            // TÍNH TOÁN CO GIÃN BỀ NGANG (ĐỘ ỐM CỦA CỘT)
            // ==========================================
            // Chia đều khoảng trống cho số lượng cột
            double barSpacing = canvasWidth / numbers.Count;

            // Cột chiếm 80% không gian, 20% còn lại làm khoảng cách giữa 2 cột
            double barWidth = barSpacing * 0.8;

            // Đặt giới hạn: Nếu nhập ít số (vd: 3 số), cột không được mập quá 50px
            if (barWidth > 50)
            {
                barWidth = 50;
                barSpacing = 60;
            }

            // ==========================================
            // TÍNH TOÁN CO GIÃN CHIỀU CAO
            // ==========================================
            int maxVal = numbers.Max();
            if (maxVal == 0) maxVal = 1;
            double scaleHeight = (canvasHeight - 40) / maxVal;

            // ==========================================
            // VẼ CỘT
            // ==========================================
            for (int i = 0; i < numbers.Count; i++)
            {
                // VẼ HÌNH CHỮ NHẬT
                Rectangle rect = new Rectangle();
                rect.Width = barWidth;
                rect.Height = numbers[i] * scaleHeight;
                rect.Fill = Brushes.SteelBlue;

                Canvas.SetLeft(rect, i * barSpacing);
                Canvas.SetTop(rect, canvasHeight - rect.Height);
                canvasBars.Children.Add(rect);
                rects.Add(rect);

                // VẼ CHỮ SỐ LÊN ĐẦU
                TextBlock valueText = new TextBlock();
                valueText.Text = numbers[i].ToString();
                valueText.Width = barWidth;
                valueText.TextAlignment = TextAlignment.Center;
                valueText.FontWeight = FontWeights.Bold;

                // XỬ LÝ THÔNG MINH: 
                // Nếu cột quá ốm (nhỏ hơn 25px), chữ sẽ bị đè lên nhau -> Ẩn chữ đi
                if (barWidth < 25)
                {
                    valueText.Visibility = Visibility.Hidden;
                }
                else
                {
                    // Nếu cột hơi ốm, tự động giảm size chữ xuống
                    valueText.FontSize = barWidth < 35 ? 10 : 14;
                }

                Canvas.SetLeft(valueText, i * barSpacing);
                Canvas.SetTop(valueText, canvasHeight - rect.Height - 25);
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
        private async void SelectionSort_Click(object sender, RoutedEventArgs e)=> await RunSortingAlgorithm(Sort.SelectionSort, "Selection Sort");
        private async void InsertionSort_Click(object sender, RoutedEventArgs e)=> await RunSortingAlgorithm(Sort.InsertionSort, "Insertion Sort");
        private async void InterChangeSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.InterChangeSort, "InterChange Sort");
        private async void BubbleSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.BubbleSort, "Bubble Sort");
        private async void QuickSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.QuickSort, "Quick Sort");
        private async void MergeSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.MergeSort, "Merge Sort");
        private async void ShellSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.ShellSort, "Shell Sort");
        private async void HeapSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.HeapSort, "Heap Sort");
        private async void CountingSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.CountingSort, "Counting Sort");
        private async void GnomeSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.GnomeSort, "Gnome Sort");
        private async void RadixSort_Click(object sender, RoutedEventArgs e) => await RunSortingAlgorithm(Sort.RadixSort, "Radix Sort");
    }
}