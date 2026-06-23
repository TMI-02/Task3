using System;
using System.Collections.Generic;

namespace MatrixCalculator
{
    // Собственные классы исключений
    class MatrixException : Exception
    {
        public MatrixException(string message) : base(message)
        {
        }
    }

    class MatrixSizeException : MatrixException
    {
        public MatrixSizeException(string message) : base(message)
        {
        }
    }

    class MatrixDeterminantException : MatrixException
    {
        public MatrixDeterminantException(string message) : base(message)
        {
        }
    }

    class MatrixInverseException : MatrixException
    {
        public MatrixInverseException(string message) : base(message)
        {
        }
    }

    // Класс Квадратная матрица
    class SquareMatrix : ICloneable, IComparable<SquareMatrix>
    {
        private double[,] data;
        private int size;

        // Конструктор по умолчанию
        public SquareMatrix()
        {
            size = 2;
            data = new double[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    data[i, j] = 0;
                }
            }
        }

        // Конструктор с заданным размером
        public SquareMatrix(int size)
        {
            if (size < 1)
            {
                throw new MatrixSizeException("Размер матрицы должен быть больше 0.");
            }

            this.size = size;
            data = new double[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    data[i, j] = 0;
                }
            }
        }

        // Конструктор с заданной матрицей
        public SquareMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols)
            {
                throw new MatrixSizeException("Матрица должна быть квадратной.");
            }

            size = rows;
            data = new double[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    data[i, j] = matrix[i, j];
                }
            }
        }

        // Конструктор для случайной генерации
        public SquareMatrix(int size, int minValue, int maxValue)
        {
            if (size < 1)
            {
                throw new MatrixSizeException("Размер матрицы должен быть больше 0.");
            }

            this.size = size;
            data = new double[size, size];
            Random rand = new Random();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    data[i, j] = rand.Next(minValue, maxValue + 1);
                }
            }
        }

        // Свойство для доступа к размеру
        public int Size
        {
            get { return size; }
        }

        // Индексатор
        public double this[int i, int j]
        {
            get
            {
                if (i < 0 || i >= size || j < 0 || j >= size)
                {
                    throw new MatrixException("Индекс вне границ матрицы.");
                }
                return data[i, j];
            }
            set
            {
                if (i < 0 || i >= size || j < 0 || j >= size)
                {
                    throw new MatrixException("Индекс вне границ матрицы.");
                }
                data[i, j] = value;
            }
        }

        // Перегрузка оператора сложения
        public static SquareMatrix operator +(SquareMatrix a, SquareMatrix b)
        {
            if (a.size != b.size)
            {
                throw new MatrixSizeException("Размеры матриц должны совпадать для сложения.");
            }

            SquareMatrix result = new SquareMatrix(a.size);
            for (int i = 0; i < a.size; i++)
            {
                for (int j = 0; j < a.size; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }
            return result;
        }

        // Перегрузка оператора умножения
        public static SquareMatrix operator *(SquareMatrix a, SquareMatrix b)
        {
            if (a.size != b.size)
            {
                throw new MatrixSizeException("Размеры матриц должны совпадать для умножения.");
            }

            SquareMatrix result = new SquareMatrix(a.size);
            for (int i = 0; i < a.size; i++)
            {
                for (int j = 0; j < a.size; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.size; k++)
                    {
                        sum = sum + a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }

        // Перегрузка оператора сравнения >
        public static bool operator >(SquareMatrix a, SquareMatrix b)
        {
            return a.CompareTo(b) > 0;
        }

        // Перегрузка оператора сравнения <
        public static bool operator <(SquareMatrix a, SquareMatrix b)
        {
            return a.CompareTo(b) < 0;
        }

        // Перегрузка оператора сравнения >=
        public static bool operator >=(SquareMatrix a, SquareMatrix b)
        {
            return a.CompareTo(b) >= 0;
        }

        // Перегрузка оператора сравнения <=
        public static bool operator <=(SquareMatrix a, SquareMatrix b)
        {
            return a.CompareTo(b) <= 0;
        }

        // Перегрузка оператора равенства ==
        public static bool operator ==(SquareMatrix a, SquareMatrix b)
        {
            if (object.ReferenceEquals(a, null) && object.ReferenceEquals(b, null))
            {
                return true;
            }
            if (object.ReferenceEquals(a, null) || object.ReferenceEquals(b, null))
            {
                return false;
            }
            return a.Equals(b);
        }

        // Перегрузка оператора неравенства !=
        public static bool operator !=(SquareMatrix a, SquareMatrix b)
        {
            return !(a == b);
        }

        // Перегрузка оператора приведения к числу (детерминант)
        public static implicit operator double(SquareMatrix matrix)
        {
            return matrix.Determinant();
        }

        // Перегрузка оператора true
        public static bool operator true(SquareMatrix matrix)
        {
            return matrix.Determinant() != 0;
        }

        // Перегрузка оператора false
        public static bool operator false(SquareMatrix matrix)
        {
            return matrix.Determinant() == 0;
        }

        // Метод для вычисления детерминанта
        public double Determinant()
        {
            if (size == 1)
            {
                return data[0, 0];
            }

            if (size == 2)
            {
                return data[0, 0] * data[1, 1] - data[0, 1] * data[1, 0];
            }

            double det = 0;
            for (int j = 0; j < size; j++)
            {
                double cofactor = GetCofactor(0, j);
                int sign = (int)Math.Pow(-1, 0 + j);
                det = det + data[0, j] * cofactor * sign;
            }
            return det;
        }

        // Вспомогательный метод для получения минора
        private double GetCofactor(int row, int col)
        {
            SquareMatrix minor = new SquareMatrix(size - 1);
            int minorRow = 0;
            for (int i = 0; i < size; i++)
            {
                if (i == row)
                {
                    continue;
                }
                int minorCol = 0;
                for (int j = 0; j < size; j++)
                {
                    if (j == col)
                    {
                        continue;
                    }
                    minor[minorRow, minorCol] = data[i, j];
                    minorCol++;
                }
                minorRow++;
            }
            return minor.Determinant();
        }

        // Метод для нахождения обратной матрицы
        public SquareMatrix Inverse()
        {
            double det = this.Determinant();

            if (det == 0)
            {
                throw new MatrixInverseException("Матрица вырожденная, обратной не существует.");
            }

            if (size == 1)
            {
                SquareMatrix result = new SquareMatrix(1);
                result[0, 0] = 1 / data[0, 0];
                return result;
            }

            SquareMatrix inverse = new SquareMatrix(size);

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    double cofactor = GetCofactor(i, j);
                    int sign = (int)Math.Pow(-1, i + j);
                    inverse[j, i] = cofactor * sign / det;
                }
            }

            return inverse;
        }

        // Метод ToString
        public override string ToString()
        {
            string result = "";
            for (int i = 0; i < size; i++)
            {
                result = result + "[ ";
                for (int j = 0; j < size; j++)
                {
                    result = result + data[i, j].ToString("F2");
                    if (j < size - 1)
                    {
                        result = result + "  ";
                    }
                }
                result = result + " ]\n";
            }
            return result;
        }

        // Метод Equals
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (this.GetType() != obj.GetType())
            {
                return false;
            }

            SquareMatrix other = (SquareMatrix)obj;

            if (size != other.size)
            {
                return false;
            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    double diff = data[i, j] - other.data[i, j];
                    if (diff < 0)
                    {
                        diff = -diff;
                    }
                    if (diff > 0.0001)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // Метод GetHashCode
        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 23 + size.GetHashCode();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    hash = hash * 23 + data[i, j].GetHashCode();
                }
            }
            return hash;
        }

        // Метод CompareTo
        public int CompareTo(SquareMatrix other)
        {
            if (other == null)
            {
                return 1;
            }

            double thisDet = this.Determinant();
            double otherDet = other.Determinant();

            if (thisDet > otherDet)
            {
                return 1;
            }
            else if (thisDet < otherDet)
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }

        // Метод Clone для паттерна Прототип (глубокое копирование)
        public object Clone()
        {
            SquareMatrix clone = new SquareMatrix(size);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    clone[i, j] = this[i, j];
                }
            }
            return clone;
        }

        // Метод для глубокого копирования
        public SquareMatrix DeepCopy()
        {
            return (SquareMatrix)this.Clone();
        }
    }

    // Класс для тестового приложения
    class MatrixCalculator
    {
        static Dictionary<string, SquareMatrix> matrices = new Dictionary<string, SquareMatrix>();

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("      МАТРИЧНЫЙ КАЛЬКУЛЯТОР");
            Console.WriteLine("========================================");
            Console.WriteLine();

            bool exit = false;

            while (exit == false)
            {
                Console.WriteLine("1. Создать матрицу");
                Console.WriteLine("2. Сложить матрицы");
                Console.WriteLine("3. Умножить матрицы");
                Console.WriteLine("4. Вычислить детерминант");
                Console.WriteLine("5. Найти обратную матрицу");
                Console.WriteLine("6. Сравнить матрицы");
                Console.WriteLine("7. Клонировать матрицу");
                Console.WriteLine("8. Показать матрицу");
                Console.WriteLine("9. Выход");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    if (choice == "1")
                    {
                        CreateMatrix();
                    }
                    else if (choice == "2")
                    {
                        AddMatrices();
                    }
                    else if (choice == "3")
                    {
                        MultiplyMatrices();
                    }
                    else if (choice == "4")
                    {
                        CalculateDeterminant();
                    }
                    else if (choice == "5")
                    {
                        CalculateInverse();
                    }
                    else if (choice == "6")
                    {
                        CompareMatrices();
                    }
                    else if (choice == "7")
                    {
                        CloneMatrix();
                    }
                    else if (choice == "8")
                    {
                        ShowMatrix();
                    }
                    else if (choice == "9")
                    {
                        exit = true;
                        Console.WriteLine("До свидания!");
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    }
                }
                catch (MatrixException ex)
                {
                    Console.WriteLine("Ошибка матрицы: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Произошла ошибка: " + ex.Message);
                }

                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void CreateMatrix()
        {
            Console.Write("Введите имя матрицы: ");
            string name = Console.ReadLine();

            Console.Write("Введите размер матрицы: ");
            string sizeInput = Console.ReadLine();
            int size = Convert.ToInt32(sizeInput);

            Console.WriteLine("Выберите способ создания:");
            Console.WriteLine("1. Ручной ввод");
            Console.WriteLine("2. Случайная генерация");
            Console.Write("Ваш выбор: ");
            string method = Console.ReadLine();

            SquareMatrix matrix = null;

            if (method == "1")
            {
                double[,] data = new double[size, size];
                Console.WriteLine("Введите элементы матрицы:");
                for (int i = 0; i < size; i++)
                {
                    for (int j = 0; j < size; j++)
                    {
                        Console.Write("[" + i + "," + j + "]: ");
                        string input = Console.ReadLine();
                        data[i, j] = Convert.ToDouble(input);
                    }
                }
                matrix = new SquareMatrix(data);
            }
            else if (method == "2")
            {
                Console.Write("Введите минимальное значение: ");
                string minInput = Console.ReadLine();
                int min = Convert.ToInt32(minInput);

                Console.Write("Введите максимальное значение: ");
                string maxInput = Console.ReadLine();
                int max = Convert.ToInt32(maxInput);

                matrix = new SquareMatrix(size, min, max);
            }
            else
            {
                throw new MatrixException("Неверный выбор метода создания.");
            }

            if (matrices.ContainsKey(name) == true)
            {
                matrices[name] = matrix;
            }
            else
            {
                matrices.Add(name, matrix);
            }

            Console.WriteLine("Матрица успешно создана!");
            Console.WriteLine();
            Console.WriteLine(matrix.ToString());
        }

        static void AddMatrices()
        {
            Console.Write("Введите имя первой матрицы: ");
            string name1 = Console.ReadLine();

            Console.Write("Введите имя второй матрицы: ");
            string name2 = Console.ReadLine();

            if (matrices.ContainsKey(name1) == false || matrices.ContainsKey(name2) == false)
            {
                throw new MatrixException("Одна из матриц не найдена.");
            }

            SquareMatrix result = matrices[name1] + matrices[name2];
            Console.WriteLine("Результат сложения:");
            Console.WriteLine();
            Console.WriteLine(result.ToString());
        }

        static void MultiplyMatrices()
        {
            Console.Write("Введите имя первой матрицы: ");
            string name1 = Console.ReadLine();

            Console.Write("Введите имя второй матрицы: ");
            string name2 = Console.ReadLine();

            if (matrices.ContainsKey(name1) == false || matrices.ContainsKey(name2) == false)
            {
                throw new MatrixException("Одна из матриц не найдена.");
            }

            SquareMatrix result = matrices[name1] * matrices[name2];
            Console.WriteLine("Результат умножения:");
            Console.WriteLine();
            Console.WriteLine(result.ToString());
        }

        static void CalculateDeterminant()
        {
            Console.Write("Введите имя матрицы: ");
            string name = Console.ReadLine();

            if (matrices.ContainsKey(name) == false)
            {
                throw new MatrixException("Матрица не найдена.");
            }

            double det = matrices[name].Determinant();
            Console.WriteLine("Детерминант матрицы: " + det.ToString("F2"));
        }

        static void CalculateInverse()
        {
            Console.Write("Введите имя матрицы: ");
            string name = Console.ReadLine();

            if (matrices.ContainsKey(name) == false)
            {
                throw new MatrixException("Матрица не найдена.");
            }

            SquareMatrix inverse = matrices[name].Inverse();
            Console.WriteLine("Обратная матрица:");
            Console.WriteLine();
            Console.WriteLine(inverse.ToString());
        }

        static void CompareMatrices()
        {
            Console.Write("Введите имя первой матрицы: ");
            string name1 = Console.ReadLine();

            Console.Write("Введите имя второй матрицы: ");
            string name2 = Console.ReadLine();

            if (matrices.ContainsKey(name1) == false || matrices.ContainsKey(name2) == false)
            {
                throw new MatrixException("Одна из матриц не найдена.");
            }

            Console.WriteLine("Сравнение матриц по детерминанту:");

            if (matrices[name1] > matrices[name2])
            {
                Console.WriteLine("Детерминант первой матрицы больше.");
            }
            else if (matrices[name1] < matrices[name2])
            {
                Console.WriteLine("Детерминант второй матрицы больше.");
            }
            else
            {
                Console.WriteLine("Детерминанты равны.");
            }

            Console.WriteLine();
            Console.WriteLine("Проверка на равенство:");
            if (matrices[name1] == matrices[name2])
            {
                Console.WriteLine("Матрицы равны.");
            }
            else
            {
                Console.WriteLine("Матрицы не равны.");
            }
        }

        static void CloneMatrix()
        {
            Console.Write("Введите имя матрицы для клонирования: ");
            string name = Console.ReadLine();

            if (matrices.ContainsKey(name) == false)
            {
                throw new MatrixException("Матрица не найдена.");
            }

            SquareMatrix clone = matrices[name].DeepCopy();

            Console.Write("Введите имя для клонированной матрицы: ");
            string cloneName = Console.ReadLine();

            if (matrices.ContainsKey(cloneName) == true)
            {
                matrices[cloneName] = clone;
            }
            else
            {
                matrices.Add(cloneName, clone);
            }

            Console.WriteLine("Матрица успешно склонирована!");
            Console.WriteLine();
            Console.WriteLine("Оригинал:");
            Console.WriteLine(matrices[name].ToString());
            Console.WriteLine("Клон:");
            Console.WriteLine(clone.ToString());

            // Проверка глубокого копирования
            Console.WriteLine("Проверка глубокого копирования (изменяем клон):");
            clone[0, 0] = 999;

            Console.WriteLine("Оригинал после изменения клона:");
            Console.WriteLine(matrices[name].ToString());

            Console.WriteLine("Клон после изменения:");
            Console.WriteLine(clone.ToString());
        }

        static void ShowMatrix()
        {
            Console.Write("Введите имя матрицы: ");
            string name = Console.ReadLine();

            if (matrices.ContainsKey(name) == false)
            {
                throw new MatrixException("Матрица не найдена.");
            }

            Console.WriteLine("Матрица " + name + ":");
            Console.WriteLine();
            Console.WriteLine(matrices[name].ToString());
        }
    }
}