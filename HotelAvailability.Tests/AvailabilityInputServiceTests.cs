using Moq;
using HotelAvailability.Models;

namespace HotelAvailability.Tests
{
    public class AvailabilityInputServiceTests
    {
        private readonly Mock<IGetAvailabilityService> _availabilityServiceMock;
        private readonly AvailabilityInputService _inputService;

        public AvailabilityInputServiceTests()
        {
            _availabilityServiceMock = new Mock<IGetAvailabilityService>();
            _inputService = new AvailabilityInputService(_availabilityServiceMock.Object);
        }

        [Theory]
        [InlineData("Availability(H1,20240101,SGL)", true)]
        [InlineData("Availability(H2,20240101-20240105,DBL)", true)]
        [InlineData("Search(H1,365,SGL)", false)]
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
                _inputService.Handle("Availability(H1,20240101,SGL", new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Input must be in the format", ex.Message);
        }

        [Fact]
        public void Handle_Throws_WhenNotEnoughParts()
        {
            var ex = Assert.Throws<FormatException>(() =>
                _inputService.Handle("Availability(H1,20240101)", new List<Hotel>(), new List<Booking>()));
            Assert.Contains("Input must contain exactly 3 parts", ex.Message);
        }


        [Fact]
        public void Handle_DelegatesExceptionFromGetAvailability()
        {
            _availabilityServiceMock
                .Setup(s => s.GetAvailability(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("Hotel not found"));

            var ex = Assert.Throws<InvalidOperationException>(() =>
                _inputService.Handle("Availability(H1,20240101,SGL)", new List<Hotel>(), new List<Booking>()));

            Assert.Equal("Hotel not found", ex.Message);
        }
    }
}
