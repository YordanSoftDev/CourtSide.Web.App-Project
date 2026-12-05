namespace CourtSide.Services.Tests
{
    using AutoMapper;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;
    using MockQueryable;

    using CourtSide.Common.MatchEnumerations;
    using CourtSide.Common.TournamentEnumerations;
    using CourtSide.Data.Models;
    using CourtSide.Data.Repository.Contracts;
    using CourtSide.Services.Core.Mappings;
    using CourtSide.Services.Core.Services;
    using CourtSide.ViewModels.Tournaments;

    [TestFixture]
    public class TournamentServiceTests
    {
        private Mock<ITournamentRepository> tournamentRepository = null!;
        private TournamentService service = null!;

        [SetUp]
        public void Setup()
        {
            this.tournamentRepository = new Mock<ITournamentRepository>();
            MapperConfiguration configuration = new(
                config => config.AddProfile<TournamentProfile>(),
                NullLoggerFactory.Instance);
            this.service = new TournamentService(
                this.tournamentRepository.Object,
                configuration.CreateMapper(),
                NullLogger<TournamentService>.Instance);
        }

        [Test]
        public async Task CreateTournamentAsync_AddsMappedTournamentAndReturnsItsId()
        {
            TournamentFormViewModel form = new();
            Tournament tournament = CreateTournament(Guid.NewGuid(), "ATP 250", isActive: false);
            Mock<IMapper> mapper = new();
            mapper.Setup(value => value.Map<Tournament>(form)).Returns(tournament);
            this.service = new TournamentService(
                this.tournamentRepository.Object,
                mapper.Object,
                NullLogger<TournamentService>.Instance);
            this.tournamentRepository.Setup(repository => repository.AddAsync(tournament)).Returns(Task.CompletedTask);
            this.tournamentRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            Guid result = await this.service.CreateTournamentAsync(form);

            Assert.That(result, Is.EqualTo(tournament.Id));
            this.tournamentRepository.Verify(repository => repository.AddAsync(tournament), Times.Once);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task UpdateTournamentAsync_WhenTournamentExists_MapsChangesAndSaves()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: false);
            TournamentFormViewModel form = new();
            this.tournamentRepository.Setup(repository => repository.All()).Returns(new List<Tournament> { tournament }.BuildMock());
            this.tournamentRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.UpdateTournamentAsync(id, form);

            Assert.That(result, Is.True);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task UpdateTournamentAsync_WhenTournamentDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.tournamentRepository.Setup(repository => repository.All()).Returns(new List<Tournament>().BuildMock());

            bool result = await this.service.UpdateTournamentAsync(Guid.NewGuid(), new TournamentFormViewModel());

            Assert.That(result, Is.False);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeleteTournamentAsync_WhenInactiveTournamentExists_SoftDeletesAndSaves()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: false);
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament> { tournament }.BuildMock());
            this.tournamentRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.SoftDeleteTournamentAsync(id);

            Assert.That(result, Is.True);
            this.tournamentRepository.Verify(repository => repository.SoftDelete(tournament), Times.Once);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task SoftDeleteTournamentAsync_WhenTournamentIsActive_ThrowsWithoutDeleting()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: true);
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament> { tournament }.BuildMock());

            InvalidOperationException exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await this.service.SoftDeleteTournamentAsync(id))!;

            Assert.That(exception.Message, Does.Contain("active"));
            this.tournamentRepository.Verify(repository => repository.SoftDelete(It.IsAny<Tournament>()), Times.Never);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeleteTournamentAsync_WhenAlreadyDeleted_ReturnsTrueWithoutSaving()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: false, isDeleted: true);
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament> { tournament }.BuildMock());

            bool result = await this.service.SoftDeleteTournamentAsync(id);

            Assert.That(result, Is.True);
            this.tournamentRepository.Verify(repository => repository.SoftDelete(It.IsAny<Tournament>()), Times.Never);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeleteTournamentAsync_WhenTournamentDoesNotExist_ReturnsFalse()
        {
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament>().BuildMock());

            bool result = await this.service.SoftDeleteTournamentAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task HardDeleteTournamentAsync_WhenInactiveTournamentExists_RemovesAndSaves()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: false);
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament> { tournament }.BuildMock());
            this.tournamentRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.HardDeleteTournamentAsync(id);

            Assert.That(result, Is.True);
            this.tournamentRepository.Verify(repository => repository.Remove(tournament), Times.Once);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task HardDeleteTournamentAsync_WhenTournamentIsActive_ThrowsWithoutRemoving()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: true);
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament> { tournament }.BuildMock());

            InvalidOperationException exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await this.service.HardDeleteTournamentAsync(id))!;

            Assert.That(exception.Message, Does.Contain("active"));
            this.tournamentRepository.Verify(repository => repository.Remove(It.IsAny<Tournament>()), Times.Never);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task HardDeleteTournamentAsync_WhenTournamentDoesNotExist_ReturnsFalse()
        {
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament>().BuildMock());

            bool result = await this.service.HardDeleteTournamentAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
            this.tournamentRepository.Verify(repository => repository.Remove(It.IsAny<Tournament>()), Times.Never);
            this.tournamentRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task HardDeleteTournamentAsync_WhenDatabaseRejectsDelete_ThrowsDescriptiveException()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: false);
            DbUpdateException databaseException = new("Delete rejected");
            this.tournamentRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Tournament> { tournament }.BuildMock());
            this.tournamentRepository.Setup(repository => repository.SaveChangesAsync()).ThrowsAsync(databaseException);

            InvalidOperationException exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await this.service.HardDeleteTournamentAsync(id))!;

            Assert.That(exception.Message, Does.Contain("associated venues or match records"));
            Assert.That(exception.InnerException, Is.SameAs(databaseException));
        }

        [Test]
        public async Task GetTournamentDetailsByIdAsync_WhenTournamentExists_ProjectsDetailsAndVenueName()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "ATP 250", isActive: false);
            AddVenue(tournament, "Melbourne Park");
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament> { tournament }.BuildMock());

            TournamentDetailsViewModel? result = await this.service.GetTournamentDetailsByIdAsync(id);

            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.Id, Is.EqualTo(id));
                Assert.That(result.TournamentName, Is.EqualTo("Test Open"));
                Assert.That(result.Location, Is.EqualTo("Melbourne Park"));
                Assert.That(result.TournamentType, Is.EqualTo("ATP 250"));
            });
        }

        [Test]
        public async Task GetTournamentDetailsByIdAsync_WhenTournamentDoesNotExist_ReturnsNull()
        {
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament>().BuildMock());

            TournamentDetailsViewModel? result = await this.service.GetTournamentDetailsByIdAsync(Guid.NewGuid());

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetTournamentForEditByIdAsync_WhenTournamentExists_ProjectsEditableValues()
        {
            Guid id = Guid.NewGuid();
            Tournament tournament = CreateTournament(id, "WTA 1000", isActive: false);
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament> { tournament }.BuildMock());

            TournamentFormViewModel? result = await this.service.GetTournamentForEditByIdAsync(id);

            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.TournamentName, Is.EqualTo("Test Open"));
                Assert.That(result.TournamentType, Is.EqualTo("WTA 1000"));
                Assert.That(result.StartDate, Is.EqualTo(tournament.StartDate));
                Assert.That(result.CourtSurface, Is.EqualTo(tournament.CourtSurface));
            });
        }

        [Test]
        public async Task GetTournamentForEditByIdAsync_WhenTournamentDoesNotExist_ReturnsNull()
        {
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament>().BuildMock());

            TournamentFormViewModel? result = await this.service.GetTournamentForEditByIdAsync(Guid.NewGuid());

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetAllTournamentsForIndexAsync_OrdersByStartDateDescendingAndMapsVenue()
        {
            Tournament older = CreateTournament(Guid.NewGuid(), "ATP 250", isActive: false, startDate: new DateTime(2026, 1, 1));
            Tournament newer = CreateTournament(Guid.NewGuid(), "WTA 1000", isActive: false, startDate: new DateTime(2026, 2, 1));
            AddVenue(older, "Old Venue");
            AddVenue(newer, "New Venue");
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament> { older, newer }.BuildMock());

            IEnumerable<TournamentInfoViewModel> result = await this.service.GetAllTournamentsForIndexAsync();
            TournamentInfoViewModel[] actual = result.ToArray();

            Assert.That(actual.Select(item => item.Id), Is.EqualTo(new[] { newer.Id, older.Id }));
            Assert.That(actual.Select(item => item.Location), Is.EqualTo(new[] { "New Venue", "Old Venue" }));
        }

        [TestCase("ATP", "ATP 250", true)]
        [TestCase("ATP", "ITF Men", true)]
        [TestCase("ATP", "WTA 1000", false)]
        [TestCase("WTA", "WTA 1000", true)]
        [TestCase("WTA", "ITF Women", true)]
        [TestCase("WTA", "ATP 250", false)]
        public async Task GetTournamentsByTourWithVenueAsync_FiltersByTourAndOrdersByName(string tour, string type, bool shouldInclude)
        {
            Tournament tournament = CreateTournament(Guid.NewGuid(), type, isActive: false);
            tournament.TournamentName = "Zulu Open";
            AddVenue(tournament, "Main Venue");
            Tournament matchingTournament = CreateTournament(Guid.NewGuid(), tour == "ATP" ? "ATP 500" : "WTA 500", isActive: false);
            matchingTournament.TournamentName = "Alpha Open";
            AddVenue(matchingTournament, "Other Venue");
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking())
                .Returns(new List<Tournament> { tournament, matchingTournament }.BuildMock());

            IEnumerable<TournamentSelectItemViewModel> result = await this.service.GetTournamentsByTourWithVenueAsync(tour);
            TournamentSelectItemViewModel[] actual = result.ToArray();

            Guid[] expectedIds = shouldInclude
                ? new[] { matchingTournament.Id, tournament.Id }
                : new[] { matchingTournament.Id };
            Assert.That(actual.Select(item => item.Id), Is.EqualTo(expectedIds));
            Assert.That(actual.Select(item => item.Name), Is.EqualTo(shouldInclude
                ? new[] { "Alpha Open", "Zulu Open" }
                : new[] { "Alpha Open" }));
            Assert.That(actual.All(item => item.VenueId != Guid.Empty), Is.True);
        }

        private static Tournament CreateTournament(Guid id, string type, bool isActive, bool isDeleted = false, DateTime? startDate = null)
        {
            DateTime start = startDate ?? (isActive ? DateTime.Now.AddDays(-1) : new DateTime(2020, 1, 1));
            DateTime end = isActive ? DateTime.Now.AddDays(1) : new DateTime(2020, 1, 7);
            return new Tournament
            {
                Id = id,
                TournamentName = "Test Open",
                TournamentType = type,
                Discipline = "Singles",
                Location = "Spain",
                StartDate = start,
                EndDate = end,
                CourtSurface = CourtSurface.Hard,
                CourtEnvironment = CourtEnvironment.Outdoor,
                MatchFormat = MatchFormat.BestOfThree,
                TieBreakRule = TieBreakRule.StandardAllSets,
                IsDeleted = isDeleted,
            };
        }

        private static void AddVenue(Tournament tournament, string venueName)
        {
            Venue venue = new() { Id = Guid.NewGuid(), Name = venueName };
            tournament.TournamentVenues.Add(new TournamentVenue
            {
                TournamentId = tournament.Id,
                Tournament = tournament,
                VenueId = venue.Id,
                Venue = venue,
            });
        }
    }
}
