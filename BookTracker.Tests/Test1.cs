
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BookTracker.Models;

namespace BookTracker.Tests
{
    [TestClass]
    public class BookTests
    {
        [TestMethod]
        public void Book_DefaultValues_AreCorrect()
        {
            var book = new Book();

            Assert.AreEqual(string.Empty, book.Title);
            Assert.AreEqual(string.Empty, book.Author);
            Assert.AreEqual("Хочу прочитать", book.Status);
        }

        [TestMethod]
        public void Book_WithoutTitle_IsInvalid()
        {
            var book = new Book
            {
                Title = "",
                Author = "Автор"
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(book);

            bool isValid = Validator.TryValidateObject(
                book, context, results, true);

            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Book_WithoutAuthor_IsInvalid()
        {
            var book = new Book
            {
                Title = "Книга",
                Author = ""
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(book);

            bool isValid = Validator.TryValidateObject(
                book, context, results, true);

            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Book_TitleLongerThan200_IsInvalid()
        {
            var book = new Book
            {
                Title = new string('A', 201),
                Author = "Автор"
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(book);

            bool isValid = Validator.TryValidateObject(
                book, context, results, true);

            Assert.IsFalse(isValid);
        }
    }
}
