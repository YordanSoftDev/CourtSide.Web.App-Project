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
    using CourtSide.ViewModels.Courts;

    [TestFixture]
    public class CourtServiceTests
    {
        private Mock<ICourtRepository> courtRepository = null!;
        private CourtService service = null!;

        [SetUp]
        public void Setup()
        {
            this.courtRepository = new Mock<ICourtRepository>();
            MapperConfiguration configuration = new(
                config => config.AddProfile<CourtProfile>(),
                NullLoggerFactory.Instance);
            IMapper mapper = configuration.CreateMapper();
            this.service = new CourtService(this.courtRepository.Object, mapper);
        }

        [Test]
        public async Task GetCourtsByVenueIdAsync_ReturnsOnlyVenueCourtsSortedByName()
        {
            Guid venueId = Guid.NewGuid();
            List<Court> courts = new()
            {
                new Court { Id = Guid.NewGuid(), Name = "Court 2", VenueId = venueId },
                new Court { Id = Guid.NewGuid(), Name = "Court A", VenueId = Guid.NewGuid() },
                new Court { Id = Guid.NewGuid(), Name = "Centre Court", VenueId = venueId },
                new Court { Id = Guid.NewGuid(), Name = "Court 1", VenueId = venueId },
            };
            this.courtRepository.Setup(repository => repository.AllAsNoTracking()).Returns(courts.BuildMock());

            IEnumerable<CourtSelectViewModel> result = await this.service.GetCourtsByVenueIdAsync(venueId);
            CourtSelectViewModel[] actual = result.ToArray();

            Assert.That(actual.Select(court => court.Name), Is.EqualTo(new[] { "Centre Court", "Court 1", "Court 2" }));
            Assert.That(actual.Select(court => court.Id), Is.EqualTo(courts.Where(court => court.VenueId == venueId)
                .OrderBy(court => court.Name).Select(court => court.Id)));
        }

        [Test]
        public async Task GetCourtsByVenueIdAsync_WhenVenueHasNoCourts_ReturnsEmpty()
        {
            this.courtRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Court>().BuildMock());

            IEnumerable<CourtSelectViewModel> result = await this.service.GetCourtsByVenueIdAsync(Guid.NewGuid());

            Assert.That(result, Is.Empty);
        }
    }
}
