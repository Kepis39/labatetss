using System;
using System.Collections.Generic;
using System.Text;

namespace TDD
{
    [TestClass]
    public class TestPassword
    {
        /// <summary>
        /// Позитивный тест
        /// Подходящий пароль средней длины
        /// </summary>
        [TestMethod]
        public void IsValidTest()
        {
            Password p = new Password();
            p.Value = "abc12def";
            Assert.IsTrue(p.IsValid());
        }

        /// <summary>
        /// Позитивный тест
        /// Минимальная допустимая длина — 6 символов
        /// </summary>
        [TestMethod]
        public void IsValidMinLengthTest()
        {
            Password p = new Password();
            p.Value = "abcd12";
            Assert.IsTrue(p.IsValid());
        }

        /// <summary>
        /// Позитивный тест
        /// Максимальная допустимая длина — 10 символов
        /// </summary>
        [TestMethod]
        public void IsValidMaxLengthTest()
        {
            Password p = new Password();
            p.Value = "abcdefgh12";
            Assert.IsTrue(p.IsValid());
        }

        /// <summary>
        /// Негативный тест
        /// Пароль короче 6 символов
        /// </summary>
        [TestMethod]
        public void IsNotValidTooShortTest()
        {
            Password p = new Password();
            p.Value = "abc12";
            Assert.IsFalse(p.IsValid());
        }

        /// <summary>
        /// Негативный тест
        /// Пароль длиннее 10 символов
        /// </summary>
        [TestMethod]
        public void IsNotValidTooLongTest()
        {
            Password p = new Password();
            p.Value = "abcdefghi12";
            Assert.IsFalse(p.IsValid());
        }

        /// <summary>
        /// Негативный тест
        /// Меньше двух цифр
        /// </summary>
        [TestMethod]
        public void IsNotValidOneDigitTest()
        {
            Password p = new Password();
            p.Value = "abcdef1";
            Assert.IsFalse(p.IsValid());
        }

        /// <summary>
        /// Негативный тест
        /// Пустой пароль
        /// </summary>
        [TestMethod]
        public void IsNotValidEmptyTest()
        {
            Password p = new Password();
            p.Value = "";
            Assert.IsFalse(p.IsValid());
        }

        /// <summary>
        /// Позитивный тест
        /// Сгенерированный пароль соответствует требованиям
        /// </summary>
        [TestMethod]
        public void GenerateValidPasswordTest()
        {
            Password p = new Password();
            string generated = p.Generate();

            Assert.AreEqual(generated, p.Value);
            Assert.IsTrue(generated.Length >= 6 && generated.Length <= 10);
            Assert.IsTrue(generated.Count(char.IsDigit) >= 2);
            Assert.IsTrue(p.IsValid());
        }
    }
}
