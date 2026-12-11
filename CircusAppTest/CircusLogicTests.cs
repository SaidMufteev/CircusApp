using Microsoft.VisualStudio.TestTools.UnitTesting;
using CircusApp;

namespace CircusAppTests
{
    [TestClass]
    public class CircusLogicTests
    {
        //проверка на билеты
        [TestMethod]
        public void TicketCount_Equivalent_5Tickets_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("5", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(5, parsedValue);
        }

        [TestMethod]
        public void TicketCount_Boundary_LowerValid_1Ticket_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("1", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(1, parsedValue);
        }

        [TestMethod]
        public void TicketCount_Boundary_LowerInvalid_0Tickets_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("0", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TicketCount_Boundary_UpperValid_10Tickets_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("10", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(10, parsedValue);
        }

        [TestMethod]
        public void TicketCount_Boundary_UpperInvalid_11Tickets_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("11", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TicketCount_ErrorGuessing_NegativeNumber_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("-5", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TicketCount_ErrorGuessing_Space_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount(" ", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void TicketCount_ErrorGuessing_Letters_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidTicketCount("А", out _);

            Assert.IsFalse(result);
        }

        //проверка на ряды
        [TestMethod]
        public void Row_Equivalent_10Row_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("10", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(10, parsedValue);
        }

        [TestMethod]
        public void Row_Boundary_LowerValid_1_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("1", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(1, parsedValue);
        }

        [TestMethod]
        public void Row_Boundary_LowerInvalid_0_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("0", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Row_Boundary_UpperValid_20_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("20", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(20, parsedValue);
        }

        [TestMethod]
        public void Row_Boundary_UpperInvalid_21_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("21", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Row_ErrorGuessing_NegativeNumber_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("-1", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Row_ErrorGuessing_Space_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow(" ", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Row_ErrorGuessing_Letters_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidRow("А", out _);

            Assert.IsFalse(result);
        }


        //проверка на места
        [TestMethod]
        public void Seat_Equivalent_20Seat_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("20", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(20, parsedValue);
        }

        [TestMethod]
        public void Seat_Boundary_LowerValid_1_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("1", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(1, parsedValue);
        }

        [TestMethod]
        public void Seat_Boundary_LowerInvalid_0_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("0", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Seat_Boundary_UpperValid_50_ReturnsTrue()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("50", out int parsedValue);

            Assert.IsTrue(result);
            Assert.AreEqual(50, parsedValue);
        }

        [TestMethod]
        public void Seat_Boundary_UpperInvalid_51_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("51", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Seat_ErrorGuessing_NegativeNumber_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("-10", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Seat_ErrorGuessing_Space_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat(" ", out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Seat_ErrorGuessing_Letters_ReturnsFalse()
        {
            CircusLogic logic = new CircusLogic();
            bool result = logic.IsValidSeat("А", out _);

            Assert.IsFalse(result);
        }


        //проверка на расчет стоимости
        [TestMethod]
        public void CalculateTotalPrice_Equivalent_2Tickets_ReturnsSum()
        {
            CircusLogic logic = new CircusLogic();
            decimal actual = logic.CalculateTotalPrice(1500m, 2);

            Assert.AreEqual(3000m, actual);
        }
    }
}