namespace CourtSide.Services.Tests
{
    using AutoMapper;

    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;
    using MockQueryable;

    using CourtSide.Data.Models;
    using CourtSide.Data.Repository.Contracts;
    using CourtSide.Services.Core.Mappings;
    using CourtSide.Services.Core.Services;
    using CourtSide.ViewModels.Venues;

    [TestFixture]
    public class VenueServiceTests
    {
        private Mock<IVenueRepository> venueRepository = null!;
        private VenueService service = null!;

        [SetUp]
        public void Setup()
        {
            this.venueRepository = new Mock<IVenueRepository>();
            MapperConfiguration configuration = new(
                config => config.AddProfile<VenueProfile>(),
                NullLoggerFactory.Instance);
            this.service = new VenueService(this.venueRepository.Object, configuration.CreateMapper());
        }

        [Test]
        public async Task GetAllVenuesAsync_ProjectsAllVenues()
        {
            List<Venue> venues = new()
            {
                new Venue { Id = Guid.NewGuid(), Name = "Melbourne Park" },
                new Venue { Id = Guid.NewGuid(), Name = "Roland Garros" },
            };
            this.venueRepository.Setup(repository => repository.AllAsNoTracking()).Returns(venues.BuildMock());

            IEnumerable<VenueSelectViewModel> result = await this.service.GetAllVenuesAsync();
            VenueSelectViewModel[] actual = result.ToArray();

            Assert.That(actual.Select(venue => venue.Id), Is.EqualTo(venues.Select(venue => venue.Id)));
            Assert.That(actual.Select(venue => venue.Name), Is.EqualTo(new[] { "Melbourne Park", "Roland Garros" }));
            this.venueRepository.Verify(repository => repository.AllAsNoTracking(), Times.Once);
        }

        [Test]
        public async Task GetAllVenuesAsync_WhenRepositoryIsEmpty_ReturnsEmptyCollection()
        {
            this.venueRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Venue>().BuildMock());

            IEnumerable<VenueSelectViewModel> result = await this.service.GetAllVenuesAsync();

            Assert.That(result, Is.Empty);
            this.venueRepository.Verify(repository => repository.AllAsNoTracking(), Times.Once);
        }
    }
}
