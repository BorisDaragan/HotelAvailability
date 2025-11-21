using Moq;
using HotelAvailability.Models;

namespace HotelAvailability.Tests
{
    public class SearchInputServiceTests
    {
        private readonly Mock<IGetAvailabilityService> _availabilityServiceMock;
        private readonly SearchInputService _inputService;

        public SearchInputServiceTests()
        {
            _availabilityServiceMock = new Mock<IGetAvailabilityService>();
            _inputService = new SearchInputService(_availabilityServiceMock.Object);
        }

        [Theory]
        [InlineData("Search(H1, 365, SGL)", true)]
        [InlineData("Search(H2, 10, DBL)", true)]
        [InlineData("Availability(H1, 20240101, SGL)", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void CanHandle_ReturnsExpectedResult(string input, bool expected)
        {
            bool result = _inputService.CanHandle(input ?? "");
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Handle_Throws_OnNullInput()
        {
            var ex = Assert.Throws<ArgumentNullException>(() =>
                _inputService.Handle(null!, new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Input cannot be null or empty", ex.Message);
        }

        [Fact]
        public void Handle_Throws_OnEmptyInput()
        {
            var ex = Assert.Throws<ArgumentNullException>(() =>
                _inputService.Handle("", new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Input cannot be null or empty", ex.Message);
        }

        [Fact]
        public void Handle_Throws_WhenMissingParenthesis()
        {
            var ex = Assert.Throws<FormatException>(() =>
                _inputService.Handle("Search(H1, 5, SGL", new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Input must be in the format", ex.Message);
        }

        [Fact]
        public void Handle_Throws_WhenNotEnoughParts()
        {
            var ex = Assert.Throws<FormatException>(() =>
                _inputService.Handle("Search(H1, 5)", new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Input must contain exactly 3 parts", ex.Message);
        }

        [Theory]
        [InlineData("Search(,5,SGL)", "Hotel ID cannot be empty")]
        [InlineData("Search(H1,,SGL)", "Days cannot be empty")]
        [InlineData("Search(H1,5,)", "Room type cannot be empty")]
        public void Handle_Throws_OnEmptyParts(string input, string expectedMessage)
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                _inputService.Handle(input, new List<Hotel>(), new List<Booking>()));
            Assert.Contains(expectedMessage, ex.Message);
        }

        [Theory]
        [InlineData("Search(H1,-1,SGL)")]
        [InlineData("Search(H1,abc,SGL)")]
        public void Handle_Throws_OnInvalidDays(string input)
        {
            var ex = Assert.Throws<FormatException>(() =>
                _inputService.Handle(input, new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Days must be a non-negative integer", ex.Message);
        }

        [Fact]
        public void Handle_WritesSingleDayAvailability()
        {
            DateTime today = DateTime.Today;

            _availabilityServiceMock
                .Setup(s => s.GetAvailability("H1", "SGL", today.ToString("yyyyMMdd"), today.ToString("yyyyMMdd")))
                .Returns(2);

            using var sw = new StringWriter();
            Console.SetOut(sw);

            _inputService.Handle($"Search(H1, 0, SGL)", new List<Hotel>(), new List<Booking>());

            string expected = $"({today:yyyyMMdd}-{today:yyyyMMdd}, 2)";
            Assert.Equal(expected, sw.ToString().Trim());
        }

        [Fact]
        public void Handle_DelegatesExceptionFromGetAvailability()
        {
            _availabilityServiceMock
                .Setup(s => s.GetAvailability(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("Hotel not found"));

            var ex = Assert.Throws<InvalidOperationException>(() =>
                _inputService.Handle("Search(H1, 1, SGL)", new List<Hotel>(), new List<Booking>()));

            Assert.Equal("Hotel not found", ex.Message);
        }
    }
}
