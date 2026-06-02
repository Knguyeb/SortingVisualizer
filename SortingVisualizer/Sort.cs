using System;
using System.Collections.Generic;

namespace SortingVisualizer
{
    // 1. Định nghĩa các loại hành động
    public enum StepType
    {
        Compare,
        Swap,
        Overwrite, // THÊM HÀNH ĐỘNG NÀY: Ghi đè giá trị
        MarkSorted
    }

    // 2. Cấu trúc lưu trữ
    public class SortStep
    {
        public StepType Type { get; set; }
        public int Index1 { get; set; }
        public int Index2 { get; set; }
        public int Value { get; set; }
        public string Message { get; set; }
    }

    internal class Sort
    {
        // ==========================================
        // 1. BUBBLE SORT
        // ==========================================
        public static List<SortStep> BubbleSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    // Ghi sổ: Đang so sánh
                    steps.Add(new SortStep { Type = StepType.Compare, Index1 = j, Index2 = j + 1, Message = $"Đang so sánh {arr[j]} và {arr[j + 1]}" });

                    if (arr[j] > arr[j + 1])
                    {
                        // Ghi sổ: Đang hoán đổi
                        steps.Add(new SortStep { Type = StepType.Swap, Index1 = j, Index2 = j + 1, Message = $"Hoán đổi {arr[j]} và {arr[j + 1]}" });

                        // Hoán đổi mảng thật
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
                // Ghi sổ: Đánh dấu cột cuối cùng đã nằm đúng vị trí (màu xanh lá)
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = n - i - 1 });
            }
            return steps;
        }

        // ==========================================
        // 2. SELECTION SORT
        // ==========================================
        public static List<SortStep> SelectionSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    steps.Add(new SortStep { Type = StepType.Compare, Index1 = minIndex, Index2 = j, Message = $"Đang so sánh {arr[minIndex]} và {arr[j]}" });

                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    steps.Add(new SortStep { Type = StepType.Swap, Index1 = i, Index2 = minIndex, Message = $"Hoán đổi {arr[i]} và {arr[minIndex]}" });

                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }

                // Đánh dấu cột đầu tiên đã sắp xếp xong
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }
            return steps;
        }

        // ==========================================
        // 3. QUICK SORT
        // ==========================================
        public static List<SortStep> QuickSort(List<int> arr)
        {
            List<SortStep> steps = new();
            // Gọi hàm đệ quy phụ trợ ở bên dưới
            QuickSortLogic(arr, 0, arr.Count - 1, steps);
            return steps;
        }

        private static void QuickSortLogic(List<int> a, int l, int r, List<SortStep> steps)
        {
            int pivotIndex = l + (r - l) / 2;
            int x = a[pivotIndex];
            int i = l;
            int j = r;

            while (i <= j)
            {
                while (a[i] < x)
                {
                    steps.Add(new SortStep { Type = StepType.Compare, Index1 = i, Index2 = pivotIndex, Message = $"So sánh {a[i]} với pivot {x}" });
                    i++;
                }
                while (a[j] > x)
                {
                    steps.Add(new SortStep { Type = StepType.Compare, Index1 = j, Index2 = pivotIndex, Message = $"So sánh {a[j]} với pivot {x}" });
                    j--;
                }

                if (i <= j)
                {
                    if (i != j)
                    {
                        steps.Add(new SortStep { Type = StepType.Swap, Index1 = i, Index2 = j, Message = $"Hoán đổi {a[i]} và {a[j]}" });
                        int temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }
                    i++;
                    j--;
                }
            }

            if (l < j)
                QuickSortLogic(a, l, j, steps);
            if (i < r)
                QuickSortLogic(a, i, r, steps);
        }

        // ==========================================
        // 4. INSERTION SORT
        // ==========================================
        public static List<SortStep> InsertionSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;

            for (int i = 1; i < n; i++)
            {
                int j = i;
                while (j > 0)
                {
                    steps.Add(new SortStep { Type = StepType.Compare, Index1 = j - 1, Index2 = j, Message = $"Đang so sánh {arr[j - 1]} và {arr[j]}" });

                    if (arr[j - 1] > arr[j])
                    {
                        steps.Add(new SortStep { Type = StepType.Swap, Index1 = j - 1, Index2 = j, Message = $"Đưa {arr[j]} lùi sang trái" });

                        int temp = arr[j];
                        arr[j] = arr[j - 1];
                        arr[j - 1] = temp;

                        j--;
                    }
                    else
                    {
                        break;
                    }
                }
                // Đánh dấu mảng đã được sắp xếp đến vị trí i
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }
            return steps;
        }

        // ==========================================
        // 5. INTERCHANGE SORT
        // ==========================================
        public static List<SortStep> InterChangeSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    steps.Add(new SortStep { Type = StepType.Compare, Index1 = i, Index2 = j, Message = $"So sánh {arr[i]} và {arr[j]}" });

                    if (arr[i] > arr[j])
                    {
                        steps.Add(new SortStep { Type = StepType.Swap, Index1 = i, Index2 = j, Message = $"Hoán đổi {arr[i]} và {arr[j]}" });

                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }
            return steps;
        }

        // ==========================================
        // 6. SHELL SORT
        // ==========================================
        public static List<SortStep> ShellSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int j = i;
                    while (j >= gap)
                    {
                        steps.Add(new SortStep { Type = StepType.Compare, Index1 = j - gap, Index2 = j, Message = $"So sánh khoảng cách {gap}: {arr[j - gap]} và {arr[j]}" });

                        if (arr[j - gap] > arr[j])
                        {
                            steps.Add(new SortStep { Type = StepType.Swap, Index1 = j - gap, Index2 = j, Message = $"Hoán đổi {arr[j - gap]} và {arr[j]}" });

                            int temp = arr[j];
                            arr[j] = arr[j - gap];
                            arr[j - gap] = temp;

                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            return steps;
        }

        // ==========================================
        // 7. HEAP SORT
        // ==========================================
        public static List<SortStep> HeapSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;

            // Bước 1: Xây dựng Max Heap
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(arr, n, i, steps);
            }

            // Bước 2: Rút trích từng phần tử ra khỏi heap
            for (int i = n - 1; i > 0; i--)
            {
                steps.Add(new SortStep { Type = StepType.Swap, Index1 = 0, Index2 = i, Message = $"Đưa {arr[0]} về cuối mảng" });

                int temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                // Cột ở cuối đã đúng vị trí
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });

                Heapify(arr, i, 0, steps);
            }

            steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = 0 });
            return steps;
        }

        private static void Heapify(List<int> arr, int n, int i, List<SortStep> steps)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n)
            {
                steps.Add(new SortStep { Type = StepType.Compare, Index1 = left, Index2 = largest, Message = $"So sánh con trái {arr[left]} với cha {arr[largest]}" });
                if (arr[left] > arr[largest])
                    largest = left;
            }

            if (right < n)
            {
                steps.Add(new SortStep { Type = StepType.Compare, Index1 = right, Index2 = largest, Message = $"So sánh con phải {arr[right]} với lớn nhất {arr[largest]}" });
                if (arr[right] > arr[largest])
                    largest = right;
            }

            if (largest != i)
            {
                steps.Add(new SortStep { Type = StepType.Swap, Index1 = i, Index2 = largest, Message = $"Hoán đổi cha {arr[i]} và con {arr[largest]}" });

                int temp = arr[i];
                arr[i] = arr[largest];
                arr[largest] = temp;

                Heapify(arr, n, largest, steps);
            }
        }

        // ==========================================
        // 8. MERGE SORT
        // ==========================================
        public static List<SortStep> MergeSort(List<int> arr)
        {
            List<SortStep> steps = new();
            MergeSortLogic(arr, 0, arr.Count - 1, steps);

            // Đánh dấu xanh toàn bộ mảng sau khi xong
            for (int i = 0; i < arr.Count; i++)
            {
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }
            return steps;
        }

        private static void MergeSortLogic(List<int> a, int L, int R, List<SortStep> steps)
        {
            if (L < R)
            {
                int m = L + (R - L) / 2;
                MergeSortLogic(a, L, m, steps);
                MergeSortLogic(a, m + 1, R, steps);
                Merge(a, L, m, R, steps);
            }
        }

        private static void Merge(List<int> a, int l, int m, int r, List<SortStep> steps)
        {
            int n1 = m - l + 1;
            int n2 = r - m;

            // Tạo mảng tạm L và R
            List<int> L_arr = new List<int>();
            List<int> R_arr = new List<int>();

            for (int x = 0; x < n1; x++) L_arr.Add(a[l + x]);
            for (int y = 0; y < n2; y++) R_arr.Add(a[m + 1 + y]);

            int i = 0, j = 0, k = l;

            while (i < n1 && j < n2)
            {
                // Ghi nhận sự so sánh (Chỉ để hiển thị UI)
                steps.Add(new SortStep { Type = StepType.Compare, Index1 = l + i, Index2 = m + 1 + j, Message = $"So sánh {L_arr[i]} và {R_arr[j]}" });

                if (L_arr[i] <= R_arr[j])
                {
                    // Hành động Ghi Đè (Overwrite)
                    steps.Add(new SortStep { Type = StepType.Overwrite, Index1 = k, Value = L_arr[i], Message = $"Ghi đè vị trí {k} bằng {L_arr[i]}" });
                    a[k] = L_arr[i];
                    i++;
                }
                else
                {
                    steps.Add(new SortStep { Type = StepType.Overwrite, Index1 = k, Value = R_arr[j], Message = $"Ghi đè vị trí {k} bằng {R_arr[j]}" });
                    a[k] = R_arr[j];
                    j++;
                }
                k++;
            }

            // Chép nốt các phần tử còn dư
            while (i < n1)
            {
                steps.Add(new SortStep { Type = StepType.Overwrite, Index1 = k, Value = L_arr[i], Message = $"Ghi đè phần tử dư {L_arr[i]} vào vị trí {k}" });
                a[k] = L_arr[i];
                i++;
                k++;
            }
            while (j < n2)
            {
                steps.Add(new SortStep { Type = StepType.Overwrite, Index1 = k, Value = R_arr[j], Message = $"Ghi đè phần tử dư {R_arr[j]} vào vị trí {k}" });
                a[k] = R_arr[j];
                j++;
                k++;
            }
        }

        // ==========================================
        // 9. COUNTING SORT
        // ==========================================
        public static List<SortStep> CountingSort(List<int> a)
        {
            List<SortStep> steps = new();
            int n = a.Count;
            if (n == 0) return steps;

            int max = a[0];
            int min = a[0];

            // 1. Tìm Max, Min
            for (int i = 1; i < n; i++)
            {
                steps.Add(new SortStep { Type = StepType.Compare, Index1 = i, Index2 = 0, Message = $"Tìm Min/Max: Đang xét {a[i]}" });
                if (a[i] > max)
                    max = a[i];
                else if (a[i] < min)
                    min = a[i];
            }

            int k = max - min + 1;
            int[] b = new int[k];

            for (int i = 0; i < k; i++)
                b[i] = 0;

            // Đếm tần suất
            for (int i = 0; i < n; i++)
                b[a[i] - min]++;

            // Cộng dồn
            for (int i = 1; i < k; i++)
                b[i] += b[i - 1];

            int[] c = new int[n];

            // Xếp vào mảng tạm c
            for (int i = 0; i < n; i++)
            {
                c[b[a[i] - min] - 1] = a[i];
                b[a[i] - min]--;
            }

            // 2. Chép ngược lại vào mảng gốc và ghi sổ Ghi đè (Overwrite)
            for (int i = 0; i < n; i++)
            {
                steps.Add(new SortStep { Type = StepType.Overwrite, Index1 = i, Value = c[i], Message = $"Ghi đè kết quả {c[i]} vào vị trí {i}" });
                a[i] = c[i];

                // Đánh dấu hoàn thành
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }

            return steps;
        }

        // ==========================================
        // 10. GNOME SORT
        // ==========================================
        public static List<SortStep> GnomeSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;
            int index = 0;

            while (index < n)
            {
                if (index == 0)
                {
                    index++;
                    continue; // Chú lùn đang ở đầu hàng nên phải bước tới
                }

                // Chú lùn nhìn 2 chậu hoa (So sánh)
                steps.Add(new SortStep { Type = StepType.Compare, Index1 = index, Index2 = index - 1, Message = $"Chú lùn so sánh {arr[index]} và {arr[index - 1]}" });

                if (arr[index] >= arr[index - 1])
                {
                    // Đúng thứ tự -> Bước tới
                    index++;
                }
                else
                {
                    // Sai thứ tự -> Hoán đổi
                    steps.Add(new SortStep { Type = StepType.Swap, Index1 = index, Index2 = index - 1, Message = $"Chú lùn đổi chỗ {arr[index]} và {arr[index - 1]}" });

                    int temp = arr[index];
                    arr[index] = arr[index - 1];
                    arr[index - 1] = temp;

                    // Hoán đổi xong thì Bước lùi
                    index--;
                }
            }

            // Đánh dấu hoàn tất
            for (int i = 0; i < n; i++)
            {
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }

            return steps;
        }

        // ==========================================
        // 11. RADIX SORT
        // ==========================================
        public static List<SortStep> RadixSort(List<int> arr)
        {
            List<SortStep> steps = new();
            int n = arr.Count;
            if (n == 0) return steps;

            // 1. Tìm số lớn nhất để biết số lớn nhất có bao nhiêu chữ số
            int max = arr[0];
            for (int i = 1; i < n; i++)
            {
                steps.Add(new SortStep { Type = StepType.Compare, Index1 = i, Index2 = 0, Message = $"Tìm Max: Đang xét {arr[i]}" });
                if (arr[i] > max)
                    max = arr[i];
            }

            // 2. Chạy vòng lặp phân loại cho từng hàng (đơn vị, chục, trăm...)
            // exp (exponent) là luỹ thừa của 10: 1, 10, 100...
            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                CountingSortForRadix(arr, n, exp, steps);
            }

            // 3. Đánh dấu hoàn tất toàn bộ
            for (int i = 0; i < n; i++)
            {
                steps.Add(new SortStep { Type = StepType.MarkSorted, Index1 = i });
            }

            return steps;
        }

        // Hàm Counting Sort được biến tấu riêng để phân loại theo từng hàng (đơn vị, chục...)
        private static void CountingSortForRadix(List<int> a, int n, int exp, List<SortStep> steps)
        {
            int[] output = new int[n];
            int[] count = new int[10]; // Chỉ cần 10 xô từ số 0 đến số 9

            // Đếm số lần xuất hiện của chữ số ở hàng hiện tại (exp)
            for (int i = 0; i < n; i++)
            {
                int digit = (a[i] / exp) % 10;
                count[digit]++;
            }

            // Cộng dồn để lấy vị trí
            for (int i = 1; i < 10; i++)
            {
                count[i] += count[i - 1];
            }

            // Xếp số vào mảng output (Đi từ cuối lên để giữ tính ổn định - Stable)
            for (int i = n - 1; i >= 0; i--)
            {
                int digit = (a[i] / exp) % 10;
                output[count[digit] - 1] = a[i];
                count[digit]--;
            }

            // Ghi đè vào mảng gốc và đưa lên UI
            string hang = exp == 1 ? "đơn vị" : (exp == 10 ? "chục" : (exp == 100 ? "trăm" : $"hàng {exp}"));
            for (int i = 0; i < n; i++)
            {
                steps.Add(new SortStep
                {
                    Type = StepType.Overwrite,
                    Index1 = i,
                    Value = output[i],
                    Message = $"Ghi đè {output[i]} (Xếp theo hàng {hang})"
                });
                a[i] = output[i];
            }
        }
    }
}