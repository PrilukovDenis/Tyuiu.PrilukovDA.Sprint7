using Tyuiu.PrilukovDA.Sprint7.Project.V6.Lib;

namespace Tyuiu.PrilukovDA.Sprint7.Project.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private string CreateCsv()
        {
            string path = $@"{Directory.GetCurrentDirectory()}test_project_v6.csv";

            File.WriteAllText(path,
               "1;Иванов;Иван;Иванович;1980-01-01;Петров П.П.;Терапевт;Кардиология;ОРВИ;true;5;false;-\n" +
               "2;Петров;Алексей;Сергеевич;1990-05-12;Сидоров А.А.;Хирург;Травмы;Перелом;false;18;true;Нуждается в операции\n" +
               "3;Семенов;Павел;Игоревич;1977-11-20;Петров П.П.;Терапевт;Кардиология;Грипп;true;10;false;-"
            );

            return path;
        }

        [TestMethod]
        public void Test_LoadCsv()
        {
            DataService ds = new DataService();
            string path = CreateCsv();

            var table = ds.LoadCsv(path);

            Assert.AreEqual("Иванов", table[0, 1]);
            Assert.AreEqual("Перелом", table[1, 8]);
            Assert.AreEqual("Грипп", table[2, 8]);

            File.Delete(path);
        }

        [TestMethod]
        public void Test_SaveCsv()
        {
            DataService ds = new DataService();
            string path = CreateCsv();

            var table = ds.LoadCsv(path);

            string outPath = "saved_test.csv";
            ds.SaveCsv(outPath, table);

            Assert.IsTrue(File.Exists(outPath));

            var loadedAgain = ds.LoadCsv(outPath);
            Assert.AreEqual("Иванов", loadedAgain[0, 1]);

            File.Delete(path);
            File.Delete(outPath);
        }

        [TestMethod]
        public void Test_Search()
        {
            DataService ds = new DataService();

            string[,] data =
            {
                { "1", "Иванов", "ОРВИ" },
                { "2", "Петров", "Перелом" },
                { "3", "Иванов", "Грипп" }
            };

            var found = ds.Search(data, 1, "Иванов");

            Assert.AreEqual(2, found.GetLength(0));
            Assert.AreEqual("Грипп", found[1, 2]);
        }

        [TestMethod]
        public void Test_Sort()
        {
            DataService ds = new DataService();

            string[,] data =
            {
                { "3", "Семенов" },
                { "1", "Иванов" },
                { "2", "Петров" }
            };

            var sorted = ds.SortByColumn(data, 1);

            Assert.AreEqual("Иванов", sorted[0, 1]);
            Assert.AreEqual("Петров", sorted[1, 1]);
            Assert.AreEqual("Семенов", sorted[2, 1]);
        }

        [TestMethod]
        public void Test_Statistics()
        {
            DataService ds = new DataService();

            string[,] data =
            {
                { "1", "5" },
                { "2", "18" },
                { "3", "10" }
            };

            Assert.AreEqual(3, ds.CountRows(data));
        }
    }
}
